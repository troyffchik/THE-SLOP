using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
public static class MouseProbe
{
    public static async Task<string> Run()
    {
        var samples=new List<string>();
        var done=new TaskCompletionSource<bool>();
        Cursor.lockState=CursorLockMode.Locked;
        EditorApplication.CallbackFunction cb=null;
        cb=()=> {
            var m=Mouse.current;
            if(m!=null) samples.Add(m.delta.ReadValue().ToString());
            if(samples.Count>=35) { EditorApplication.update-=cb; done.SetResult(true); }
        };
        EditorApplication.update+=cb;
        await done.Task;
        return string.Join(" | ",samples);
    }
}