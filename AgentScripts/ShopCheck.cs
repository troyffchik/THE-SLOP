using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using TheShop;
public static class ShopCheck
{
    static Task Frames(int count)
    {
        double end=EditorApplication.timeSinceStartup+1.0;
        var done=new TaskCompletionSource<bool>();
        EditorApplication.CallbackFunction cb=null;
        cb=()=>{ if(EditorApplication.timeSinceStartup>=end) { EditorApplication.update-=cb; done.SetResult(true); } };
        EditorApplication.update+=cb; return done.Task;
    }
    static bool Aim(Vector3 origin,Vector3 target,ShopFixture fixture)
    {
        Physics.SyncTransforms();
        return Physics.Raycast(origin,(target-origin).normalized,out var hit,2.65f,~0,QueryTriggerInteraction.Ignore)
            && hit.collider.GetComponentInParent<ShopFixture>()==fixture;
    }
    public static async Task<string> Run()
    {
        if(!EditorApplication.isPlaying) return "Not playing.";
        var results=new List<string>();
        var shift=UnityEngine.Object.FindAnyObjectByType<ShiftState>();
        var screen=UnityEngine.Object.FindAnyObjectByType<ShopScreen>();
        var player=UnityEngine.Object.FindAnyObjectByType<ShopPlayer>();
        var fixtures=UnityEngine.Object.FindObjectsByType<ShopFixture>();
        ShopFixture reg=null,cool=null,door=null,sw=null,phone=null;
        foreach(var f in fixtures) {
            switch(f.action) {
                case ShopFixture.ActionType.Register: reg=f; break;
                case ShopFixture.ActionType.Cooler: if(!cool) cool=f; break;
                case ShopFixture.ActionType.ServiceDoor: door=f; break;
                case ShopFixture.ActionType.Light: sw=f; break;
                case ShopFixture.ActionType.Phone: phone=f; break;
            }
        }
        void Check(string n,bool ok) { results.Add(n+": "+(ok?"PASS":"FAIL")); }
        Check("Initial objectives",shift && !shift.RegisterClosed && !shift.IsStoryReady);
        Check("Register ray",Aim(new Vector3(-4.1f,1.58f,-3.35f),reg.transform.position,reg));
        Check("Cooler ray",Aim(new Vector3(cool.transform.position.x,1.5f,1.8f),cool.transform.position,cool));
        Check("Service door ray",Aim(new Vector3(4.95f,1.55f,1.55f),new Vector3(4.95f,1.1f,3.13f),door));
        var root=shift.transform.position;
        reg.Interact(); Check("Register panel opens",screen.BlocksPlayer);
        screen.PrintSummary(); screen.VerifyCount(24863); screen.SealRegister();
        Check("Wrong count prevents sealing",!shift.RegisterClosed && screen.BlocksPlayer);
        screen.VerifyCount(28463); screen.SealRegister();
        Check("Register sealed",shift.RegisterClosed && !screen.BlocksPlayer);
        cool.Interact(); Check("Single cooler remains partial",shift.CoolersVisited==1 && !shift.CoolersChecked); foreach(var f in fixtures) if(f.action==ShopFixture.ActionType.Cooler) f.Interact(); Check("All coolers checked",shift.CoolersChecked && !shift.IsStoryReady);
        int ready=0; shift.StoryReady+=()=>ready++;
        door.Interact(); await Frames(45);
        Check("Door swings",Quaternion.Angle(door.hinge.localRotation,Quaternion.identity)>45);
        Check("Story ready once",shift.IsStoryReady && ready==1);
        door.Interact(); cool.Interact(); await Frames(45);
        Check("Repeat actions idempotent",ready==1 && Quaternion.Angle(door.hinge.localRotation,Quaternion.identity)<2);
        sw.Interact(); sw.Interact(); phone.Interact();
        Check("Sound leaves scene root fixed",Vector3.Distance(root,shift.transform.position)<.001f);
        var cc=player.GetComponent<CharacterController>(); var original=player.transform.position;
        cc.enabled=false; player.transform.position=new Vector3(-5.4f,.03f,0); cc.enabled=true;
        var before=player.transform.position; cc.Move(Vector3.left*2+Vector3.down*.2f);
        Check("Wall collision",player.transform.position.x>-6 && player.transform.position.x<before.x);
        cc.Move(Vector3.down*2); Check("Floor collision",player.transform.position.y>-.1f);
        cc.enabled=false; player.transform.position=original; cc.enabled=true;
        return string.Join("\n",results);
    }
}