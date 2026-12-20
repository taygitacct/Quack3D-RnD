using System;
using System.Collections.Generic;
using UnityEngine;

namespace SinglePlayerModMenu.Core
{
    public static class ChaosController
    {
        private static readonly List<GameObject> SpawnedObjects = new List<GameObject>();
        private static readonly Dictionary<Transform, Vector3> SavedScales = new Dictionary<Transform, Vector3>();
        private static readonly Dictionary<Collider, PhysicsMaterial> SavedMaterials = new Dictionary<Collider, PhysicsMaterial>();
        private static readonly Dictionary<Rigidbody, bool> SavedKinematic = new Dictionary<Rigidbody, bool>();
        private static readonly Dictionary<Transform, Vector3> SavedHeadScales = new Dictionary<Transform, Vector3>();

        private static PhysicsMaterial _bouncyMaterial;
        private static Color _vanillaAmbient = Color.gray;
        private static bool _hasVanillaAmbient;
        private static Vector3 _shakeOriginalOffset;
        private static float _shakeTimer;
        private static Transform _lastShakeCamera;

        public static int SpawnedCount
        {
            get { return SpawnedObjects.Count; }
        }

        public static void EnsureVanillaAmbient()
        {
            if (!_hasVanillaAmbient)
            {
                _vanillaAmbient = RenderSettings.ambientLight;
                _hasVanillaAmbient = true;
            }
        }

        public static void UpdatePerFrame(ModState state)
        {
            EnsureVanillaAmbient();

            // Disco / Rainbow Ambient Lighting
            if (state.DiscoLighting)
            {
                float hue = Mathf.Repeat(Time.unscaledTime * state.DiscoSpeed, 1f);
                RenderSettings.ambientLight = Color.HSVToRGB(hue, 0.75f, 1f);
            }
            else if (state.WasDiscoActive)
            {
                RenderSettings.ambientLight = _vanillaAmbient;
            }
            state.WasDiscoActive = state.DiscoLighting;

            // Big-Head Mode (heuristic transform name search under Player)
            ApplyBigHead(state);

            // Screen Shake pulse
            if (_shakeTimer > 0f && _lastShakeCamera != null)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                if (_shakeTimer <= 0f)
                {
                    _lastShakeCamera.localPosition = _shakeOriginalOffset;
                }
                else
                {
                    float amp = 0.25f * (_shakeTimer / 0.35f);
                    _lastShakeCamera.localPosition = _shakeOriginalOffset + UnityEngine.Random.insideUnitSphere * amp;
                }
            }
        }

        public static void TriggerCameraShake()
        {
            if (GameRefs.MainCamera == null) return;
            _lastShakeCamera = GameRefs.MainCamera.transform;
            if (_shakeTimer <= 0f)
            {
                _shakeOriginalOffset = _lastShakeCamera.localPosition;
            }
            _shakeTimer = 0.35f;
        }

        public static void TriggerShockwave(float force, float radius)
        {
            Vector3 origin = GameRefs.PlayerTransform != null
                ? GameRefs.PlayerTransform.position
                : (GameRefs.MainCamera != null ? GameRefs.MainCamera.transform.position : Vector3.zero);

            Collider[] hits = Physics.OverlapSphere(origin, radius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider col = hits[i];
                if (col == null) continue;
                if (GameRefs.PlayerTransform != null && col.transform.IsChildOf(GameRefs.PlayerTransform))
                {
                    continue;
                }

                Rigidbody rb = col.attachedRigidbody;
                if (rb != null && !rb.isKinematic)
                {
                    rb.AddExplosionForce(force, origin, radius, 1.5f, ForceMode.Impulse);
                }
            }
        }

        public static void ApplyBouncyWorld(bool enabled)
        {
            if (enabled)
            {
                if (_bouncyMaterial == null)
                {
                    _bouncyMaterial = new PhysicsMaterial("SandboxBouncy");
                    _bouncyMaterial.hideFlags = HideFlags.HideAndDontSave;
                    _bouncyMaterial.bounciness = 0.95f;
                    _bouncyMaterial.bounceCombine = PhysicsMaterialCombine.Maximum;
                    _bouncyMaterial.dynamicFriction = 0.1f;
                    _bouncyMaterial.staticFriction = 0.1f;
                }

                Collider[] cols = UnityEngine.Object.FindObjectsOfType<Collider>();
                int limit = Math.Min(cols.Length, 250);
                for (int i = 0; i < limit; i++)
                {
                    Collider c = cols[i];
                    if (c == null) continue;
                    if (!SavedMaterials.ContainsKey(c))
                    {
                        SavedMaterials[c] = c.sharedMaterial;
                    }
                    c.sharedMaterial = _bouncyMaterial;
                }
            }
            else
            {
                foreach (KeyValuePair<Collider, PhysicsMaterial> kv in SavedMaterials)
                {
                    if (kv.Key != null)
                    {
                        kv.Key.sharedMaterial = kv.Value;
                    }
                }
                SavedMaterials.Clear();
            }
        }

        public static void SetNearbyPhysicsFrozen(bool frozen, float radius)
        {
            if (frozen)
            {
                Vector3 origin = GameRefs.PlayerTransform != null
                    ? GameRefs.PlayerTransform.position
                    : Vector3.zero;
                Collider[] hits = Physics.OverlapSphere(origin, radius);
                for (int i = 0; i < hits.Length; i++)
                {
                    Rigidbody rb = hits[i] != null ? hits[i].attachedRigidbody : null;
                    if (rb == null) continue;
                    if (GameRefs.PlayerTransform != null && rb.transform.IsChildOf(GameRefs.PlayerTransform)) continue;
                    if (!SavedKinematic.ContainsKey(rb))
                    {
                        SavedKinematic[rb] = rb.isKinematic;
                    }
                    rb.isKinematic = true;
                }
            }
            else
            {
                foreach (KeyValuePair<Rigidbody, bool> kv in SavedKinematic)
                {
                    if (kv.Key != null)
                    {
                        kv.Key.isKinematic = kv.Value;
                    }
                }
                SavedKinematic.Clear();
            }
        }

        public static int RandomizeNearbyScales(float radius)
        {
            if (GameRefs.MainCamera == null) return 0;
            Vector3 origin = GameRefs.PlayerTransform != null
                ? GameRefs.PlayerTransform.position
                : GameRefs.MainCamera.transform.position;

            Collider[] hits = Physics.OverlapSphere(origin, radius);
            int changed = 0;
            for (int i = 0; i < hits.Length; i++)
            {
                Rigidbody rb = hits[i] != null ? hits[i].attachedRigidbody : null;
                if (rb == null) continue;
                Transform t = rb.transform;
                if (GameRefs.PlayerTransform != null && t.IsChildOf(GameRefs.PlayerTransform)) continue;
                if (!SavedScales.ContainsKey(t))
                {
                    SavedScales[t] = t.localScale;
                }
                float factor = UnityEngine.Random.Range(0.4f, 2.2f);
                t.localScale = SavedScales[t] * factor;
                changed++;
            }
            return changed;
        }

        public static void RestoreScatteredScales()
        {
            foreach (KeyValuePair<Transform, Vector3> kv in SavedScales)
            {
                if (kv.Key != null)
                {
                    kv.Key.localScale = kv.Value;
                }
            }
            SavedScales.Clear();
        }

        public static GameObject SpawnPrimitive(
            PrimitiveType type,
            float scale,
            bool addPhysics,
            bool bouncy,
            bool randomColor,
            Vector3 position,
            Vector3 initialVelocity
        )
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = "Sandbox_" + type;
            go.transform.position = position;
            go.transform.localScale = Vector3.one * Mathf.Clamp(scale, 0.15f, 8f);

            if (randomColor)
            {
                Renderer r = go.GetComponent<Renderer>();
                if (r != null && r.material != null)
                {
                    r.material.color = Color.HSVToRGB(UnityEngine.Random.value, 0.72f, 0.92f);
                }
            }

            if (bouncy)
            {
                if (_bouncyMaterial == null)
                {
                    _bouncyMaterial = new PhysicsMaterial("SandboxBouncy");
                    _bouncyMaterial.hideFlags = HideFlags.HideAndDontSave;
                    _bouncyMaterial.bounciness = 0.95f;
                    _bouncyMaterial.bounceCombine = PhysicsMaterialCombine.Maximum;
                }
                Collider col = go.GetComponent<Collider>();
                if (col != null)
                {
                    col.sharedMaterial = _bouncyMaterial;
                }
            }

            if (addPhysics)
            {
                Rigidbody rb = go.AddComponent<Rigidbody>();
                rb.mass = Mathf.Max(0.25f, scale);
                rb.velocity = initialVelocity;
            }

            SpawnedObjects.Add(go);
            return go;
        }

        public static void ClearSpawnedObjects()
        {
            for (int i = SpawnedObjects.Count - 1; i >= 0; i--)
            {
                if (SpawnedObjects[i] != null)
                {
                    UnityEngine.Object.Destroy(SpawnedObjects[i]);
                }
            }
            SpawnedObjects.Clear();
        }

        public static bool TeleportToCrosshair()
        {
            if (GameRefs.PlayerTransform == null || GameRefs.MainCamera == null)
            {
                return false;
            }

            Transform cam = GameRefs.MainCamera.transform;
            RaycastHit hit;
            if (Physics.Raycast(cam.position, cam.forward, out hit, 250f))
            {
                GameRefs.PlayerTransform.position = hit.point + Vector3.up * 1.2f;
                Physics.SyncTransforms();
                if (GameRefs.PlayerRigidbody != null)
                {
                    GameRefs.PlayerRigidbody.velocity = Vector3.zero;
                }
                return true;
            }
            return false;
        }

        private static void ApplyBigHead(ModState state)
        {
            if (GameRefs.PlayerTransform == null)
            {
                return;
            }

            if (state.BigHeadEnabled)
            {
                if (SavedHeadScales.Count == 0)
                {
                    Transform[] all = GameRefs.PlayerTransform.GetComponentsInChildren<Transform>();
                    for (int i = 0; i < all.Length; i++)
                    {
                        Transform t = all[i];
                        if (t != null && t.name.IndexOf("head", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            SavedHeadScales[t] = t.localScale;
                        }
                    }
                }

                float s = Mathf.Clamp(state.HeadScale, 0.5f, 4.0f);
                foreach (KeyValuePair<Transform, Vector3> kv in SavedHeadScales)
                {
                    if (kv.Key != null)
                    {
                        kv.Key.localScale = kv.Value * s;
                    }
                }
            }
            else if (SavedHeadScales.Count > 0)
            {
                foreach (KeyValuePair<Transform, Vector3> kv in SavedHeadScales)
                {
                    if (kv.Key != null)
                    {
                        kv.Key.localScale = kv.Value;
                    }
                }
                SavedHeadScales.Clear();
            }
        }

        public static void ResetAll()
        {
            if (_hasVanillaAmbient)
            {
                RenderSettings.ambientLight = _vanillaAmbient;
            }
            ApplyBouncyWorld(false);
            SetNearbyPhysicsFrozen(false, 0f);
            RestoreScatteredScales();
            ClearSpawnedObjects();

            foreach (KeyValuePair<Transform, Vector3> kv in SavedHeadScales)
            {
                if (kv.Key != null)
                {
                    kv.Key.localScale = kv.Value;
                }
            }
            SavedHeadScales.Clear();

            if (_lastShakeCamera != null && _shakeTimer > 0f)
            {
                _lastShakeCamera.localPosition = _shakeOriginalOffset;
                _shakeTimer = 0f;
            }
        }
    }
}
