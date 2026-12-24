using UnityEngine;
using UnityEngine.InputSystem;

namespace TheShop
{
    public sealed class ShopScreen : MonoBehaviour
    {
        enum Panel { None, Pause, Register, End }
        Panel panel;
        [SerializeField] ShopPlayer player;
        [SerializeField] ShiftState shift;
        [SerializeField] ShopSound sound;
        string notice;
        float noticeUntil;
        int registerStage;
        bool countMismatch, storyPending;
        GUIStyle title, body, small, button;
        Texture2D dark, edge, paper, accent;
        public bool BlocksPlayer => panel != Panel.None;

        void Start()
        {
            if (shift) shift.StoryReady += QueueStory;
            SetPanel(Panel.None);
            Notice("WASD move   /   Mouse look   /   E interact   /   Esc pause", 9);
        }
        void OnDestroy()
        {
            if (shift) shift.StoryReady -= QueueStory;
            if (dark) Destroy(dark);
            if (edge) Destroy(edge);
            if (paper) Destroy(paper);
            if (accent) Destroy(accent);
        }
        void QueueStory() { storyPending = true; }
        void SetPanel(Panel next)
        {
            panel = next;
            Cursor.lockState = next == Panel.None ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = next != Panel.None;
        }
        public void Notice(string text, float duration = 3.5f) { notice = text; noticeUntil = Time.unscaledTime + duration; }
        public void OpenRegister() { registerStage = 0; countMismatch = false; SetPanel(Panel.Register); }
        public void PrintSummary() { if (panel == Panel.Register && registerStage == 0) registerStage = 1; }
        public void VerifyCount(int cents)
        {
            if (panel != Panel.Register || registerStage != 1) return;
            countMismatch = cents != 28463;
            if (!countMismatch) registerStage = 2;
        }
        public void SealRegister()
        {
            if (panel != Panel.Register || registerStage != 2 || !shift) return;
            shift.Complete(ShiftTask.Register);
            SetPanel(Panel.None);
            Notice("Register sealed. Shift total recorded.");
        }
        float Scale => Mathf.Min(Screen.width / 1000f, Screen.height / 650f);
        Vector2 Pointer()
        {
            if (Mouse.current == null || Scale <= 0) return new Vector2(-1000,-1000);
            Vector2 p = Mouse.current.position.ReadValue();
            return new Vector2(p.x / Scale, (Screen.height - p.y) / Scale);
        }
        Rect PanelRect() => new Rect(Screen.width / Scale / 2 - 190, Screen.height / Scale / 2 - 170, 380, 340);
        static Rect At(Rect r, float y, float height) => new Rect(r.x+24,r.y+y,332,height);
        void Update()
        {
            if (storyPending) { storyPending = false; SetPanel(Panel.End); }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            { SetPanel(panel == Panel.None ? Panel.Pause : Panel.None); return; }
            if (panel == Panel.None || Scale <= 0 || Mouse.current == null) return;
            Rect r=PanelRect(); Vector2 p=Pointer();
            if (panel == Panel.Pause && Mouse.current.leftButton.isPressed)
            {
                float value=Mathf.InverseLerp(r.x+24,r.x+356,p.x);
                if (Mathf.Abs(p.y-(r.y+119))<14) player.sensitivity=Mathf.Lerp(.1f,4,value);
                if (Mathf.Abs(p.y-(r.y+171))<14) player.fieldOfView=Mathf.Lerp(55,100,value);
            }
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            if (panel == Panel.Register)
            {
                if (At(r,280,36).Contains(p)) { SetPanel(Panel.None); return; }
                if (registerStage == 1)
                {
                    for (int i=0;i<3;i++)
                        if (At(r,177+i*32,29).Contains(p))
                        {
                            VerifyCount(i == 0 ? 28463 : i == 1 ? 24863 : 28436);
                            if (i == 0 && sound) sound.Play(ShopSound.Kind.Register,player.transform.position);
                            return;
                        }
                }
                else if (At(r,166,43).Contains(p))
                {
                    if (sound) sound.Play(ShopSound.Kind.Register,player.transform.position);
                    if (registerStage == 0) PrintSummary(); else SealRegister();
                }
            }
            else if (panel == Panel.End)
            {
                if (At(r,166,43).Contains(p)) SetPanel(Panel.None);
                else if (At(r,219,38).Contains(p)) Restart();
                else if (At(r,268,38).Contains(p)) Quit();
            }
            else
            {
                if (At(r,193,38).Contains(p)) SetPanel(Panel.None);
                else if (At(r,240,38).Contains(p)) Restart();
                else if (At(r,286,38).Contains(p)) Quit();
            }
        }
        Texture2D Swatch(Color color)
        {
            var t=new Texture2D(1,1); t.SetPixel(0,0,color); t.Apply(); return t;
        }
        void Styles()
        {
            if (title != null) return;
            dark=Swatch(new Color(.065f,.075f,.066f,.96f));
            edge=Swatch(new Color(.33f,.34f,.27f,.95f));
            paper=Swatch(new Color(.83f,.81f,.68f));
            accent=Swatch(new Color(.72f,.55f,.29f));
            title=new GUIStyle(GUI.skin.label) { fontSize=23, fontStyle=FontStyle.Bold };
            title.normal.textColor=new Color(.88f,.84f,.69f);
            body=new GUIStyle(GUI.skin.label) { fontSize=16, wordWrap=true };
            body.normal.textColor=new Color(.85f,.83f,.72f);
            small=new GUIStyle(body) { fontSize=12 };
            small.normal.textColor=new Color(.72f,.71f,.59f);
            button=new GUIStyle(body) { padding=new RectOffset(12,12,4,4), alignment=TextAnchor.MiddleLeft };
            button.normal.textColor=Color.white;
        }
        void Box(Rect r)
        {
            GUI.DrawTexture(r,edge);
            GUI.DrawTexture(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),dark);
        }
        void Button(Rect r,string text)
        {
            GUI.DrawTexture(r,r.Contains(Pointer()) ? accent : edge);
            GUI.Label(r,text,button);
        }
        void Slider(Rect r,float value)
        {
            GUI.DrawTexture(new Rect(r.x,r.y+7,r.width,4),edge);
            GUI.DrawTexture(new Rect(r.x+value*(r.width-12),r.y,12,18),accent);
        }
        void OnGUI()
        {
            Styles();
            float scale=Scale;
            if (scale<=0) return;
            Matrix4x4 old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            float w=Screen.width/scale,h=Screen.height/scale;
            if (panel == Panel.None)
            {
                GUI.DrawTexture(new Rect(w/2-2,h/2-2,4,4),paper);
                var target=player ? player.Target : null;
                if (target) { Box(new Rect(w/2-105,h/2+20,210,32)); GUI.Label(new Rect(w/2-94,h/2+24,200,26),"E   /   "+target.Prompt,body); }
                Box(new Rect(22,22,280,104));
                GUI.Label(new Rect(34,28,250,20),"MILLHAVEN   /   NIGHT SHIFT",small);
                string[] labels={"Close the register","Check the coolers","Check the service door"};
                for(int i=0;i<3;i++) GUI.Label(new Rect(34,48+i*23,265,24),
                    (shift && shift.IsDone((ShiftTask)i) ? "[x]  " : "[ ]  ")+labels[i]+
                    (i==1 && shift ? "  "+shift.CoolersVisited+"/3" : ""),body);
                if(noticeUntil>Time.unscaledTime || (shift && shift.IsStoryReady))
                {
                    Box(new Rect(w/2-280,h-72,560,48));
                    GUI.Label(new Rect(w/2-266,h-62,532,32),shift && shift.IsStoryReady ? "Shift secured. Awaiting the next scene." : notice,body);
                }
            }
            else
            {
                Rect r=PanelRect(); float x=r.x,y=r.y;
                Box(r);
                if(panel==Panel.Register)
                {
                    GUI.Label(new Rect(x+24,y+18,330,32),"CASH REGISTER",title);
                    GUI.Label(new Rect(x+24,y+57,330,28),"END OF SHIFT  /  TERMINAL 01",small);
                    GUI.DrawTexture(At(r,91,58),edge);
                    GUI.Label(new Rect(x+36,y+101,310,40),"TOTAL     $  284.63",title);
                    if(registerStage==1)
                    {
                        GUI.Label(At(r,151,24),countMismatch ? "Count mismatch. Try again." : "Select the counted drawer total",small);
                        string[] totals={"$ 284.63","$ 248.63","$ 284.36"};
                        for(int i=0;i<3;i++) Button(At(r,177+i*32,29),totals[i]);
                    }
                    else Button(At(r,166,43),registerStage==0 ? "Print shift summary" : "Close and seal register");
                    Button(At(r,280,36),"Return to floor");
                }
                else if(panel==Panel.End)
                {
                    GUI.Label(new Rect(x+24,y+22,332,38),"SHIFT SECURED",title);
                    GUI.Label(At(r,72,80),"The register is sealed. The coolers and service door have been checked. The store is ready for the next scene.",body);
                    Button(At(r,166,43),"Continue exploring");
                    Button(At(r,219,38),"Restart episode");
                    Button(At(r,268,38),"End session");
                }
                else
                {
                    GUI.Label(At(r,18,32),"THE SHOP  /  PAUSED",title);
                    GUI.Label(At(r,57,22),"CONTROL SETTINGS",small);
                    GUI.Label(At(r,83,23),"Mouse sensitivity   "+player.sensitivity.ToString("0.0"),body);
                    Slider(At(r,110,18),Mathf.InverseLerp(.1f,4,player.sensitivity));
                    GUI.Label(At(r,135,23),"Field of view   "+player.fieldOfView.ToString("0"),body);
                    Slider(At(r,162,18),Mathf.InverseLerp(55,100,player.fieldOfView));
                    Button(At(r,193,38),"Resume shift");
                    Button(At(r,240,38),"Restart episode");
                    Button(At(r,286,38),"End session");
                }
            }
            GUI.matrix=old;
        }
        void Restart() { var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene(); UnityEngine.SceneManagement.SceneManager.LoadScene(scene.name); }
        void Quit()
        {
            SetPanel(Panel.None);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
    }
}