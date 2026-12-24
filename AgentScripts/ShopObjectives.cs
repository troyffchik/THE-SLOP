using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TheShop;
public static class ShopObjectives
{
    public static string All()
    {
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.path!="Assets/THE_SHOP/Scenes/Night Shift.unity" || scene.isDirty) throw new Exception("Open the saved Night Shift scene.");
        var coolers=new System.Collections.Generic.List<ShopFixture>();
        foreach(var f in UnityEngine.Object.FindObjectsByType<ShopFixture>())
            if(f.action==ShopFixture.ActionType.Cooler) coolers.Add(f);
        coolers.Sort((a,b)=>a.transform.position.x.CompareTo(b.transform.position.x));
        if(coolers.Count!=3) throw new Exception("Expected three coolers.");
        for(int i=0;i<3;i++) {
            coolers[i].coolerIndex=i;
            if(PrefabUtility.IsPartOfPrefabInstance(coolers[i])) PrefabUtility.RecordPrefabInstancePropertyModifications(coolers[i]);
            EditorUtility.SetDirty(coolers[i]);
        }
        var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        int index=scenes.FindIndex(s=>s.path==scene.path);
        if(index>=0) scenes.RemoveAt(index);
        scenes.Insert(0,new EditorBuildSettingsScene(scene.path,true)); EditorBuildSettings.scenes=scenes.ToArray();
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        return "Three cooler IDs assigned; Night Shift is the first build scene.";
    }
}