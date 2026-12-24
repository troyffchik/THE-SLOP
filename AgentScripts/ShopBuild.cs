using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TheShop;

public static class ShopBuild
{
    const string Root = "Assets/THE_SHOP";
    static Transform group;
    static Dictionary<string,Material> mats = new Dictionary<string,Material>();
    static System.Random random = new System.Random(1996);
    static ShiftState shift;
    static ShopScreen screen;
    static ShopSound sound;
    static Color C(string hex) { ColorUtility.TryParseHtmlString("#"+hex, out var c); return c; }
    static void Folder(string path) { Directory.CreateDirectory(path); }
    static void Group(string name) { var g = new GameObject(name); group=g.transform; }
    static GameObject Shape(string name, Vector3 pos, Vector3 size, Material mat, bool solid=false, PrimitiveType type=PrimitiveType.Cube)
    {
        var o=GameObject.CreatePrimitive(type); o.name=name; o.transform.SetParent(group, false);
        o.transform.position=pos; o.transform.localScale=size;
        o.GetComponent<Renderer>().sharedMaterial=mat;
        if (!solid) UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());
        return o;
    }
    static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
    static GameObject B(string n,float x,float y,float z,float a,float b,float c,string m,bool solid=false)
        => Shape(n,V(x,y,z),V(a,b,c),mats[m],solid);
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
    static Material Make(string name,Color baseColor,bool tile=false,string label=null, string sub=null)
    {
        var tex=new Texture2D(128,128,TextureFormat.RGBA32,true);
        for(int y=0;y<128;y++) for(int x=0;x<128;x++) {
            float grain=(float)(random.NextDouble()-.5)*.11f;
            float stain=Mathf.Sin(x*.11f+Mathf.Sin(y*.08f)*2)*Mathf.Cos(y*.065f)*.035f;
            float k=1+grain+stain;
            if(tile && (x<2 || y<2)) k*=.48f;
            if(tile && (x==2 || y==2)) k*=1.17f;
            tex.SetPixel(x,y,new Color(baseColor.r*k,baseColor.g*k,baseColor.b*k,1));
        }
        for(int i=0;i<95;i++) {
            int x=random.Next(128),y=random.Next(128),len=random.Next(1,9);
            Color col=baseColor*(float)(.65+random.NextDouble()*.35);
            for(int j=0;j<len && x+j<128;j++) tex.SetPixel(x+j,y,col);
        }
        if(label!=null) {
            for(int y=82;y<88;y++) for(int x=0;x<128;x++) tex.SetPixel(x,y,C("d4bc80"));
            Stamp(tex,label,30,Mathf.Min(3,120/Mathf.Max(1,label.Length*6)),C("e6d8aa"));
            if(sub!=null) Stamp(tex,sub,96,Mathf.Min(2,120/Mathf.Max(1,sub.Length*6)),C("ded0a5"));
        }
        tex.Apply();
        tex.name=name+" Texture";
        AssetDatabase.CreateAsset(tex,Root+"/Textures/"+name+".asset");
        var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.name=name; mat.SetTexture("_BaseMap",tex); mat.SetColor("_BaseColor",Color.white);
        mat.SetFloat("_Smoothness",name=="Floor"?.22f:.12f);
        if(tile) mat.SetTextureScale("_BaseMap",name=="Floor"?new Vector2(16,14):new Vector2(3,2));
        if(label!=null) { tex.filterMode=FilterMode.Point; }
        AssetDatabase.CreateAsset(mat,Root+"/Materials/"+name+".mat"); mats[name]=mat; return mat;
    }
    static void Materials()
    {
        Make("Wall",C("a9a58c"),true); Make("Floor",C("77705b"),true);
        Make("Ceiling",C("777865"),true); Make("Steel",C("555e51"));
        Make("Trim",C("3d493c")); Make("Wood",C("675039")); Make("Red",C("65352f"));
        Make("Black",C("292d29")); Make("Card",C("98764f")); Make("Paper",C("c7b88c"));
        Make("Road",C("292e2d"),true); Make("Concrete",C("62615a"),true);
        Make("Brick",C("674a3a"),true); Make("Car",C("4d5148"));
        Make("Oats",C("775536"),false,"OAT MORN","12 OZ");
        Make("Tea",C("465b46"),false,"BLACK TEA","24 BAGS");
        Make("Soup",C("864939"),false,"RED SOUP","10 OZ");
        Make("Cola",C("704039"),false,"NIGHT COLA","12 FL OZ");
        Make("Milk",C("647477"),false,"DAIRY","1 QT");
        Make("Coffee",C("514335"),false,"COFFEE","DARK ROAST");
        Make("Sign",C("394a3c"),false,"MILLHAVEN","FOOD  MARKET");
        Make("Poster",C("703b32"),false,"FRESH COFFEE","25 CENTS");
        Make("Hours",C("485044"),false,"OPEN ALL NIGHT","24 HOURS");
        Make("RegisterFace",C("303e32"),false,"TOTAL","284.63");
        var glass=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        glass.name="Smoked Glass"; glass.SetColor("_BaseColor",new Color(.23f,.31f,.29f,.19f));
        glass.SetFloat("_Surface",1); glass.SetFloat("_Blend",0);
        glass.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        glass.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        glass.SetInt("_ZWrite",0); glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        glass.renderQueue=(int)UnityEngine.Rendering.RenderQueue.Transparent;
        AssetDatabase.CreateAsset(glass,Root+"/Materials/Smoked Glass.mat"); mats["Glass"]=glass;
        var glow=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        glow.name="Fluorescent"; glow.SetColor("_BaseColor",C("b8bd91"));
        glow.EnableKeyword("_EMISSION"); glow.SetColor("_EmissionColor",C("b1bd84")*1.5f);
        AssetDatabase.CreateAsset(glow,Root+"/Materials/Fluorescent.mat"); mats["Glow"]=glow;
    }
    static void LightAt(string name,Vector3 p,Color color,float power,float range)
    {
        var o=new GameObject(name); o.transform.SetParent(group,false); o.transform.position=p;
        var l=o.AddComponent<Light>(); l.type=LightType.Point; l.color=color; l.intensity=power;
        l.range=range; l.shadows=LightShadows.None;
    }
    static ShopFixture Fixture(GameObject o,ShopFixture.ActionType action,string desc="")
    {
        var f=o.AddComponent<ShopFixture>(); f.action=action; f.description=desc;
        f.shift=shift; f.screen=screen; f.sound=sound; return f;
    }
    static void Door(float x,float z,bool service)
    {
        B("Jamb",x-.66f,1.12f,z,.09f,2.24f,.16f,"Trim",true);
        B("Jamb",x+.66f,1.12f,z,.09f,2.24f,.16f,"Trim",true);
        B("Lintel",x,2.23f,z,1.4f,.12f,.16f,"Trim",true);
        var pivot=new GameObject(service?"Service door hinge":"Entrance hinge");
        pivot.transform.SetParent(group,false); pivot.transform.position=V(x-.6f,0,z);
        var panel=B("Door leaf",x,1.1f,z,1.2f,2.16f,.09f,service?"Wood":"Steel",true);
        panel.transform.SetParent(pivot.transform,true);
        var handle=B("Door pull",x+.43f,1.04f,z-.09f,.07f,.25f,.10f,"Paper");
        handle.transform.SetParent(pivot.transform,true);
        var f=Fixture(pivot,service?ShopFixture.ActionType.ServiceDoor:ShopFixture.ActionType.Door);
        f.hinge=pivot.transform;
    }
    static void Shell()
    {
        Group("01 / Building");
        B("Floor slab",0,-.12f,0,12.3f,.24f,10.3f,"Floor",true);
        B("Ceiling",0,3.35f,0,12.3f,.16f,10.3f,"Ceiling",true);
        B("West wall",-6.08f,1.65f,0,.16f,3.3f,10.2f,"Wall",true);
        B("East wall",6.08f,1.65f,0,.16f,3.3f,10.2f,"Wall",true);
        B("Rear wall",0,1.65f,5.08f,12.3f,3.3f,.16f,"Wall",true);
        B("Front sill",-2.65f,.34f,-5.08f,6.7f,.68f,.16f,"Brick",true);
        B("Front sill east",4.15f,.34f,-5.08f,3.7f,.68f,.16f,"Brick",true);
        B("Front header",0,2.94f,-5.08f,12.3f,.72f,.16f,"Brick",true);
        foreach(float x in new float[]{-6,-3.9f,-1.7f,.62f,2.26f,4.2f,6})
            B("Window mullion",x,1.65f,-5.06f,.085f,2.6f,.19f,"Trim",true);
        foreach(var span in new float[][]{new float[]{-4.95f,2},new float[]{-2.8f,2.1f},new float[]{-.54f,2.2f},new float[]{3.23f,1.85f},new float[]{5.1f,1.7f}})
            B("Storefront glass",span[0],1.66f,-5.07f,span[1],1.9f,.025f,"Glass");
        Door(1.44f,-5.04f,false);
        B("Door transom",1.44f,2.55f,-5.07f,1.4f,.3f,.13f,"Steel",true);
        B("West skirting",-5.95f,.13f,0,.08f,.24f,10,"Trim");
        B("East skirting",5.95f,.13f,0,.08f,.24f,10,"Trim");
        B("Storage partition",3.42f,1.6f,4.1f,.14f,3.2f,1.9f,"Wall",true);
        B("Storage partition west",3.78f,1.6f,3.13f,.64f,3.2f,.15f,"Wall",true);
        B("Storage partition east",5.85f,1.6f,3.13f,.28f,3.2f,.15f,"Wall",true);
        B("Storage lintel",4.95f,2.76f,3.13f,1.7f,.88f,.15f,"Wall",true);
        Door(4.95f,3.13f,true);
    }
    static void Sign(string name,float x,float y,float z,float w,float h,string mat)
    {
        B(name+" frame",x,y,z+.025f,w+.07f,h+.07f,.07f,"Wood");
        B(name,x,y,z-.02f,w,h,.025f,mat);
    }
    static void Fixtures()
    {
        Group("02 / Checkout");
        B("Counter plinth",-3.9f,.12f,-1.9f,3.25f,.24f,.86f,"Black",true);
        B("Counter body",-3.9f,.59f,-1.9f,3.2f,.88f,.82f,"Wood",true);
        B("Counter inset",-3.9f,.58f,-2.324f,2.98f,.54f,.025f,"Red");
        B("Counter top",-3.9f,1.07f,-1.9f,3.38f,.13f,.98f,"Trim",true);
        var reg=B("Mechanical register",-4.1f,1.34f,-1.9f,.77f,.43f,.65f,"Steel",true);
        Fixture(reg,ShopFixture.ActionType.Register);
        B("Register display",-4.1f,1.58f,-1.69f,.65f,.17f,.17f,"Black");
        B("Register digits",-4.1f,1.59f,-1.785f,.52f,.12f,.015f,"RegisterFace");
        for(int i=0;i<4;i++) for(int j=0;j<3;j++)
            B("Register key",-4.34f+i*.15f,1.57f,-2.14f+j*.12f,.10f,.045f,.085f,"Paper");
        var phone=B("Desk telephone",-5.15f,1.24f,-1.95f,.49f,.2f,.53f,"Black",true);
        Fixture(phone,ShopFixture.ActionType.Phone);
        B("Handset",-5.15f,1.38f,-1.95f,.49f,.11f,.16f,"Red");
        B("Receipt pad",-2.83f,1.16f,-1.94f,.38f,.045f,.48f,"Paper");
        var bell=B("Shift ledger",-2.82f,1.22f,-1.9f,.29f,.08f,.38f,"Red",true);
        Fixture(bell,ShopFixture.ActionType.Inspect,"Shift ledger / Night receipts are due before the morning delivery.");
        Group("03 / Grocery aisles");
        string[] products={"Oats","Tea","Soup","Cola","Milk","Coffee"};
        foreach(float x in new float[]{-.65f,2.05f}) {
            B("Gondola foot",x,.13f,.55f,.96f,.26f,3.65f,"Black",true);
            B("Gondola spine",x,1.0f,.55f,.12f,1.9f,3.6f,"Steel",true);
            foreach(float z in new float[]{-1.23f,2.33f})
                B("Upright",x,1.06f,z,.11f,2.12f,.11f,"Trim",true);
            for(int tier=0;tier<3;tier++) {
                float y=.34f+tier*.57f;
                B("Shelf",x,y,.55f,1.0f,.075f,3.65f,"Steel",true);
                foreach(int side in new int[]{-1,1}) {
                    B("Price rail",x+side*.49f,y,.55f,.04f,.13f,3.62f,"Paper");
                    for(int i=0;i<8;i++) {
                        float z=-1.00f+i*.44f+(float)random.NextDouble()*.025f;
                        string p=products[(tier+(x>0?2:0)+i/3+(side>0?1:0))%products.Length];
                        float h=.30f+(float)random.NextDouble()*.12f;
                        var item=B("Stock / "+p,x+side*.26f,y+.04f+h/2,z,.33f,h,.35f,p);
                        item.transform.rotation=Quaternion.Euler(0,((float)random.NextDouble()-.5f)*5,0);
                    }
                }
            }
        }
        Group("04 / Refrigeration");
        foreach(float x in new float[]{-4.85f,-3.03f,-1.21f}) {
            var cooler=B("Cooler cabinet",x,1.22f,4.48f,1.68f,2.44f,.98f,"Steel",true);
            Fixture(cooler,ShopFixture.ActionType.Cooler);
            B("Cooler interior",x,1.31f,3.976f,1.47f,1.83f,.035f,"Black");
            for(int tier=0;tier<3;tier++) {
                float y=.52f+tier*.53f;
                B("Cooler shelf",x,y,3.93f,1.45f,.045f,.12f,"Steel");
                for(int i=0;i<6;i++) {
                    var bottle=Shape("Bottle",V(x-.57f+i*.23f,y+.19f,3.90f),V(.16f,.17f,.16f),mats[tier==1?"Cola":"Tea"],false,PrimitiveType.Cylinder);
                    B("Bottle cap",x-.57f+i*.23f,y+.36f,3.90f,.09f,.06f,.09f,"Paper");
                }
            }
            B("Glass door",x,1.34f,3.84f,1.49f,1.84f,.02f,"Glass");
            B("Cooler handle",x+.62f,1.28f,3.79f,.06f,.51f,.08f,"Paper");
            B("Cooler header",x,2.34f,3.94f,1.58f,.22f,.11f,"Cola");
        }
        LightAt("Cooler spill",V(-3,1.8f,3.45f),C("a5c4a4"),1.1f,3.3f);
        Group("05 / Service and signs");
        B("Stock box",5.55f,.28f,4.48f,.65f,.56f,.64f,"Card",true);
        B("Stock box",4.82f,.24f,4.56f,.63f,.48f,.56f,"Card",true);
        B("Stock box",5.52f,.78f,4.48f,.56f,.44f,.57f,"Card",true);
        B("Box tape",5.52f,1.01f,4.48f,.12f,.015f,.57f,"Paper");
        Sign("Coffee poster",-5.90f,1.95f,1.0f,.8f,1.15f,"Poster");
        Sign("Rear sign",1.45f,2.13f,4.96f,1.65f,.74f,"Hours");
        Sign("Market notice",-4.45f,2.64f,-1.75f,1.55f,.45f,"Sign");
        var sw=B("Light switch",3.7f,1.35f,3.01f,.16f,.25f,.07f,"Paper",true);
        var sf=Fixture(sw,ShopFixture.ActionType.Light);
        var bin=Shape("Waste bin",V(-5.4f,.35f,-.95f),V(.38f,.7f,.38f),mats["Steel"],true,PrimitiveType.Cylinder);
        Fixture(bin,ShopFixture.ActionType.Inspect,"Waste bin / Empty for the morning shift.");
    }

    static void WriteWave(string name,int seconds,Func<float,float> sample)
    {
        const int rate=22050;
        string path=Root+"/Audio/"+name+".wav";
        using(var writer=new BinaryWriter(File.Create(path))) {
            int count=rate*seconds;
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36+count*2);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1);
            writer.Write((short)1); writer.Write(rate); writer.Write(rate*2); writer.Write((short)2); writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count*2);
            for(int i=0;i<count;i++) writer.Write((short)(Mathf.Clamp(sample(i/(float)rate),-1,1)*28000));
        }
    }
    static void Audio()
    {
        float noise=0;
        Func<float,float> n=t=>{ noise=noise*.91f+((float)random.NextDouble()*2-1)*.09f; return noise; };
        Func<float,float,float> sin=(f,t)=>Mathf.Sin(2*Mathf.PI*f*t);
        WriteWave("Room hum",4,t=>.19f*sin(60,t)+.09f*sin(120,t)+.04f*sin(180,t)+.09f*n(t));
        WriteWave("Street rumble",4,t=>.1f*sin(42,t)+.06f*sin(47,t)+.45f*n(t));
        WriteWave("Step",1,t=>Mathf.Exp(-t*28)*(.6f*n(t)+.25f*sin(72,t)));
        WriteWave("Door",1,t=>Mathf.Exp(-t*5)*(.35f*n(t)+.14f*sin(75+20*t,t)));
        WriteWave("Switch",1,t=>Mathf.Exp(-t*75)*(.8f*n(t)+.2f*sin(260,t)));
        WriteWave("Register",1,t=>Mathf.Exp(-t*6)*(.25f*sin(740,t)+.18f*sin(1110,t)+.35f*n(t)));
        WriteWave("Phone",1,t=>Mathf.Exp(-t*3)*(.17f*sin(440,t)+.13f*sin(480,t)));
        WriteWave("Click",1,t=>Mathf.Exp(-t*45)*(.55f*n(t)+.12f*sin(220,t)));
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }
    static AudioClip Clip(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/"+n+".wav");
    static void Atmosphere()
    {
        Group("06 / Fluorescents");
        var controlled=new List<Light>();
        foreach(var p in new Vector3[]{V(-3.8f,3.18f,-1.7f),V(-2.6f,3.18f,1.8f),V(1.0f,3.18f,0),V(4.7f,3.18f,1),V(4.8f,3.18f,4.2f)}) {
            B("Fixture housing",p.x,p.y,p.z,.47f,.12f,1.64f,"Steel");
            var tube=B("Diffuser",p.x,p.y-.075f,p.z,.35f,.04f,1.47f,"Glow");
            var o=new GameObject("Fluorescent pool"); o.transform.SetParent(group,false); o.transform.position=p+Vector3.down*.24f;
            var l=o.AddComponent<Light>(); l.type=LightType.Point; l.color=C("d5d9a6");
            l.intensity=2.2f; l.range=4.4f; l.shadows=LightShadows.Soft; l.shadowStrength=.6f;
            controlled.Add(l);
        }
        var switches=UnityEngine.Object.FindObjectsByType<ShopFixture>(FindObjectsSortMode.None);
        foreach(var f in switches) if(f.action==ShopFixture.ActionType.Light) f.lamps=controlled.ToArray();
        LightAt("Street sodium spill",V(1.5f,2.4f,-7.7f),C("e5ad69"),4,8);
        LightAt("Checkout task light",V(-4.3f,2.55f,-2.1f),C("d9bc80"),1.1f,2.7f);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=C("484c46");
        RenderSettings.fog=true; RenderSettings.fogColor=C("292d2a"); RenderSettings.fogDensity=.012f;
        RenderSettings.fogMode=FogMode.ExponentialSquared;
    }
    static void Street()
    {
        Group("07 / Millhaven street");
        B("Asphalt",0,-.27f,-14,44,.3f,18,"Road",true);
        B("Sidewalk",0,-.09f,-6.2f,32,.16f,2.2f,"Concrete",true);
        B("Curb",0,-.06f,-7.3f,32,.2f,.15f,"Concrete");
        B("Opposite pavement",0,-.08f,-18,42,.16f,2,"Concrete");
        B("Warehouse frontage",0,3,-19.2f,40,6,.45f,"Brick");
        for(int x=-18;x<=18;x+=3) {
            B("Warehouse window frame",x,3.5f,-18.91f,1.65f,1.75f,.15f,"Trim");
            B("Warehouse window",x,3.5f,-18.81f,1.38f,1.46f,.04f,x%9==0?"Glow":"Black");
        }
        foreach(float x in new float[]{-9,8}) {
            B("Lamp post",x,2.05f,-7.1f,.12f,4.1f,.12f,"Steel");
            B("Lamp arm",x,4.08f,-7.5f,.12f,.1f,.9f,"Steel");
            B("Lamp head",x,4.03f,-7.9f,.42f,.17f,.58f,"Glow");
            LightAt("Street pool",V(x,3.8f,-7.9f),C("e4b575"),3,7);
        }
        B("Parked sedan chassis",-4,-.01f,-11,4.15f,.52f,1.65f,"Car");
        B("Sedan cabin",-4.1f,.48f,-11,2.12f,.66f,1.46f,"Car");
        B("Sedan roof",-4.1f,.82f,-11,1.68f,.12f,1.43f,"Car");
        foreach(float z in new float[]{-11.74f,-10.26f}) {
            B("Side glass",-4.1f,.57f,z,1.75f,.37f,.035f,"Black");
            foreach(float x in new float[]{-5.3f,-2.7f}) {
                var wheel=Shape("Wheel",V(x,.05f,z),V(.57f,.19f,.57f),mats["Black"],false,PrimitiveType.Cylinder);
                wheel.transform.rotation=Quaternion.Euler(90,0,0);
            }
        }
        for(int i=-5;i<=5;i++) B("Road marking",i*3,-.105f,-14.5f,1.4f,.008f,.075f,"Paper");
    }
    static void Wire(UnityEngine.Object target,string field,UnityEngine.Object value)
    {
        var so=new SerializedObject(target); so.FindProperty(field).objectReferenceValue=value; so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void Player()
    {
        Group("08 / Player and interface");
        var p=new GameObject("Night clerk"); p.transform.SetParent(group,false);
        p.transform.position=V(-3.95f,.06f,-3.35f);
        var cc=p.AddComponent<CharacterController>(); cc.height=1.75f; cc.radius=.29f; cc.center=V(0,.875f,0);
        cc.stepOffset=.25f; cc.skinWidth=.035f;
        var cam=new GameObject("Clerk view"); cam.transform.SetParent(p.transform,false); cam.transform.localPosition=V(0,1.58f,0);
        var camera=cam.AddComponent<Camera>(); camera.fieldOfView=72; camera.nearClipPlane=.055f;
        cam.AddComponent<AudioListener>(); cam.tag="MainCamera";
        var player=p.AddComponent<ShopPlayer>();
        var prefab=PrefabUtility.SaveAsPrefabAsset(p,Root+"/Prefabs/Night Clerk.prefab");
        UnityEngine.Object.DestroyImmediate(p);
        p=(GameObject)PrefabUtility.InstantiatePrefab(prefab); p.transform.SetParent(group,true);
        p.transform.position=V(-3.95f,.06f,-3.35f);
        player=p.GetComponent<ShopPlayer>(); camera=p.GetComponentInChildren<Camera>();
        var ui=new GameObject("Shift interface"); ui.transform.SetParent(group,false);
        screen=ui.AddComponent<ShopScreen>();
        Wire(player,"view",camera); Wire(player,"screen",screen); Wire(player,"sound",sound);
        Wire(screen,"player",player); Wire(screen,"shift",shift); Wire(screen,"sound",sound);
    }
    public static string All()
    {
        if(EditorSceneManager.GetActiveScene().isDirty) throw new Exception("Save the current scene before building.");
        if(File.Exists(Root+"/Scenes/Night Shift.unity")) throw new Exception("Prototype scene already exists. Builder will not overwrite it.");
        foreach(string dir in new string[]{"Scenes","Materials","Textures","Audio","Prefabs"}) Folder(Root+"/"+dir);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Materials(); Audio();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var systems=new GameObject("THE SHOP / Night shift");
        shift=systems.AddComponent<ShiftState>(); sound=systems.AddComponent<ShopSound>();
        sound.roomTone=Clip("Room hum"); sound.streetTone=Clip("Street rumble");
        string[] names={"Step","Door","Switch","Register","Phone","Click"};
        sound.clips=Array.ConvertAll(names,Clip);
        Shell(); Fixtures(); Atmosphere(); Street(); Player();
        foreach(var root in scene.GetRootGameObjects()) if(root!=systems && root.name.Contains(" / ")) root.transform.SetParent(systems.transform,true);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,Root+"/Scenes/Night Shift.unity");
        AssetDatabase.SaveAssets();
        return "Night Shift saved. Objects: "+UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Length;
    }
}
