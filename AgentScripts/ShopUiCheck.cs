using System;
using System.Threading.Tasks;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TheShop;
public static class ShopUiCheck
{
    static Task Delay(double seconds)
    {
        double end=EditorApplication.timeSinceStartup+seconds;
        var done=new TaskCompletionSource<bool>();
        EditorApplication.CallbackFunction cb=null;
        cb=()=>{ if(EditorApplication.timeSinceStartup>=end) { EditorApplication.update-=cb; done.SetResult(true); } };
        EditorApplication.update+=cb; return done.Task;
    }
    static async Task Click(Mouse mouse,float offset)
    {
        float scale=Mathf.Min(Screen.width/1000f,Screen.height/650f);
        var pos=new Vector2(Screen.width/2f,Screen.height/2f-offset*scale);
        InputSystem.QueueStateEvent(mouse,new MouseState { position=pos }); await Delay(.12);
        InputSystem.QueueStateEvent(mouse,new MouseState { position=pos }.WithButton(MouseButton.Left)); await Delay(.12);
        InputSystem.QueueStateEvent(mouse,new MouseState { position=pos }); await Delay(.12);
    }
    public static async Task<string> Run()
    {
        if(!EditorApplication.isPlaying) return "Not playing.";
        var p=UnityEngine.Object.FindAnyObjectByType<ShopPlayer>();
        var screen=UnityEngine.Object.FindAnyObjectByType<ShopScreen>();
        var shift=UnityEngine.Object.FindAnyObjectByType<ShiftState>();
        var cam=p.GetComponentInChildren<Camera>();
        ShopFixture reg=null;
        foreach(var f in UnityEngine.Object.FindObjectsByType<ShopFixture>()) if(f.action==ShopFixture.ActionType.Register) reg=f;
        var keyboard=InputSystem.AddDevice<Keyboard>(); var mouse=InputSystem.AddDevice<Mouse>();
        try {
            var dir=(reg.transform.position-cam.transform.position).normalized;
            var look=Quaternion.LookRotation(dir);
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            typeof(ShopPlayer).GetField("yaw",flags).SetValue(p,look.eulerAngles.y);
            typeof(ShopPlayer).GetField("pitch",flags).SetValue(p,Mathf.DeltaAngle(0,look.eulerAngles.x));
            p.transform.rotation=Quaternion.Euler(0,look.eulerAngles.y,0);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E)); await Delay(.25);
            bool opened=screen.BlocksPlayer;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState()); await Delay(.1);
            await Click(mouse,17);
            var field=typeof(ShopScreen).GetField("registerStage",flags);
            int printed=(int)field.GetValue(screen);
            await Click(mouse,21);
            int verified=(int)field.GetValue(screen);
            await Click(mouse,17);
            bool sealedOk=shift.RegisterClosed && !screen.BlocksPlayer;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Escape)); await Delay(.15);
            bool paused=screen.BlocksPlayer;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState()); await Delay(.1);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Escape)); await Delay(.15);
            bool resumed=!screen.BlocksPlayer;
            return "E opens "+opened+"; print stage "+printed+"; verify stage "+verified+"; seal "+sealedOk+"; pause "+paused+"; resume "+resumed+".";
        } finally { InputSystem.RemoveDevice(keyboard); InputSystem.RemoveDevice(mouse); }
    }
}