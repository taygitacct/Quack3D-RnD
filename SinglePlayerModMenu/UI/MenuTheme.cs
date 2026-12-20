using UnityEngine;

namespace SinglePlayerModMenu.UI
{
    public class MenuTheme
    {
        public GUIStyle WindowStyle { get; private set; }
        public GUIStyle HeaderStyle { get; private set; }
        public GUIStyle SectionStyle { get; private set; }
        public GUIStyle LabelStyle { get; private set; }
        public GUIStyle MutedStyle { get; private set; }
        public GUIStyle ButtonStyle { get; private set; }
        public GUIStyle ActiveTabStyle { get; private set; }
        public GUIStyle TabStyle { get; private set; }
        public GUIStyle DangerButtonStyle { get; private set; }

        private bool _initialized;

        private Texture2D _windowBg;
        private Texture2D _buttonBg;
        private Texture2D _buttonHoverBg;
        private Texture2D _activeTabBg;
        private Texture2D _dangerBg;
        private Texture2D _dangerHoverBg;

        public void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _windowBg = MakeSolidTex(new Color(0.09f, 0.11f, 0.14f, 0.96f));
            _buttonBg = MakeSolidTex(new Color(0.16f, 0.19f, 0.24f, 1.0f));
            _buttonHoverBg = MakeSolidTex(new Color(0.22f, 0.27f, 0.34f, 1.0f));
            _activeTabBg = MakeSolidTex(new Color(0.06f, 0.46f, 0.43f, 1.0f));
            _dangerBg = MakeSolidTex(new Color(0.65f, 0.16f, 0.16f, 1.0f));
            _dangerHoverBg = MakeSolidTex(new Color(0.76f, 0.20f, 0.20f, 1.0f));

            WindowStyle = new GUIStyle(GUI.skin.window)
            {
                padding = new RectOffset(14, 14, 28, 14),
                fontSize = 13,
                fontStyle = FontStyle.Bold,
            };
            WindowStyle.normal.background = _windowBg;
            WindowStyle.onNormal.background = _windowBg;
            WindowStyle.normal.textColor = new Color(0.95f, 0.96f, 0.98f);
            WindowStyle.onNormal.textColor = new Color(0.95f, 0.96f, 0.98f);

            HeaderStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.92f, 0.95f, 0.97f) },
            };

            SectionStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.58f, 0.77f, 0.75f) },
            };

            LabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.86f, 0.89f, 0.92f) },
            };

            MutedStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                normal = { textColor = new Color(0.60f, 0.65f, 0.72f) },
            };

            ButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 12,
                padding = new RectOffset(10, 10, 6, 6),
                normal = { background = _buttonBg, textColor = Color.white },
                hover = { background = _buttonHoverBg, textColor = Color.white },
                active = { background = _activeTabBg, textColor = Color.white },
            };

            TabStyle = new GUIStyle(ButtonStyle)
            {
                fontSize = 11,
                padding = new RectOffset(8, 8, 5, 5),
            };

            ActiveTabStyle = new GUIStyle(TabStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { background = _activeTabBg, textColor = Color.white },
                hover = { background = _activeTabBg, textColor = Color.white },
            };

            DangerButtonStyle = new GUIStyle(ButtonStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { background = _dangerBg, textColor = Color.white },
                hover = { background = _dangerHoverBg, textColor = Color.white },
            };

            _initialized = true;
        }

        private static Texture2D MakeSolidTex(Color color)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }
    }
}
