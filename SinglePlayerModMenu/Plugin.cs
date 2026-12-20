using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using SinglePlayerModMenu.Core;
using SinglePlayerModMenu.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SinglePlayerModMenu
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "local.sandbox.singleplayermodmenu";
        public const string PluginName = "Single-Player Sandbox Menu";
        public const string PluginVersion = "1.0.0";

        internal static ConfigEntry<KeyCode> ToggleKey;
        internal static ConfigEntry<string> SavedFoldersConfig;
        internal static ModState State { get; private set; }

        private Harmony _harmony;
        private MenuRenderer _menuRenderer;
        private bool _jumpQueued;

        private void Awake()
        {
            ToggleKey = Config.Bind(
                "General",
                "ToggleMenuKey",
                KeyCode.F1,
                "Key used to show or hide the single-player sandbox menu."
            );
            SavedFoldersConfig = Config.Bind(
                "Environment",
                "SavedGameFolders",
                string.Empty,
                "Semicolon-separated list of local single-player game folders to inspect."
            );

            State = new ModState();
            LoadGameFolders();
            _menuRenderer = new MenuRenderer(State);

            SceneManager.sceneLoaded += OnSceneLoaded;
            GameRefs.Refresh();

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll();

            Logger.LogInfo(string.Format("{0} v{1} loaded. Press {2} to toggle.", PluginName, PluginVersion, ToggleKey.Value));
        }

        private static void LoadGameFolders()
        {
            State.SavedGameFolders.Clear();
            string raw = SavedFoldersConfig != null ? SavedFoldersConfig.Value : string.Empty;
            if (string.IsNullOrEmpty(raw)) return;
            string[] parts = raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    State.SavedGameFolders.Add(trimmed);
                }
            }
        }

        public static void SaveGameFolders()
        {
            if (SavedFoldersConfig == null) return;
            SavedFoldersConfig.Value = string.Join(";", State.SavedGameFolders.ToArray());
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ChaosController.ResetAll();
            State.HasCapturedPlayerScale = false;
            State.HasSavedUseGravity = false;
            State.SuperJumpVelY = 0f;
            State.FlyWasActive = false;
            _jumpQueued = false;
            GameRefs.Clear();
            GameRefs.Refresh();
            State.CaptureVanillaSnapshotIfNeeded();
        }

        private void Update()
        {
            if (ToggleKey != null && Input.GetKeyDown(ToggleKey.Value))
            {
                SetMenuOpen(!State.MenuOpen);
            }

            if (State.RefreshTimer <= 0f)
            {
                GameRefs.Refresh();
                State.RefreshTimer = 1.0f;
            }
            else
            {
                State.RefreshTimer -= Time.unscaledDeltaTime;
            }

            if (State.SuperJumpEnabled && !State.MenuOpen && Input.GetKeyDown(KeyCode.Space))
            {
                _jumpQueued = true;
            }

            ApplyWorldModifiers();
            ApplyPlayerVisualScale();
            ChaosController.UpdatePerFrame(State);
        }

        private void LateUpdate()
        {
            ApplyPlayerMovementSandbox();
        }

        private static void MovePlayerDelta(Vector3 delta)
        {
            if (delta.sqrMagnitude < 0.0000001f)
            {
                return;
            }

            CharacterController cc = GameRefs.PlayerCharacterController;
            if (cc != null && cc.enabled)
            {
                cc.Move(delta);
            }
            else
            {
                GameRefs.PlayerTransform.position += delta;
                Physics.SyncTransforms();
            }
        }

        private void ApplyPlayerMovementSandbox()
        {
            if (GameRefs.PlayerTransform == null || State.MenuOpen)
            {
                _jumpQueued = false;
                State.FlyWasActive = false;
                return;
            }

            Transform camTransform = GameRefs.MainCamera != null ? GameRefs.MainCamera.transform : GameRefs.PlayerTransform;
            float dt = Time.unscaledDeltaTime;

            if (State.FlyEnabled)
            {
                if (!State.FlyWasActive)
                {
                    State.FlyHoldY = GameRefs.PlayerTransform.position.y;
                    State.FlyWasActive = true;
                }

                if (GameRefs.PlayerRigidbody != null)
                {
                    if (!State.HasSavedUseGravity)
                    {
                        State.SavedUseGravity = GameRefs.PlayerRigidbody.useGravity;
                        State.HasSavedUseGravity = true;
                    }
                    GameRefs.PlayerRigidbody.useGravity = false;
                    GameRefs.PlayerRigidbody.velocity = Vector3.zero;
                }

                Vector3 move = Vector3.zero;
                if (Input.GetKey(KeyCode.W)) move += camTransform.forward;
                if (Input.GetKey(KeyCode.S)) move -= camTransform.forward;
                if (Input.GetKey(KeyCode.D)) move += camTransform.right;
                if (Input.GetKey(KeyCode.A)) move -= camTransform.right;
                if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.E)) move += Vector3.up;
                if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.Q)) move += Vector3.down;

                if (move.sqrMagnitude > 0.001f)
                {
                    float boost = Input.GetKey(KeyCode.LeftShift) ? 2.5f : 1f;
                    Vector3 delta = move.normalized * (State.FlySpeed * boost * dt);
                    MovePlayerDelta(delta);
                    if (Mathf.Abs(delta.y) > 0.0001f)
                    {
                        State.FlyHoldY = GameRefs.PlayerTransform.position.y;
                    }
                }

                // Counteract controller gravity pulling the player back down when hovering
                float curY = GameRefs.PlayerTransform.position.y;
                if (Mathf.Abs(State.FlyHoldY - curY) > 0.001f)
                {
                    MovePlayerDelta(Vector3.up * (State.FlyHoldY - curY));
                }
                State.SuperJumpVelY = 0f;
                _jumpQueued = false;
                return;
            }

            State.FlyWasActive = false;

            if (GameRefs.PlayerRigidbody != null && State.HasSavedUseGravity)
            {
                GameRefs.PlayerRigidbody.useGravity = State.SavedUseGravity;
                State.HasSavedUseGravity = false;
            }

            Vector3 extraDelta = Vector3.zero;

            if (State.SpeedBoostEnabled)
            {
                Vector3 fwd = Vector3.ProjectOnPlane(camTransform.forward, Vector3.up).normalized;
                Vector3 right = Vector3.ProjectOnPlane(camTransform.right, Vector3.up).normalized;
                Vector3 planar = Vector3.zero;
                if (Input.GetKey(KeyCode.W)) planar += fwd;
                if (Input.GetKey(KeyCode.S)) planar -= fwd;
                if (Input.GetKey(KeyCode.D)) planar += right;
                if (Input.GetKey(KeyCode.A)) planar -= right;

                if (planar.sqrMagnitude > 0.001f)
                {
                    float extraSpeed = Mathf.Max(0f, (State.SpeedMultiplier - 1f) * 5.0f);
                    extraDelta += planar.normalized * (extraSpeed * dt);
                }
            }

            if (State.SuperJumpEnabled && _jumpQueued)
            {
                _jumpQueued = false;
                if (GameRefs.PlayerRigidbody != null)
                {
                    GameRefs.PlayerRigidbody.AddForce(Vector3.up * State.JumpImpulse, ForceMode.VelocityChange);
                }
                else
                {
                    State.SuperJumpVelY = State.JumpImpulse;
                }
            }
            else
            {
                _jumpQueued = false;
            }

            if (State.SuperJumpVelY > 0.01f)
            {
                extraDelta += Vector3.up * (State.SuperJumpVelY * dt);
                float grav = Mathf.Max(9.81f, Mathf.Abs(Physics.gravity.y));
                State.SuperJumpVelY = Mathf.Max(0f, State.SuperJumpVelY - grav * dt);
            }

            if (extraDelta.sqrMagnitude > 0.0000001f)
            {
                MovePlayerDelta(extraDelta);
            }
        }

        private void OnGUI()
        {
            if (!State.MenuOpen)
            {
                return;
            }

            _menuRenderer.Draw();
        }

        public static void SetMenuOpen(bool open)
        {
            if (State.MenuOpen == open)
            {
                return;
            }

            State.MenuOpen = open;

            if (open)
            {
                State.PreviousCursorVisible = Cursor.visible;
                State.PreviousCursorLock = Cursor.lockState;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = State.PreviousCursorVisible;
                Cursor.lockState = State.PreviousCursorLock;
            }
        }

        private void ApplyWorldModifiers()
        {
            State.CaptureVanillaSnapshotIfNeeded();

            if (State.FreezeTime)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = Mathf.Clamp(State.TimeScale, 0.05f, 4.0f);
            }

            Physics.gravity = new Vector3(
                State.VanillaGravity.x,
                State.GravityY,
                State.VanillaGravity.z
            );

            if (GameRefs.MainCamera != null)
            {
                if (State.OverrideFov)
                {
                    GameRefs.MainCamera.fieldOfView = Mathf.Clamp(State.CameraFov, 25f, 130f);
                }
            }
        }

        private void ApplyPlayerVisualScale()
        {
            if (GameRefs.PlayerTransform == null)
            {
                return;
            }

            if (!State.HasCapturedPlayerScale)
            {
                State.VanillaPlayerScale = GameRefs.PlayerTransform.localScale;
                State.HasCapturedPlayerScale = true;
            }

            if (State.ScaleEnabled)
            {
                GameRefs.PlayerTransform.localScale = State.VanillaPlayerScale * Mathf.Clamp(State.PlayerScale, 0.2f, 4.0f);
            }
            else if (GameRefs.PlayerTransform.localScale != State.VanillaPlayerScale)
            {
                GameRefs.PlayerTransform.localScale = State.VanillaPlayerScale;
            }
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            try
            {
                State.ResetAllToVanilla();
                if (State.MenuOpen)
                {
                    Cursor.visible = State.PreviousCursorVisible;
                    Cursor.lockState = State.PreviousCursorLock;
                    State.MenuOpen = false;
                }
            }
            catch (Exception ex)
            {
                Logger.LogWarning("Cleanup warning: " + ex.Message);
            }

            if (_harmony != null)
            {
                _harmony.UnpatchSelf();
            }
        }
    }
}
