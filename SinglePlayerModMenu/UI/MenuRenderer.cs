using SinglePlayerModMenu.Core;
using SinglePlayerModMenu.UI.Tabs;
using UnityEngine;

namespace SinglePlayerModMenu.UI
{
    public class MenuRenderer
    {
        private const int WindowId = 749102;
        private static readonly string[] TabNames =
        {
            "Player",
            "World",
            "Chaos",
            "Toybox",
            "Options",
            "Effects",
            "Vars",
            "Triggers",
            "Env",
            "Inspector",
        };

        private readonly ModState _state;
        private readonly MenuTheme _theme = new MenuTheme();
        private readonly EnvironmentTab _environmentTab;
        private readonly DiscoveryTab _discoveryTab;
        private readonly ChaosTab _chaosTab;
        private readonly SpawnerTab _spawnerTab;
        private string _waypointNote = string.Empty;

        public MenuRenderer(ModState state)
        {
            _state = state;
            _environmentTab = new EnvironmentTab(state, _theme);
            _discoveryTab = new DiscoveryTab(state, _theme);
            _chaosTab = new ChaosTab(state, _theme);
            _spawnerTab = new SpawnerTab(state, _theme);
        }

        public void Draw()
        {
            _theme.EnsureInitialized();

            ClampWindowRect();
            _state.WindowRect = GUI.Window(
                WindowId,
                _state.WindowRect,
                DrawWindowContents,
                "Single-Player Sandbox Menu",
                _theme.WindowStyle
            );
            ClampWindowRect();
        }

        private void ClampWindowRect()
        {
            float maxX = Mathf.Max(0f, Screen.width - _state.WindowRect.width);
            float maxY = Mathf.Max(0f, Screen.height - _state.WindowRect.height);
            _state.WindowRect.x = Mathf.Clamp(_state.WindowRect.x, 0f, maxX);
            _state.WindowRect.y = Mathf.Clamp(_state.WindowRect.y, 0f, maxY);
        }

        private void DrawWindowContents(int id)
        {
            // Two compact rows of 5 tabs so every label stays single-line
            DrawTabRow(0, 5);
            GUILayout.Space(4f);
            DrawTabRow(5, 10);
            GUILayout.Space(10f);

            switch (_state.ActiveTab)
            {
                case 0:
                    DrawPlayerTab();
                    break;
                case 1:
                    DrawWorldTab();
                    break;
                case 2:
                    _chaosTab.Draw();
                    break;
                case 3:
                    _spawnerTab.Draw();
                    break;
                case 4:
                    _discoveryTab.DrawOptions();
                    break;
                case 5:
                    _discoveryTab.DrawEffects();
                    break;
                case 6:
                    _discoveryTab.DrawVariables();
                    break;
                case 7:
                    _discoveryTab.DrawTriggers();
                    break;
                case 8:
                    _environmentTab.Draw();
                    break;
                default:
                    DrawInspectorTab();
                    break;
            }

            GUILayout.FlexibleSpace();
            GUILayout.Space(8f);

            if (GUILayout.Button("Reset All to Vanilla", _theme.DangerButtonStyle))
            {
                _state.ResetAllToVanilla();
                _waypointNote = "Restored vanilla settings.";
            }

            GUILayout.Space(4f);
            GUILayout.Label(
                string.Format("Press {0} to toggle · Drag header to move", Plugin.ToggleKey.Value),
                _theme.MutedStyle
            );

            GUI.DragWindow(new Rect(0f, 0f, _state.WindowRect.width, 24f));
        }

        private void DrawTabRow(int start, int end)
        {
            GUILayout.BeginHorizontal();
            for (int i = start; i < end; i++)
            {
                GUIStyle style = _state.ActiveTab == i ? _theme.ActiveTabStyle : _theme.TabStyle;
                if (GUILayout.Button(TabNames[i], style))
                {
                    _state.ActiveTab = i;
                }
            }
            GUILayout.EndHorizontal();
        }

        private void DrawPlayerTab()
        {
            if (GameRefs.PlayerTransform == null)
            {
                GUILayout.Label("Target: NOT FOUND (no object tagged \"Player\")", _theme.MutedStyle);
                if (GUILayout.Button("Try Find CharacterController", _theme.ButtonStyle))
                {
                    _waypointNote = GameRefs.TryFindCharacterControllerFallback()
                        ? "Using: " + GameRefs.PlayerObject.name
                        : "No CharacterController found in this scene.";
                }
                GUILayout.Space(6f);
            }
            else
            {
                GUILayout.Label(
                    string.Format("Target: {0} ({1})", GameRefs.PlayerObject.name, GameRefs.PlayerMoverType),
                    _theme.MutedStyle
                );
                GUILayout.Space(4f);
            }

            GUILayout.Label("Movement Sandbox", _theme.SectionStyle);
            _state.SpeedBoostEnabled = GUILayout.Toggle(_state.SpeedBoostEnabled, " Speed Boost (additive WASD)");
            GUILayout.Label(string.Format("Speed Multiplier: {0:F2}x", _state.SpeedMultiplier), _theme.LabelStyle);
            _state.SpeedMultiplier = GUILayout.HorizontalSlider(_state.SpeedMultiplier, 1.0f, 5.0f);

            _state.SuperJumpEnabled = GUILayout.Toggle(_state.SuperJumpEnabled, " Super Jump (Space)");
            GUILayout.Label(string.Format("Jump Impulse: {0:F1}", _state.JumpImpulse), _theme.LabelStyle);
            _state.JumpImpulse = GUILayout.HorizontalSlider(_state.JumpImpulse, 2.0f, 25.0f);

            _state.FlyEnabled = GUILayout.Toggle(_state.FlyEnabled, " Fly Mode (WASD + Space/E + Ctrl/Q)");
            GUILayout.Label(string.Format("Fly Speed: {0:F1} m/s", _state.FlySpeed), _theme.LabelStyle);
            _state.FlySpeed = GUILayout.HorizontalSlider(_state.FlySpeed, 2.0f, 40.0f);

            GUILayout.Space(8f);
            GUILayout.Label("Character Scale", _theme.SectionStyle);
            _state.ScaleEnabled = GUILayout.Toggle(_state.ScaleEnabled, " Enable Scale Override");
            GUILayout.Label(string.Format("Scale: {0:F2}x", _state.PlayerScale), _theme.LabelStyle);
            _state.PlayerScale = GUILayout.HorizontalSlider(_state.PlayerScale, 0.25f, 3.0f);

            GUILayout.Space(8f);
            GUILayout.Label("Teleport & Waypoints", _theme.SectionStyle);

            if (GameRefs.PlayerTransform == null)
            {
                GUILayout.Label("No object tagged \"Player\" found in this scene.", _theme.MutedStyle);
                return;
            }

            if (GUILayout.Button("Teleport to Crosshair", _theme.ButtonStyle))
            {
                _waypointNote = ChaosController.TeleportToCrosshair()
                    ? "Teleported to raycast hit."
                    : "No surface hit in front of camera.";
            }

            for (int i = 0; i < 3; i++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("Slot " + (i + 1), _theme.MutedStyle, GUILayout.Width(44f));
                if (GUILayout.Button("Save", _theme.TabStyle, GUILayout.Width(54f)))
                {
                    _state.WaypointSlots[i] = GameRefs.PlayerTransform.position;
                    _state.WaypointSlotSet[i] = true;
                    _waypointNote = string.Format("Saved slot {0}.", i + 1);
                }
                GUI.enabled = _state.WaypointSlotSet[i];
                if (GUILayout.Button("Go", _theme.TabStyle, GUILayout.Width(44f)))
                {
                    GameRefs.PlayerTransform.position = _state.WaypointSlots[i];
                    Physics.SyncTransforms();
                    if (GameRefs.PlayerRigidbody != null)
                    {
                        GameRefs.PlayerRigidbody.velocity = Vector3.zero;
                    }
                    _waypointNote = string.Format("Teleported to slot {0}.", i + 1);
                }
                GUI.enabled = true;
                string coords = _state.WaypointSlotSet[i]
                    ? string.Format("({0:F0}, {1:F0}, {2:F0})", _state.WaypointSlots[i].x, _state.WaypointSlots[i].y, _state.WaypointSlots[i].z)
                    : "empty";
                GUILayout.Label(coords, _theme.MutedStyle);
                GUILayout.EndHorizontal();
            }

            if (!string.IsNullOrEmpty(_waypointNote))
            {
                GUILayout.Label(_waypointNote, _theme.MutedStyle);
            }
        }

        private void DrawWorldTab()
        {
            GUILayout.Label("Time Scale", _theme.SectionStyle);
            _state.FreezeTime = GUILayout.Toggle(_state.FreezeTime, " Freeze Time (0.0x)");
            GUILayout.Label(string.Format("Speed: {0:F2}x", _state.TimeScale), _theme.LabelStyle);
            _state.TimeScale = GUILayout.HorizontalSlider(_state.TimeScale, 0.1f, 3.0f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("0.25x", _theme.ButtonStyle)) { _state.FreezeTime = false; _state.TimeScale = 0.25f; }
            if (GUILayout.Button("1.0x", _theme.ButtonStyle)) { _state.FreezeTime = false; _state.TimeScale = 1.0f; }
            if (GUILayout.Button("2.0x", _theme.ButtonStyle)) { _state.FreezeTime = false; _state.TimeScale = 2.0f; }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label("Physics Gravity", _theme.SectionStyle);
            GUILayout.Label(string.Format("Gravity Y: {0:F2} m/s²", _state.GravityY), _theme.LabelStyle);
            _state.GravityY = GUILayout.HorizontalSlider(_state.GravityY, -30f, 10f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Moon", _theme.ButtonStyle)) { _state.GravityY = -1.62f; }
            if (GUILayout.Button("Earth", _theme.ButtonStyle)) { _state.GravityY = -9.81f; }
            if (GUILayout.Button("Zero-G", _theme.ButtonStyle)) { _state.GravityY = 0f; }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label("Camera FOV", _theme.SectionStyle);
            _state.OverrideFov = GUILayout.Toggle(_state.OverrideFov, " Override Main Camera FOV");
            GUILayout.Label(string.Format("FOV: {0:F0}°", _state.CameraFov), _theme.LabelStyle);
            _state.CameraFov = GUILayout.HorizontalSlider(_state.CameraFov, 30f, 120f);
        }

        private void DrawInspectorTab()
        {
            GUILayout.Label("Scene & Runtime", _theme.SectionStyle);
            GUILayout.Label("Scene: " + (GameRefs.ActiveSceneName ?? "(none)"), _theme.LabelStyle);
            GUILayout.Label(string.Format("Time Scale: {0:F2}x", Time.timeScale), _theme.LabelStyle);
            GUILayout.Label(string.Format("Gravity Y: {0:F2} m/s²", Physics.gravity.y), _theme.LabelStyle);
            GUILayout.Label(string.Format("FPS (approx): {0:F0}", 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f)), _theme.LabelStyle);
            GUILayout.Label(string.Format("Spawned Toys: {0}", ChaosController.SpawnedCount), _theme.LabelStyle);

            GUILayout.Space(10f);
            GUILayout.Label("Player", _theme.SectionStyle);
            if (GameRefs.PlayerTransform != null)
            {
                Vector3 p = GameRefs.PlayerTransform.position;
                GUILayout.Label(string.Format("Object: {0} ({1})", GameRefs.PlayerObject.name, GameRefs.PlayerMoverType), _theme.LabelStyle);
                GUILayout.Label(string.Format("Pos: ({0:F2}, {1:F2}, {2:F2})", p.x, p.y, p.z), _theme.LabelStyle);
                if (GameRefs.PlayerRigidbody != null)
                {
                    Vector3 v = GameRefs.PlayerRigidbody.velocity;
                    GUILayout.Label(string.Format("Vel: {0:F2} m/s", v.magnitude), _theme.LabelStyle);
                }
            }
            else
            {
                GUILayout.Label("Player object not found (tag: \"Player\").", _theme.MutedStyle);
            }
        }
    }
}
