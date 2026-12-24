using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TheShop;
public static class ShopPrint
{
    const string R="Assets/THE_SHOP";
    static readonly Dictionary<char,string> Font = new Dictionary<char,string> {
        {'A',"0E11111F111111"},{'B',"1E11111E11111E"},{'C',"0E11101010110E"},{'D',"1E11111111111E"},
        {'E',"1F10101E10101F"},{'F',"1F10101E101010"},{'G',"0E11101711110F"},{'H',"1111111F111111"},
        {'I',"1F04040404041F"},{'J',"0702020212120C"},{'K',"11121418141211"},{'L',"1010101010101F"},
        {'M',"111B1515111111"},{'N',"11191513111111"},{'O',"0E11111111110E"},{'P',"1E11111E101010"},
        {'Q',"0E11111115120D"},{'R',"1E11111E141211"},{'S',"0F10100E01011E"},{'T',"1F040404040404"},
        {'U',"1111111111110E"},{'V',"11111111110A04"},{'W',"11111115151B11"},{'X',"11110A040A1111"},
        {'Y',"11110A04040404"},{'Z',"1F01020408101F"},{'0',"0E11131519110E"},{'1',"040C040404040E"},
        {'2',"0E11010204081F"},{'3',"1E01010601011E"},{'4',"02060A121F0202"},{'5',"1F10101E01011E"},
        {'6',"0E10101E11110E"},{'7',"1F010204080808"},{'8',"0E11110E11110E"},{'9',"0E11110F01010E"},
        {'-',"0000001F000000"},{'.',"00000000000C0C"},{'$',"040F140E051E04"},{'/',"01010204081010"}
    };
    static void Stamp(Texture2D t,string text,int top,int scale,Color color)
    {
        int left=(t.width-(text.Length*6-1)*scale)/2;
        for(int i=0;i<text.Length;i++) {
            if(!Font.TryGetValue(text[i],out var glyph)) continue;
            for(int y=0;y<7;y++) {
                int bits=Convert.ToInt32(glyph.Substring(y*2,2),16);
                for(int x=0;x<5;x++) if((bits & (1<<(4-x)))!=0)
                    for(int dy=0;dy<scale;dy++) for(int dx=0;dx<scale;dx++) {
                        int px=left+(i*6+x)*scale+dx, py=t.height-1-(top+y*scale+dy);
                        if(px>=0 && px<t.width && py>=0 && py<t.height) t.SetPixel(px,py,color);
                    }
            }
        }
    }

    static Color C(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var c); return c; }
    public static string All()
    {
        if(EditorSceneManager.GetActiveScene().path!=R+"/Scenes/Night Shift.unity") throw new Exception("Open Night Shift first.");
        var rows=new string[][] {
            new[]{"Oats","775536","OAT MORN","12 OZ"},new[]{"Tea","465b46","BLACK TEA","24 BAGS"},
            new[]{"Soup","864939","RED SOUP","10 OZ"},new[]{"Cola","704039","NIGHT COLA","12 FL OZ"},
            new[]{"Milk","647477","DAIRY","1 QT"},new[]{"Coffee","514335","COFFEE","DARK ROAST"},
            new[]{"Sign","394a3c","MILLHAVEN","FOOD MARKET"},new[]{"Poster","703b32","FRESH COFFEE","25 CENTS"},
            new[]{"Hours","485044","OPEN ALL NIGHT","24 HOURS"},new[]{"RegisterFace","303e32","TOTAL","284.63"}
        };
        var rng=new System.Random(96);
        foreach(var row in rows) {
            var mat=AssetDatabase.LoadAssetAtPath<Material>(R+"/Materials/"+row[0]+".mat");
            var tex=(Texture2D)mat.GetTexture("_BaseMap"); Color bg=C(row[1]);
            for(int y=0;y<128;y++) for(int x=0;x<128;x++) {
                float k=1+(float)(rng.NextDouble()-.5)*.09f;
                Color c=new Color(bg.r*k,bg.g*k,bg.b*k,1);
                if(x<3||x>124||y<3||y>124) c=C("b59d65");
                if(y>=60 && y<=64) c=C("b59d65");
                tex.SetPixel(x,y,c);
            }
            string label=row[2];
            if(label.Length>10) {
                int split=label.LastIndexOf(' ',label.Length/2);
                if(split<1) split=label.IndexOf(' ');
                if(split>0) { string a=label.Substring(0,split), b=label.Substring(split+1);
                    Stamp(tex,a,12,Mathf.Min(3,120/(a.Length*6)),C("eee1b6"));
                    Stamp(tex,b,34,Mathf.Min(3,120/(b.Length*6)),C("eee1b6"));
                }
            } else Stamp(tex,label,21,Mathf.Min(3,120/(label.Length*6)),C("eee1b6"));
            Stamp(tex,row[3],79,Mathf.Min(2,120/(row[3].Length*6)),C("e6d3a0"));
            tex.filterMode=FilterMode.Point; tex.Apply(); EditorUtility.SetDirty(tex);
        }
        var audio=UnityEngine.Object.FindAnyObjectByType<ShopSound>();
        if(!audio) throw new Exception("Missing sound system.");
        foreach(var f in UnityEngine.Object.FindObjectsByType<ShopFixture>()) {
            if(f.action!=ShopFixture.ActionType.Cooler) continue;
            AddLoop("Cooler motor",f.transform.position,audio.roomTone,.15f,5, .82f);
        }
        AddLoop("Street air",new Vector3(1,-.2f,-8),audio.streetTone,.16f,13,1);
        AddLoop("Ceiling ballast",new Vector3(-3.8f,3.05f,-1.7f),audio.roomTone,.08f,4,1.35f);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene()); AssetDatabase.SaveAssets();
        return "Printed labels and placed spatial ambience.";
    }
    static void AddLoop(string name,Vector3 p,AudioClip clip,float volume,float range,float pitch)
    {
        var o=new GameObject(name); o.transform.position=p;
        var a=o.AddComponent<AudioSource>(); a.clip=clip; a.loop=true; a.playOnAwake=true;
        a.volume=volume; a.pitch=pitch; a.spatialBlend=1; a.minDistance=1; a.maxDistance=range;
    }
}