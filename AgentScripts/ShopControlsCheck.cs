using System;
using System.Threading.Tasks;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TheShop;
public static class ShopControlsCheck
{
    static Task Delay(double seconds)
    {
        double end=EditorApplication.timeSinceStartup+seconds;
        var done=new TaskCompletionSource<bool>();
        EditorApplication.CallbackFunction cb=null;
        cb=()=>{ if(EditorApplication.timeSinceStartup>=end) { EditorApplication.update-=cb; done.SetResult(true); } };
        EditorApplication.update+=cb; return done.Task;
    }
    public static async Task<string> Run()
    {
        if(!EditorApplication.isPlaying) return "Not playing.";
        var p=UnityEngine.Object.FindAnyObjectByType<ShopPlayer>();
        var cc=p.GetComponent<CharacterController>();
        var cam=p.GetComponentInChildren<Camera>();
        var keyboard=InputSystem.AddDevice<Keyboard>(); var mouse=InputSystem.AddDevice<Mouse>();
        var pos=p.transform.position; var rot=p.transform.rotation;
        try {
            cc.enabled=false; p.transform.position=new Vector3(.7f,.04f,-3.3f); p.transform.rotation=Quaternion.identity; cc.enabled=true;
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            typeof(ShopPlayer).GetField("yaw",flags).SetValue(p,0f);
            typeof(ShopPlayer).GetField("pitch",flags).SetValue(p,0f);
            Cursor.lockState=CursorLockMode.Locked;
            await Delay(.7);
            bool focused=Application.isFocused;
            Vector3 start=p.transform.position;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W)); await Delay(.5);
            float walk=Vector3.Distance(start,p.transform.position);
            start=p.transform.position;
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.LeftShift)); await Delay(.5);
            float run=Vector3.Distance(start,p.transform.position);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            float yaw=p.transform.eulerAngles.y;
            InputSystem.QueueStateEvent(mouse,new MouseState { delta=new Vector2(40,0) }); await Delay(.15);
            float turn=Mathf.Abs(Mathf.DeltaAngle(yaw,p.transform.eulerAngles.y));
            return "Focused "+focused+"; walk "+walk.ToString("0.00")+" m; run "+run.ToString("0.00")+" m; mouse turn "+turn.ToString("0.0")+" degrees.";
        } finally {
            InputSystem.RemoveDevice(keyboard); InputSystem.RemoveDevice(mouse);
            cc.enabled=false; p.transform.position=pos; p.transform.rotation=rot; cc.enabled=true;
        }
    }
}