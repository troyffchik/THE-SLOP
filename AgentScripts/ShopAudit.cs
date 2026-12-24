using UnityEngine;
using UnityEditor;
using TheShop;
public static class ShopAudit
{
    public static string All()
    {
        int missing=0,materials=0,refs=0,clips=0;
        foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>())
            missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
        foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>())
            foreach(var m in r.sharedMaterials) if(!m) materials++;
        foreach(var f in UnityEngine.Object.FindObjectsByType<ShopFixture>())
            if(!f.shift || !f.screen || !f.sound) refs++;
        var sound=UnityEngine.Object.FindAnyObjectByType<ShopSound>();
        if(!sound || !sound.roomTone || !sound.streetTone) clips++;
        if(sound) foreach(var clip in sound.clips) if(!clip) clips++;
        return "Missing scripts: "+missing+"; missing materials: "+materials+"; unwired fixtures: "+refs+"; missing clips: "+clips;
    }
}