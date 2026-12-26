
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TheShop
{
    public sealed class ShopScreen : MonoBehaviour
    {
        enum Panel { None, Pause, Register, End, Options }

        Panel panel;

        [SerializeField] ShopPlayer player;
        [SerializeField] ShiftState shift;
        [SerializeField] ShopSound sound;

        [Header("UI Sounds")]
        [SerializeField] AudioClip openSound;
        [SerializeField] AudioClip menuSound;
        [SerializeField] AudioClip hoverSound;

        AudioSource uiAudio;
        string hoveredButton;

        string notice;
        float noticeUntil;

        int registerStage;
        bool countMismatch;
        bool storyPending;

        GUIStyle title;
        GUIStyle body;
        GUIStyle small;
        GUIStyle button;

        Texture2D background;
        Texture2D border;
        Texture2D accent;

        public bool BlocksPlayer => panel != Panel.None;

        void Start()
        {
            uiAudio = gameObject.AddComponent<AudioSource>();
            uiAudio.playOnAwake = false;
            uiAudio.spatialBlend = 0f;
            uiAudio.ignoreListenerPause = true;

            if (shift)
                shift.StoryReady += QueueStory;

            SetPanel(Panel.None);

            Notice(
                "WASD move   /   Mouse look   /   E interact   /   Esc pause",
                9
            );
        }

        void OnDestroy()
        {
            if (shift)
                shift.StoryReady -= QueueStory;

            Time.timeScale = 1f;

            if (background) Destroy(background);
            if (border) Destroy(border);
            if (accent) Destroy(accent);
        }

        void QueueStory()
        {
            storyPending = true;
        }

        void SetPanel(Panel next)
        {
            panel = next;

            bool paused = next != Panel.None;

            Time.timeScale = paused ? 0f : 1f;

            Cursor.lockState = paused
                ? CursorLockMode.None
                : CursorLockMode.Locked;

            Cursor.visible = paused;

            hoveredButton = null;
        }

        public void Notice(string text, float duration = 3.5f)
        {
            notice = text;
            noticeUntil = Time.unscaledTime + duration;
        }

        void PlayUISound(AudioClip clip)
        {
            if (clip == null || uiAudio == null)
                return;

            uiAudio.PlayOneShot(clip);
        }

        public void OpenRegister()
        {
            registerStage = 0;
            countMismatch = false;
            SetPanel(Panel.Register);
        }

        public void PrintSummary()
        {
            if (panel == Panel.Register && registerStage == 0)
                registerStage = 1;
        }

        public void VerifyCount(int cents)
        {
            if (panel != Panel.Register || registerStage != 1)
                return;

            countMismatch = cents != 28463;

            if (!countMismatch)
                registerStage = 2;
        }

        public void SealRegister()
        {
            if (panel != Panel.Register || registerStage != 2 || !shift)
                return;

            shift.Complete(ShiftTask.Register);

            SetPanel(Panel.None);

            Notice("Register sealed. Shift total recorded.");
        }

        void Update()
        {
            if (storyPending)
            {
                storyPending = false;
                SetPanel(Panel.End);
            }

            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (panel == Panel.None)
                {
                    SetPanel(Panel.Pause);
                    PlayUISound(openSound);
                }
                else
                {
                    SetPanel(Panel.None);
                }
            }
        }

        Texture2D MakeTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        void PrepareStyles()
        {
            if (title != null)
                return;

            background = MakeTexture(
                new Color(0.055f, 0.065f, 0.055f, 0.98f)
            );

            border = MakeTexture(
                new Color(0.30f, 0.31f, 0.24f, 1f)
            );

            accent = MakeTexture(
                new Color(0.65f, 0.48f, 0.25f, 1f)
            );

            title = new GUIStyle(GUI.skin.label);
            title.fontSize = 25;
            title.fontStyle = FontStyle.Bold;
            title.normal.textColor = new Color(0.88f, 0.83f, 0.67f);

            body = new GUIStyle(GUI.skin.label);
            body.fontSize = 16;
            body.normal.textColor = new Color(0.82f, 0.81f, 0.70f);

            small = new GUIStyle(body);
            small.fontSize = 12;
            small.normal.textColor = new Color(0.65f, 0.65f, 0.55f);

            button = new GUIStyle(GUI.skin.button);
            button.fontSize = 16;
            button.alignment = TextAnchor.MiddleLeft;
            button.padding = new RectOffset(14, 10, 5, 5);

            button.normal.textColor = Color.white;
            button.hover.textColor = new Color(1f, 0.85f, 0.55f);
            button.active.textColor = Color.white;

            button.normal.background = border;
            button.hover.background = accent;
            button.active.background = accent;
        }

        void DrawWindow(Rect rect)
        {
            GUI.DrawTexture(rect, border);

            GUI.DrawTexture(
                new Rect(
                    rect.x + 2,
                    rect.y + 2,
                    rect.width - 4,
                    rect.height - 4
                ),
                background
            );
        }

        bool MenuButton(float x, float y, float width, string text)
        {
            Rect rect = new Rect(x, y, width, 38);

            if (Event.current.type == EventType.Repaint)
            {
                if (rect.Contains(Event.current.mousePosition))
                {
                    if (hoveredButton != text)
                    {
                        hoveredButton = text;
                        PlayUISound(hoverSound);
                    }
                }
                else if (hoveredButton == text)
                {
                    hoveredButton = null;
                }
            }

            if (GUI.Button(rect, text, button))
            {
                PlayUISound(menuSound);
                return true;
            }

            return false;
        }

        void OnGUI()
        {
            PrepareStyles();

            GUI.color = Color.white;

            float scale = Mathf.Min(
                Screen.width / 1000f,
                Screen.height / 650f
            );

            if (scale <= 0)
                return;

            Matrix4x4 oldMatrix = GUI.matrix;

            GUI.matrix = Matrix4x4.Scale(
                new Vector3(scale, scale, 1f)
            );

            float width = Screen.width / scale;
            float height = Screen.height / scale;

            if (panel == Panel.None)
            {
                DrawHUD(width, height);
            }
            else
            {
                float windowWidth = panel == Panel.Pause
                    ? width / 3f
                    : 420f;

                float windowHeight = panel == Panel.Pause
                    ? 490f
                    : 360f;

                if (panel == Panel.Register)
                    windowHeight = 390f;

                Rect window;

                if (panel == Panel.Pause)
                {
                    window = new Rect(
                        0,
                        0,
                        windowWidth,
                        height
                    );
                }
                else
                {
                    window = new Rect(
                        (width - windowWidth) / 2,
                        (height - windowHeight) / 2,
                        windowWidth,
                        windowHeight
                    );
                }

                DrawWindow(window);

                float x = window.x + 28;
                float y = window.y + 24;
                float buttonWidth = windowWidth - 56;

                if (panel == Panel.Pause)
                    DrawPause(x, y, buttonWidth);

                else if (panel == Panel.Options)
                    DrawOptions(x, y, buttonWidth);

                else if (panel == Panel.Register)
                    DrawRegister(x, y, buttonWidth);

                else if (panel == Panel.End)
                    DrawEnd(x, y, buttonWidth);
            }

            GUI.matrix = oldMatrix;
            GUI.color = Color.white;
        }

        void DrawHUD(float width, float height)
        {
            GUI.DrawTexture(
                new Rect(width / 2 - 2, height / 2 - 2, 4, 4),
                border
            );

            DrawWindow(new Rect(22, 22, 300, 112));

            GUI.Label(
                new Rect(36, 29, 270, 22),
                "MILLHAVEN  /  NIGHT SHIFT",
                small
            );

            string[] labels =
            {
                "Close the register",
                "Check the coolers",
                "Check the service door"
            };

            for (int i = 0; i < 3; i++)
            {
                bool completed = shift && shift.IsDone((ShiftTask)i);

                string line = (completed ? "[x]  " : "[ ]  ") + labels[i];

                if (i == 1 && shift)
                    line += "  " + shift.CoolersVisited + "/3";

                GUI.Label(
                    new Rect(36, 52 + i * 23, 270, 24),
                    line,
                    body
                );
            }

            if (noticeUntil > Time.unscaledTime ||
                (shift && shift.IsStoryReady))
            {
                DrawWindow(
                    new Rect(width / 2 - 280, height - 72, 560, 48)
                );

                string message = shift && shift.IsStoryReady
                    ? "Shift secured. Awaiting the next scene."
                    : notice;

                GUI.Label(
                    new Rect(width / 2 - 264, height - 61, 530, 30),
                    message,
                    body
                );
            }
        }

        void DrawPause(float x, float y, float buttonWidth)
        {
            GUI.Label(
                new Rect(x, y, buttonWidth, 38),
                "THE SLOP",
                title
            );

            GUI.Label(
                new Rect(x, y + 34, buttonWidth, 22),
                "MILLHAVEN  /  PAUSED",
                small
            );

            y += 78;

            if (MenuButton(x, y, buttonWidth, "CONTINUE"))
                SetPanel(Panel.None);

            y += 46;

            if (MenuButton(x, y, buttonWidth, "SAVE GAME"))
                Notice("Save system is not implemented yet.");

            y += 46;

            if (MenuButton(x, y, buttonWidth, "LOAD GAME"))
                Notice("Load system is not implemented yet.");

            y += 46;

            if (MenuButton(x, y, buttonWidth, "OPTIONS"))
                SetPanel(Panel.Options);

            y += 46;

            if (MenuButton(x, y, buttonWidth, "MAIN MENU"))
                Notice("Main menu scene has not been created yet.");

            y += 46;

            if (MenuButton(x, y, buttonWidth, "QUIT TO WINDOWS"))
                Quit();
        }

        void DrawOptions(float x, float y, float buttonWidth)
        {
            GUI.Label(
                new Rect(x, y, buttonWidth, 38),
                "OPTIONS",
                title
            );

            y += 65;

            if (player)
            {
                GUI.Label(
                    new Rect(x, y, buttonWidth, 25),
                    "Mouse sensitivity: " + player.sensitivity.ToString("0.0"),
                    body
                );

                y += 30;

                player.sensitivity = GUI.HorizontalSlider(
                    new Rect(x, y, buttonWidth, 20),
                    player.sensitivity,
                    0.1f,
                    4f
                );

                y += 42;

                GUI.Label(
                    new Rect(x, y, buttonWidth, 25),
                    "Field of view: " + player.fieldOfView.ToString("0"),
                    body
                );

                y += 30;

                player.fieldOfView = GUI.HorizontalSlider(
                    new Rect(x, y, buttonWidth, 20),
                    player.fieldOfView,
                    55f,
                    100f
                );
            }

            y += 55;

            if (MenuButton(x, y, buttonWidth, "BACK"))
                SetPanel(Panel.Pause);
        }

        void DrawRegister(float x, float y, float buttonWidth)
        {
            GUI.Label(
                new Rect(x, y, buttonWidth, 38),
                "CASH REGISTER",
                title
            );

            GUI.Label(
                new Rect(x, y + 38, buttonWidth, 22),
                "END OF SHIFT  /  TERMINAL 01",
                small
            );

            y += 85;

            GUI.Label(
                new Rect(x, y, buttonWidth, 35),
                "TOTAL     $ 284.63",
                title
            );

            y += 55;

            if (registerStage == 1)
            {
                GUI.Label(
                    new Rect(x, y, buttonWidth, 24),
                    countMismatch
                        ? "Count mismatch. Try again."
                        : "Select the counted drawer total",
                    small
                );

                y += 32;

                string[] totals =
                {
                    "$ 284.63",
                    "$ 248.63",
                    "$ 284.36"
                };

                for (int i = 0; i < totals.Length; i++)
                {
                    if (MenuButton(x, y, buttonWidth, totals[i]))
                    {
                        VerifyCount(
                            i == 0 ? 28463 :
                            i == 1 ? 24863 : 28436
                        );

                        if (i == 0 && sound && player)
                            sound.Play(
                                ShopSound.Kind.Register,
                                player.transform.position
                            );
                    }

                    y += 43;
                }
            }
            else
            {
                string action = registerStage == 0
                    ? "PRINT SHIFT SUMMARY"
                    : "CLOSE AND SEAL REGISTER";

                if (MenuButton(x, y, buttonWidth, action))
                {
                    if (sound && player)
                        sound.Play(
                            ShopSound.Kind.Register,
                            player.transform.position
                        );

                    if (registerStage == 0)
                        PrintSummary();
                    else
                        SealRegister();
                }
            }

            y += 48;

            if (MenuButton(x, y, buttonWidth, "RETURN TO FLOOR"))
                SetPanel(Panel.None);
        }

        void DrawEnd(float x, float y, float buttonWidth)
        {
            GUI.Label(
                new Rect(x, y, buttonWidth, 38),
                "ALPHA COMPLETE",
                title
            );

            GUI.Label(
                new Rect(x, y + 48, buttonWidth, 25),
                "YOU SURVIVED THE SHIFT",
                body
            );

            GUI.Label(
                new Rect(x, y + 82, buttonWidth, 25),
                "All assigned tasks completed.",
                small
            );

            y += 135;

            if (MenuButton(x, y, buttonWidth, "CONTINUE EXPLORING"))
                SetPanel(Panel.None);

            y += 46;

            if (MenuButton(x, y, buttonWidth, "RESTART EPISODE"))
                Restart();

            y += 46;

            if (MenuButton(x, y, buttonWidth, "END SESSION"))
                Quit();
        }

        void Restart()
        {
            Time.timeScale = 1f;

            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }

        void Quit()
        {
            Time.timeScale = 1f;

            SetPanel(Panel.None);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
