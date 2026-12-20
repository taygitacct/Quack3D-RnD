using System.Collections.Generic;
using UnityEngine;

namespace SinglePlayerModMenu.Core
{
    public class ModState
    {
        // UI & Menu state
        public bool MenuOpen;
        public int ActiveTab;
        public Rect WindowRect = new Rect(32f, 32f, 430f, 520f);
        public float RefreshTimer;
        public List<string> SavedGameFolders = new List<string>();

        // Cursor restore state
        public bool PreviousCursorVisible = true;
        public CursorLockMode PreviousCursorLock = CursorLockMode.None;

        // Vanilla snapshots
        public bool HasCapturedWorldSnapshot;
        public float VanillaTimeScale = 1f;
        public Vector3 VanillaGravity = new Vector3(0f, -9.81f, 0f);
        public float VanillaFov = 60f;
        public bool HasCapturedPlayerScale;
        public Vector3 VanillaPlayerScale = Vector3.one;

        // Player Sandbox toggles
        public bool ScaleEnabled;
        public float PlayerScale = 1.0f;
        public bool SpeedBoostEnabled;
        public float SpeedMultiplier = 2.0f;
        public bool SuperJumpEnabled;
        public float JumpImpulse = 8.0f;
        public bool FlyEnabled;
        public float FlySpeed = 12.0f;
        public bool SavedUseGravity = true;
        public bool HasSavedUseGravity;
        public float SuperJumpVelY;
        public float FlyHoldY;
        public bool FlyWasActive;
        public Vector3 SavedWaypoint;
        public bool HasSavedWaypoint;
        public Vector3[] WaypointSlots = new Vector3[3];
        public bool[] WaypointSlotSet = new bool[3];

        // Chaos & Fun state
        public bool BouncyWorld;
        public bool FreezeNearbyPhysics;
        public float ShockwaveForce = 35f;
        public float ShockwaveRadius = 18f;
        public bool BigHeadEnabled;
        public float HeadScale = 2.0f;
        public bool DiscoLighting;
        public bool WasDiscoActive;
        public float DiscoSpeed = 0.45f;

        // Toybox Spawner state
        public int SpawnShapeIndex;
        public float SpawnScale = 1.0f;
        public float SpawnLaunchSpeed = 0f;
        public bool SpawnWithPhysics = true;
        public bool SpawnBouncy = true;
        public bool SpawnRandomColor = true;

        // World & Physics toggles
        public bool FreezeTime;
        public float TimeScale = 1.0f;
        public float GravityY = -9.81f;
        public bool OverrideFov;
        public float CameraFov = 60f;

        public void CaptureVanillaSnapshotIfNeeded()
        {
            if (HasCapturedWorldSnapshot)
            {
                return;
            }

            VanillaTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            VanillaGravity = Physics.gravity;
            GravityY = VanillaGravity.y;

            if (GameRefs.MainCamera != null)
            {
                VanillaFov = GameRefs.MainCamera.fieldOfView;
                CameraFov = VanillaFov;
            }

            HasCapturedWorldSnapshot = true;
        }

        public void ResetAllToVanilla()
        {
            FreezeTime = false;
            TimeScale = VanillaTimeScale;
            Time.timeScale = VanillaTimeScale;

            GravityY = VanillaGravity.y;
            Physics.gravity = VanillaGravity;

            OverrideFov = false;
            CameraFov = VanillaFov;
            if (GameRefs.MainCamera != null)
            {
                GameRefs.MainCamera.fieldOfView = VanillaFov;
            }

            SpeedBoostEnabled = false;
            SpeedMultiplier = 2.0f;
            SuperJumpEnabled = false;
            JumpImpulse = 8.0f;
            FlyEnabled = false;
            FlySpeed = 12.0f;
            SuperJumpVelY = 0f;
            FlyWasActive = false;

            BouncyWorld = false;
            FreezeNearbyPhysics = false;
            BigHeadEnabled = false;
            HeadScale = 2.0f;
            DiscoLighting = false;
            ChaosController.ResetAll();

            if (GameRefs.PlayerRigidbody != null && HasSavedUseGravity)
            {
                GameRefs.PlayerRigidbody.useGravity = SavedUseGravity;
                HasSavedUseGravity = false;
            }

            ScaleEnabled = false;
            PlayerScale = 1.0f;
            if (GameRefs.PlayerTransform != null && HasCapturedPlayerScale)
            {
                GameRefs.PlayerTransform.localScale = VanillaPlayerScale;
            }
        }
    }
}
