using SinglePlayerModMenu.Core;
using UnityEngine;

namespace SinglePlayerModMenu.UI.Tabs
{
    public class SpawnerTab
    {
        private static readonly PrimitiveType[] Shapes =
        {
            PrimitiveType.Cube,
            PrimitiveType.Sphere,
            PrimitiveType.Capsule,
            PrimitiveType.Cylinder,
        };

        private readonly ModState _state;
        private readonly MenuTheme _theme;
        private Vector2 _scroll;
        private string _status = string.Empty;

        public SpawnerTab(ModState state, MenuTheme theme)
        {
            _state = state;
            _theme = theme;
        }

        public void Draw()
        {
            _scroll = GUILayout.BeginScrollView(_scroll);

            GUILayout.Label("Toybox Primitive Spawner", _theme.SectionStyle);
            GUILayout.Label("Spawn interactive physics toys in any Unity scene.", _theme.MutedStyle);

            GUILayout.BeginHorizontal();
            for (int i = 0; i < Shapes.Length; i++)
            {
                GUIStyle style = _state.SpawnShapeIndex == i ? _theme.ActiveTabStyle : _theme.TabStyle;
                if (GUILayout.Button(Shapes[i].ToString(), style))
                {
                    _state.SpawnShapeIndex = i;
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            GUILayout.Label(string.Format("Scale: {0:F2}m", _state.SpawnScale), _theme.LabelStyle);
            _state.SpawnScale = GUILayout.HorizontalSlider(_state.SpawnScale, 0.25f, 4.0f);

            GUILayout.Label(string.Format("Launch Speed: {0:F1} m/s", _state.SpawnLaunchSpeed), _theme.LabelStyle);
            _state.SpawnLaunchSpeed = GUILayout.HorizontalSlider(_state.SpawnLaunchSpeed, 0f, 30f);

            _state.SpawnWithPhysics = GUILayout.Toggle(_state.SpawnWithPhysics, " Add Rigidbody (physics)");
            _state.SpawnBouncy = GUILayout.Toggle(_state.SpawnBouncy, " Bouncy Material");
            _state.SpawnRandomColor = GUILayout.Toggle(_state.SpawnRandomColor, " Random Color");

            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Spawn Ahead", _theme.ButtonStyle))
            {
                SpawnOne();
            }
            if (GUILayout.Button("Launch Forward", _theme.ButtonStyle))
            {
                SpawnOne(true);
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Spawn Tower (5)", _theme.ButtonStyle))
            {
                SpawnTower(5);
            }
            if (GUILayout.Button("Cannon Volley (6)", _theme.ButtonStyle))
            {
                SpawnVolley(6);
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10f);
            GUILayout.Label(string.Format("Active Toys: {0}", ChaosController.SpawnedCount), _theme.LabelStyle);
            if (GUILayout.Button("Clear All Spawned Toys", _theme.ButtonStyle))
            {
                ChaosController.ClearSpawnedObjects();
                _status = "Cleared all spawned toys.";
            }

            if (!string.IsNullOrEmpty(_status))
            {
                GUILayout.Space(6f);
                GUILayout.Label(_status, _theme.MutedStyle);
            }

            GUILayout.EndScrollView();
        }

        private Vector3 GetBaseSpawnPosition(out Vector3 forward)
        {
            if (GameRefs.MainCamera != null)
            {
                forward = GameRefs.MainCamera.transform.forward;
                return GameRefs.MainCamera.transform.position + forward * (2.5f + _state.SpawnScale);
            }
            if (GameRefs.PlayerTransform != null)
            {
                forward = GameRefs.PlayerTransform.forward;
                return GameRefs.PlayerTransform.position + forward * (2.5f + _state.SpawnScale) + Vector3.up * 1.5f;
            }
            forward = Vector3.forward;
            return new Vector3(0f, 2f, 3f);
        }

        private void SpawnOne(bool forceLaunch = false)
        {
            Vector3 forward;
            Vector3 pos = GetBaseSpawnPosition(out forward);
            Vector3 vel = forceLaunch || _state.SpawnLaunchSpeed > 0.1f
                ? forward * Mathf.Max(_state.SpawnLaunchSpeed, forceLaunch ? 12f : 0f)
                : Vector3.zero;
            PrimitiveType shape = Shapes[Mathf.Clamp(_state.SpawnShapeIndex, 0, Shapes.Length - 1)];
            ChaosController.SpawnPrimitive(shape, _state.SpawnScale, _state.SpawnWithPhysics || forceLaunch, _state.SpawnBouncy, _state.SpawnRandomColor, pos, vel);
            _status = "Spawned " + shape + ".";
        }

        private void SpawnTower(int count)
        {
            Vector3 forward;
            Vector3 pos = GetBaseSpawnPosition(out forward);
            PrimitiveType shape = Shapes[Mathf.Clamp(_state.SpawnShapeIndex, 0, Shapes.Length - 1)];
            for (int i = 0; i < count; i++)
            {
                Vector3 stackPos = pos + Vector3.up * (i * (_state.SpawnScale + 0.05f));
                ChaosController.SpawnPrimitive(shape, _state.SpawnScale, _state.SpawnWithPhysics, _state.SpawnBouncy, _state.SpawnRandomColor, stackPos, Vector3.zero);
            }
            _status = string.Format("Built {0}-block tower.", count);
        }

        private void SpawnVolley(int count)
        {
            Vector3 forward;
            Vector3 origin = GetBaseSpawnPosition(out forward);
            PrimitiveType shape = Shapes[Mathf.Clamp(_state.SpawnShapeIndex, 0, Shapes.Length - 1)];
            float speed = Mathf.Max(_state.SpawnLaunchSpeed, 14f);
            for (int i = 0; i < count; i++)
            {
                Vector3 spread = Random.insideUnitSphere * 0.4f;
                ChaosController.SpawnPrimitive(shape, _state.SpawnScale, true, _state.SpawnBouncy, _state.SpawnRandomColor, origin + spread, (forward + spread * 0.25f).normalized * speed);
            }
            _status = string.Format("Launched {0} {1}s.", count, shape);
        }
    }
}
