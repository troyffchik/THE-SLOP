using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TheShop;
public static class ShopNight
{
    const string R="Assets/THE_SHOP";
    static Transform parent;
    static Material M(string n) => AssetDatabase.LoadAssetAtPath<Material>(R+"/Materials/"+n+".mat");
    static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
    static GameObject Part(string name,Vector3 p,Vector3 s,Material m,PrimitiveType type=PrimitiveType.Cube)
    {
        var o=GameObject.CreatePrimitive(type); o.name=name; o.transform.SetParent(parent,true);
        o.transform.position=p; o.transform.localScale=s; o.GetComponent<Renderer>().sharedMaterial=m;
        UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>()); return o;
    }
    public static string All()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.path!=R+"/Scenes/Night Shift.unity" || scene.isDirty) throw new Exception("Open the saved Night Shift scene.");
        var cam=UnityEngine.Object.FindAnyObjectByType<ShopPlayer>().GetComponentInChildren<Camera>();
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=new Color(.018f,.027f,.045f);
        if(PrefabUtility.IsPartOfPrefabInstance(cam)) PrefabUtility.RecordPrefabInstancePropertyModifications(cam);
        RenderSettings.fogColor=new Color(.105f,.13f,.15f);
        var warm=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        warm.name="Sodium light"; warm.SetColor("_BaseColor",new Color(.72f,.42f,.16f));
        AssetDatabase.CreateAsset(warm,R+"/Materials/Sodium light.mat");
        var glass=M("Smoked Glass"); var col=glass.GetColor("_BaseColor"); col.a=.10f; glass.SetColor("_BaseColor",col); EditorUtility.SetDirty(glass);
        var group=new GameObject("Street details"); parent=group.transform;
        var source=UnityEngine.Object.FindAnyObjectByType<ShiftState>(); group.transform.SetParent(source.transform,true);
        foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>()) {
            if(t.name=="Warehouse window" && Mathf.Abs(t.position.x%9)<.1f) t.GetComponent<Renderer>().sharedMaterial=warm;
            if(t.name=="Sedan cabin" || t.name=="Sedan roof" || t.name=="Side glass") UnityEngine.Object.DestroyImmediate(t.gameObject);
        }
        Part("Warehouse cornice",V(0,5.75f,-18.9f),V(40,.23f,.22f),M("Trim"));
        Part("Warehouse belt course",V(0,2.1f,-18.9f),V(40,.12f,.18f),M("Wood"));
        Part("Loading door",V(5,.98f,-18.9f),V(2.4f,1.95f,.13f),M("Steel"));
        for(int i=1;i<8;i++) Part("Loading shutter slat",V(5,i*.24f,-18.81f),V(2.3f,.025f,.04f),M("Trim"));
        Part("Lamp standard",V(-3.9f,1.65f,-7.15f),V(.11f,3.3f,.11f),M("Steel"));
        Part("Lamp outreach",V(-3.9f,3.28f,-7.5f),V(.11f,.10f,.8f),M("Steel"));
        Part("Street lamp housing",V(-3.9f,3.22f,-7.85f),V(.43f,.16f,.56f),M("Steel"));
        Part("Street lamp lens",V(-3.9f,3.13f,-7.85f),V(.34f,.035f,.46f),warm);
        var lamp=new GameObject("Sodium pool"); lamp.transform.SetParent(parent,true); lamp.transform.position=V(-3.9f,3,-7.85f);
        var l=lamp.AddComponent<Light>(); l.type=LightType.Point; l.color=new Color(1,.64f,.30f); l.intensity=4; l.range=7;
        foreach(float z in new float[]{-11.74f,-10.26f}) foreach(float x in new float[]{-5.3f,-2.7f}) {
            var hub=Part("Wheel hub",V(x,.05f,z+(z< -11?-.105f:.105f)),V(.25f,.025f,.25f),M("Steel"),PrimitiveType.Cylinder);
            hub.transform.rotation=Quaternion.Euler(90,0,0);
        }
        Part("Front bumper",V(-1.91f,-.02f,-11),V(.14f,.17f,1.66f),M("Steel"));
        Part("Rear bumper",V(-6.08f,-.02f,-11),V(.14f,.17f,1.66f),M("Steel"));
        Part("Tail light",V(-6.09f,.12f,-11),V(.04f,.16f,1.32f),M("Red"));
        var mesh=new Mesh(); mesh.name="Sedan cabin";
        mesh.vertices=new Vector3[] {V(-1.12f,0,-.72f),V(1.12f,0,-.72f),V(.68f,.57f,-.64f),V(-.72f,.57f,-.64f),
            V(-1.12f,0,.72f),V(1.12f,0,.72f),V(.68f,.57f,.64f),V(-.72f,.57f,.64f)};
        mesh.triangles=new int[]{0,2,1,0,3,2,4,5,6,4,6,7,0,1,5,0,5,4,3,7,6,3,6,2,0,4,7,0,7,3,1,2,6,1,6,5};
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,R+"/Textures/Sedan cabin.asset");
        var cabin=new GameObject("Sedan cabin",typeof(MeshFilter),typeof(MeshRenderer)); cabin.transform.SetParent(parent,true);
        cabin.transform.position=V(-4.1f,.24f,-11); cabin.GetComponent<MeshFilter>().sharedMesh=mesh;
        cabin.GetComponent<MeshRenderer>().sharedMaterial=M("Car");
        foreach(float z in new float[]{-11.70f,-10.30f}) {
            Part("Sedan side glazing",V(-4.12f,.53f,z),V(1.47f,.33f,.027f),M("Black"));
            Part("Window pillar",V(-4.1f,.53f,z),V(.065f,.38f,.04f),M("Car"));
        }
        var windshield=Part("Windshield",V(-3.22f,.53f,-11),V(.035f,.56f,1.26f),M("Black"));
        windshield.transform.rotation=Quaternion.Euler(0,0,38);
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        return "Night backdrop and street details saved.";
    }
}