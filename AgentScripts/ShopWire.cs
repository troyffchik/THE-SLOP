using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TheShop;
public static class ShopWire
{
    const string R="Assets/THE_SHOP";
    static GameObject Pack(string name,Transform container,Vector3 pos,Predicate<Transform> include,string path)
    {
        var root=new GameObject(name); root.transform.SetParent(container,true); root.transform.position=pos;
        var children=new List<Transform>();
        foreach(Transform t in container) if(t!=root.transform && include(t)) children.Add(t);
        foreach(var t in children) t.SetParent(root.transform,true);
        PrefabUtility.SaveAsPrefabAssetAndConnect(root,path,InteractionMode.AutomatedAction);
        return root;
    }
    public static string All()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.path!=R+"/Scenes/Night Shift.unity" || scene.isDirty) throw new Exception("Open the saved Night Shift scene first.");
        var fixtures=UnityEngine.Object.FindObjectsByType<ShopFixture>();
        ShopFixture reg=null,cool=null;
        foreach(var f in fixtures) {
            if(f.action==ShopFixture.ActionType.Register) reg=f;
            if(f.action==ShopFixture.ActionType.Cooler && f.transform.position.x< -4) cool=f;
            f.screen=null; f.shift=null; f.sound=null;
        }
        if(!reg||!cool) throw new Exception("Missing fixture.");
        Pack("Cash register assembly",reg.transform.parent,reg.transform.position,
            t=>t.position.x> -4.51f && t.position.x< -3.55f && t.position.y>1.18f && t.position.z> -2.29f && t.position.z< -1.54f,
            R+"/Prefabs/Cash Register.prefab");
        Pack("Cooler assembly",cool.transform.parent,new Vector3(-4.85f,0,4.48f),
            t=>Mathf.Abs(t.position.x+4.85f)<.85f && t.position.z>3.74f && t.position.z<4.99f && t.position.y<2.5f,
            R+"/Prefabs/Drink Cooler.prefab");
        var shift=UnityEngine.Object.FindAnyObjectByType<ShiftState>();
        var screen=UnityEngine.Object.FindAnyObjectByType<ShopScreen>();
        var sound=UnityEngine.Object.FindAnyObjectByType<ShopSound>();
        var diffusers=new List<Renderer>();
        foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>()) {
            if(t.name=="Diffuser") diffusers.Add(t.GetComponent<Renderer>());
            if(t.name=="Wall clock rim") { var s=t.localScale; s.y=.03f; t.localScale=s; }
        }
        foreach(var f in UnityEngine.Object.FindObjectsByType<ShopFixture>()) {
            f.screen=screen; f.shift=shift; f.sound=sound;
            if(f.action==ShopFixture.ActionType.Light) {
                f.diffusers=diffusers.ToArray();
                f.litMaterial=AssetDatabase.LoadAssetAtPath<Material>(R+"/Materials/Fluorescent.mat");
                f.unlitMaterial=AssetDatabase.LoadAssetAtPath<Material>(R+"/Materials/Steel.mat");
            }
            if(PrefabUtility.IsPartOfPrefabInstance(f)) PrefabUtility.RecordPrefabInstancePropertyModifications(f);
            EditorUtility.SetDirty(f);
        }
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        return "Scene references wired. Register and cooler prefabs saved.";
    }
}