using SinglePlayerModMenu.Core;
using UnityEngine;

namespace SinglePlayerModMenu.UI.Tabs
{
    public class ChaosTab
    {
        private readonly ModState _state;
        private readonly MenuTheme _theme;
        private Vector2 _scroll;
        private string _status = string.Empty;

        public ChaosTab(ModState state, MenuTheme theme)
        {
            _state = state;
            _theme = theme;
        }

        public void Draw()
        {
            _scroll = GUILayout.BeginScrollView(_scroll);

            GUILayout.Label("Physics Chaos", _theme.SectionStyle);
            bool nextBouncy = GUILayout.Toggle(_state.BouncyWorld, " Bouncy World (high restitution)");
            if (nextBouncy != _state.BouncyWorld)
            {
                _state.BouncyWorld = nextBouncy;
                ChaosController.ApplyBouncyWorld(nextBouncy);
            }

            bool nextFreeze = GUILayout.Toggle(_state.FreezeNearbyPhysics, " Freeze Nearby Dynamic Objects");
            if (nextFreeze != _state.FreezeNearbyPhysics)
            {
                _state.FreezeNearbyPhysics = nextFreeze;
                ChaosController.SetNearbyPhysicsFrozen(nextFreeze, 35f);
            }

            GUILayout.Space(6f);
            GUILayout.Label(string.Format("Shockwave Force: {0:F0}  (Radius: {1:F0}m)", _state.ShockwaveForce, _state.ShockwaveRadius), _theme.LabelStyle);
            _state.ShockwaveForce = GUILayout.HorizontalSlider(_state.ShockwaveForce, 5f, 120f);
            _state.ShockwaveRadius = GUILayout.HorizontalSlider(_state.ShockwaveRadius, 5f, 50f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Shockwave Burst", _theme.ButtonStyle))
            {
                ChaosController.TriggerShockwave(_state.ShockwaveForce, _state.ShockwaveRadius);
                _status = "Shockwave fired.";
            }
            if (GUILayout.Button("Camera Shake", _theme.ButtonStyle))
            {
                ChaosController.TriggerCameraShake();
                _status = "Triggered camera shake.";
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10f);
            GUILayout.Label("Quick Gravity Flips", _theme.SectionStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Invert", _theme.ButtonStyle)) _state.GravityY = 9.81f;
            if (GUILayout.Button("Zero-G", _theme.ButtonStyle)) _state.GravityY = 0f;
            if (GUILayout.Button("Heavy 3x", _theme.ButtonStyle)) _state.GravityY = -29.43f;
            if (GUILayout.Button("Earth", _theme.ButtonStyle)) _state.GravityY = -9.81f;
            GUILayout.EndHorizontal();

            GUILayout.Space(10f);
            GUILayout.Label("Visual Goofs", _theme.SectionStyle);
            _state.BigHeadEnabled = GUILayout.Toggle(_state.BigHeadEnabled, " Big-Head Mode (\"head\" bone search)");
            GUILayout.Label(string.Format("Head Scale: {0:F2}x", _state.HeadScale), _theme.LabelStyle);
            _state.HeadScale = GUILayout.HorizontalSlider(_state.HeadScale, 0.5f, 3.5f);

            _state.DiscoLighting = GUILayout.Toggle(_state.DiscoLighting, " Disco Ambient Lighting");
            GUILayout.Label(string.Format("Cycle Speed: {0:F2}", _state.DiscoSpeed), _theme.LabelStyle);
            _state.DiscoSpeed = GUILayout.HorizontalSlider(_state.DiscoSpeed, 0.1f, 2.0f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Shuffle Obj Scales", _theme.ButtonStyle))
            {
                int n = ChaosController.RandomizeNearbyScales(35f);
                _status = string.Format("Randomized {0} nearby objects.", n);
            }
            if (GUILayout.Button("Restore Scales", _theme.ButtonStyle))
            {
                ChaosController.RestoreScatteredScales();
                _status = "Restored randomized scales.";
            }
            GUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(_status))
            {
                GUILayout.Space(6f);
                GUILayout.Label(_status, _theme.MutedStyle);
            }

            GUILayout.EndScrollView();
        }
    }
}
