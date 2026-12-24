using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TheShop;

public static class ShopFinish
{
    const string R="Assets/THE_SHOP";
    static Mesh quad;
    static Transform parent;
    static Material M(string n) => AssetDatabase.LoadAssetAtPath<Material>(R+"/Materials/"+n+".mat");
    static GameObject Find(string n) { foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>()) if(t.name==n) return t.gameObject; return null; }
    static void Remove(string n) { var o=Find(n); if(o) UnityEngine.Object.DestroyImmediate(o); }
    static GameObject Part(string name,Vector3 pos,Vector3 size,string mat,PrimitiveType type=PrimitiveType.Cube)
    {
        var o=GameObject.CreatePrimitive(type); o.name=name; o.transform.SetParent(parent,true);
        o.transform.position=pos; o.transform.localScale=size;
        o.GetComponent<Renderer>().sharedMaterial=M(mat);
        UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());
        return o;
    }
    static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
    static void Sign(string name,Vector3 pos,Quaternion rotation,float width,float height,string mat)
    {
        var frame=Part(name+" surround",pos,V(width+.10f,height+.10f,.055f),"Wood");
        frame.transform.rotation=rotation;
        var o=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        o.transform.SetParent(parent,true); o.transform.position=pos+rotation*V(0,0,-.035f);
        o.transform.rotation=rotation; o.transform.localScale=V(width,height,1);
        o.GetComponent<MeshFilter>().sharedMesh=quad; o.GetComponent<MeshRenderer>().sharedMaterial=M(mat);
    }
    public static string All()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.path!=R+"/Scenes/Night Shift.unity" || scene.isDirty) throw new Exception("Open the saved Night Shift scene first.");
        quad=AssetDatabase.LoadAssetAtPath<Mesh>(R+"/Textures/Sign face.asset");
        if(!quad) {
            quad=new Mesh(); quad.name="Sign face";
            quad.vertices=new Vector3[]{V(-.5f,-.5f,0),V(.5f,-.5f,0),V(.5f,.5f,0),V(-.5f,.5f,0)};
            quad.uv=new Vector2[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)};
            quad.triangles=new int[]{0,2,1,0,3,2}; quad.RecalculateNormals(); quad.RecalculateBounds();
            AssetDatabase.CreateAsset(quad,R+"/Textures/Sign face.asset");
        }
        parent=Find("05 / Service and signs").transform;
        Remove("Coffee poster"); Remove("Coffee poster frame"); Remove("Market notice"); Remove("Market notice frame");
        Remove("Rear sign"); Remove("Rear sign frame");
        Sign("Coffee advertisement",V(-5.96f,1.94f,1.3f),Quaternion.Euler(0,-90,0),.9f,1.28f,"Poster");
        Sign("Store notice",V(-5.96f,2.1f,-2.8f),Quaternion.Euler(0,-90,0),1.0f,.88f,"Hours");
        Sign("Market name",V(-3.1f,2.87f,4.96f),Quaternion.identity,2.2f,.55f,"Sign");
        Sign("Rear notice",V(1.7f,2.05f,4.96f),Quaternion.identity,1.15f,.88f,"Hours");
        Sign("East advertisement",V(5.96f,1.95f,-.8f),Quaternion.Euler(0,90,0),1.0f,1.2f,"Poster");
        parent=Find("01 / Building").transform;
        Part("West wall dado",V(-5.975f,.48f,0),V(.055f,.72f,10),"Trim");
        Part("West rail",V(-5.93f,.86f,0),V(.08f,.055f,10),"Wood");
        Part("East wall dado",V(5.975f,.48f,0),V(.055f,.72f,10),"Trim");
        Part("East rail",V(5.93f,.86f,0),V(.08f,.055f,10),"Wood");
        Part("Rear rail",V(1.65f,.86f,4.97f),V(3.2f,.055f,.06f),"Wood");
        parent=Find("05 / Service and signs").transform;
        var rim=Part("Wall clock rim",V(1.7f,2.83f,4.90f),V(.47f,.09f,.47f),"Black",PrimitiveType.Cylinder);
        rim.transform.rotation=Quaternion.Euler(90,0,0);
        var face=Part("Clock dial",V(1.7f,2.83f,4.84f),V(.41f,.025f,.41f),"Paper",PrimitiveType.Cylinder);
        face.transform.rotation=Quaternion.Euler(90,0,0);
        for(int i=0;i<12;i++) {
            float a=i*Mathf.PI/6;
            var tick=Part("Clock marker",V(1.7f+Mathf.Sin(a)*.17f,2.83f+Mathf.Cos(a)*.17f,4.816f),V(.018f,.035f,.012f),"Black");
            tick.transform.rotation=Quaternion.Euler(0,0,-i*30);
        }
        foreach(var hand in new float[][]{new float[]{-30,.11f},new float[]{180,.15f}}) {
            float a=hand[0]*Mathf.Deg2Rad, len=hand[1];
            var h=Part("Clock hand",V(1.7f-Mathf.Sin(a)*len/2,2.83f+Mathf.Cos(a)*len/2,4.805f),V(.018f,len,.012f),"Black");
            h.transform.rotation=Quaternion.Euler(0,0,hand[0]);
        }
        parent=Find("02 / Checkout").transform;
        Remove("Register display"); Remove("Register digits");
        var housing=Part("Raised register display",V(-4.1f,1.74f,-1.69f),V(.73f,.23f,.16f),"Black");
        housing.transform.rotation=Quaternion.Euler(20,0,0);
        Sign("Register readout",V(-4.1f,1.74f,-1.785f),Quaternion.Euler(20,0,0),.59f,.16f,"RegisterFace");
        Part("Cash drawer seam",V(-4.1f,1.27f,-2.232f),V(.65f,.022f,.018f),"Black");
        Part("Drawer pull",V(-4.1f,1.22f,-2.25f),V(.21f,.04f,.04f),"Paper");
        for(int i=0;i<3;i++) for(int j=0;j<3;j++)
            Part("Telephone key",V(-5.28f+i*.12f,1.351f,-2.14f+j*.10f),V(.075f,.025f,.065f),"Paper");
        var roll=Part("Receipt roll",V(-3.67f,1.61f,-1.72f),V(.13f,.20f,.13f),"Paper",PrimitiveType.Cylinder);
        roll.transform.rotation=Quaternion.Euler(0,0,90);
        parent=Find("03 / Grocery aisles").transform;
        foreach(float x in new float[]{-.65f,2.05f}) {
            Sign("Aisle end panel",V(x,1.44f,-1.31f),Quaternion.identity,.73f,.73f,x<0?"Poster":"Hours");
        }
        foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>()) {
            if(t.name!="Stock / Cola" && t.name!="Stock / Milk") continue;
            var pos=t.position; var size=t.localScale; var mat=t.GetComponent<Renderer>().sharedMaterial;
            var container=t.parent; string name=t.name; UnityEngine.Object.DestroyImmediate(t.gameObject);
            parent=container;
            var bottle=Part(name+" bottle",pos,V(size.x*.72f,size.y*.74f,size.z*.72f),"Black",PrimitiveType.Cylinder);
            bottle.GetComponent<Renderer>().sharedMaterial=mat;
            Part("Bottle neck",pos+V(0,size.y*.43f,0),V(.105f,size.y*.20f,.105f),"Steel",PrimitiveType.Cylinder);
            Part("Bottle cap",pos+V(0,size.y*.54f,0),V(.11f,.035f,.11f),"Paper",PrimitiveType.Cylinder);
        }
        foreach(var l in UnityEngine.Object.FindObjectsByType<Light>()) {
            if(l.name!="Fluorescent pool") continue;
            l.type=LightType.Spot; l.transform.rotation=Quaternion.Euler(90,0,0);
            l.spotAngle=125; l.innerSpotAngle=85; l.intensity=4.5f; l.range=7;
            if(l.transform.position.x< -2 && !l.GetComponent<FluorescentFlicker>()) l.gameObject.AddComponent<FluorescentFlicker>();
        }
        var wall= M("Wall"); wall.SetTextureScale("_BaseMap",new Vector2(4,2));
        var tex=(Texture2D)wall.GetTexture("_BaseMap");
        for(int y=0;y<128;y++) for(int x=0;x<128;x++) if(x<3 || y<3) tex.SetPixel(x,y,tex.GetPixel(Mathf.Max(x,3),Mathf.Max(y,3)));
        tex.Apply(); EditorUtility.SetDirty(tex); EditorUtility.SetDirty(wall);
        RenderSettings.ambientLight=new Color(.40f,.43f,.39f);
        RenderSettings.fogDensity=.007f;
        var player=UnityEngine.Object.FindAnyObjectByType<ShopPlayer>();
        player.transform.position=V(-4.85f,.06f,-3.85f); player.transform.rotation=Quaternion.Euler(0,20,0);
        player.GetComponentInChildren<Camera>().transform.localRotation=Quaternion.Euler(8,0,0);
        var build=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if(!build.Exists(s=>s.path==scene.path)) { build.Add(new EditorBuildSettingsScene(scene.path,true)); EditorBuildSettings.scenes=build.ToArray(); }
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        return "Visual refinements saved; episode added to build scene list for restart.";
    }
}