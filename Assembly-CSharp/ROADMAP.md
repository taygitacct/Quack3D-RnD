# ROADMAP.md — Quack3D-RnD (`Assembly-CSharp`) Architecture & Mod Development Guide

> **Companion document to `AGENTS.md`.** Every class name, field, method signature, line number, and dependency below is verified directly against the decompiled `Assembly-CSharp` dump in this repository. Keep this file updated as new targets are inspected and mod modules are built.

---

## 1. Runtime, Build & Decompilation Profile

| Property | Verified Value | Source |
| :--- | :--- | :--- |
| **Target Game** | AdventureQuest 3D (`AQ3D`) | `Assembly-CSharp.csproj` hint paths (`D:\SteamLibrary\steamapps\common\AdventureQuest3D\aq3d\AQ3D_Data\Managed\`) |
| **Scripting Backend** | **Mono** (managed DLLs directly — *not* IL2CPP) | `Assembly-CSharp.csproj` references `AQ3D_Data\Managed\*.dll` |
| **Target Framework** | `.NET Framework v4.0` (`Library`) | `Assembly-CSharp.csproj` line 11 |
| **Root Namespace** | `Assembly-CSharp` (most game classes sit in the global namespace) | `Assembly-CSharp.csproj` line 9 |
| **Assembly Version** | `0.0.0.0` | `Properties/AssemblyInfo.cs` |
| **Obfuscation Status** | **Unobfuscated** (0 `GClass*` / `GStruct*` / `Method_*` symbols; clean ILSpy/dnSpy output with `// Token: 0x...` comments) | Automated filename scan |
| **UI Frameworks** | **NGUI** (primary HUD/windows: `UIRoot`, `UIWidget`, `UISprite`, `UICamera`), **UnityEngine.UI** (UGUI), **TextMeshPro**, **IMGUI** (`UnityEngine.IMGUIModule`) | `Assembly-CSharp.csproj` + `UICamera.cs`, `UIGame.cs`, `ArtixNGUI.cs` |
| **Input System** | **Legacy Input** (`UnityEngine.Input` via `UnityEngine.InputLegacyModule`) + `XInputDotNetPure` | `InputManager.cs`, `FlyCam.cs`, `Assembly-CSharp.csproj` |
| **Networking Stack** | `AEC` singleton + `colyseus.nativewebsocket.dll` + HTTP `WebAPI` / `WebApiRequest*` | `AEC.cs`, `Assets/Scripts/Game/WebAPI.cs`, `Assembly-CSharp.csproj` |
| **Recommended Mod Loader** | **BepInEx 5 (Mono)** + **HarmonyX** (`0Harmony.dll`) | Matches `.NET v4.0` Mono backend and `AGENTS.md` §3–§5 |

### Scope Guardrail (from `AGENTS.md` §1.4)
AQ3D is a **server-authoritative online game**. Per `AGENTS.md`, all development documented and built from this roadmap is strictly limited to:
- Read-only inspection, live telemetry, and registry browsing
- Local camera tools (including AQ3D's built-in `FlyCam` and spectate helpers)
- Local visual, scale, lighting/fog, UI, and offline/local-sandbox experimentation
- **Out of scope (do not implement):** modifying or spoofing outgoing `AEC`/`Request*`/`WebApiRequest*` packets, server-side combat/currency/inventory manipulation, anti-cheat or auth bypasses, or any multiplayer exploit.

---

## 2. Repository Layout & File Breakdown

Note the **double-nested `Assembly-CSharp` folder** in the repository structure:

```text
Quack3D-RnD/
├── README.md
└── Assembly-CSharp/
    ├── AGENTS.md                        # Modding directives, protocols, and guardrails
    ├── ROADMAP.md                       # This architecture map & development guide
    ├── Assembly-CSharp.sln              # VS 2010 solution pointing to inner .csproj
    └── Assembly-CSharp/                 # 2,268 .cs files + Assembly-CSharp.csproj
        ├── *.cs                         # 1,949 root-level game, NGUI & utility scripts
        ├── Assembly-CSharp.csproj       # Full compile manifest & Managed DLL references
        ├── AQ3D/DialogueSystem/         #    31 files — Dialogue frames, camera shots, lighting, outlines
        ├── AQ3DServer/GameServer/       #     4 files — Shared comm classes (ComAura, ComDash, claim requests)
        ├── AnimationOrTween/            #     4 files — NGUI animation/tween enums
        ├── AssetBundles/                #     1 file  — Bundle path/platform utilities
        ├── Assets/Scripts/              #    91 files — Organized newer game modules:
        │   ├── Game/                    #            CursorManager, AssetLoader, WebAPI, Spell*/Effect*, StatMod
        │   ├── Housing/                 #            HouseAssetController, HouseData, HouseRole*, HouseVisibility
        │   ├── IAPStore/                #            IAPDataSync
        │   ├── NetworkClient/CommClasses/#           Request*/Response* DTOs (guild, housing, mail, aura, tasks)
        │   └── UI/                      #            ActionBar, ActionSlot, PtrWatermark, UIClassGloryItem
        ├── CinemaDirector/              #   144 files — Cutscene timeline, tracks, TimeScale/Gravity events
        ├── CinemaProCams/               #     2 files — Post-FX (CSDOFScatter, CSPostEffectsBase)
        ├── CinemaSuite/                 #     2 files — ReflectionHelper, Files utility
        ├── Facebook/Unity/              #    14 files — Facebook SDK glue
        ├── FlyingWormConsole3/          #     1 file  — Third-party debug console wrapper
        ├── JabberwockyStudio/           #     2 files — Third-party studio helpers
        ├── Microsoft/CodeAnalysis/      #     1 file  — Compiler-generated attribute
        ├── PigeonCoopToolkit/           #    13 files — Effects/trail toolkit
        ├── Properties/                  #     1 file  — AssemblyInfo.cs
        ├── StatCurves/LiveEvents/       #     2 files — Live-event stat curves
        ├── System/Runtime/              #     2 files — Compiler-generated attributes
        └── UnityEngine/SignInWithApple/ #     5 files — Apple Sign-In wrapper
```

### Root-Level Naming Conventions
- `UI*.cs` — NGUI windows, panels, bars, tooltips, settings screens (`UIGame`, `UICamera`, `UIWindow`, `UISettings`, `UIScoreboard`, etc.)
- `CTA*.cs` — Client Trigger Actions (`CTACameraShake`, `CTACinematic`, `CTASetFogProperties`, `CTASetLightProperties`, `CTATransferMap`, etc.)
- `Com*.cs` — Network DTOs (`ComEntity`, `ComEntityUpdate`, `ComAreaData`, `ComLoot`, `ComSpawnMeta`, etc.)
- `Request*.cs` / `Response*.cs` — Game-server message payloads sent/received via `AEC`
- `WebApiRequest*.cs` / `WebApiResponse*.cs` — HTTP auth/account/server-list payloads
- `AE*.cs` — Artix custom wrappers (`AEC`, `AECollider`, `AEVector3`, `AEQuaternion`, `AE_SpellFXData`, etc.)
- `Entity*.cs`, `NPC*.cs`, `Player*.cs` — Character runtime models, controllers, animations, and asset loaders
- `Camera*.cs`, `FlyCam.cs` — Camera rig, mount, effects, water raycast, and free-fly camera
- `Dialogue*.cs` / `Apop*.cs` — Dialogue overlay and interactive NPC popup systems

### Key Managed References (`Assembly-CSharp.csproj`)
Core references needed for mod compilation and interop:
- `Assembly-CSharp.dll` (target game assembly)
- `Assembly-CSharp-firstpass.dll`
- `UnityEngine.CoreModule.dll`, `UnityEngine.IMGUIModule.dll`, `UnityEngine.InputLegacyModule.dll`, `UnityEngine.PhysicsModule.dll`, `UnityEngine.AnimationModule.dll`, `UnityEngine.AssetBundleModule.dll`, `UnityEngine.AudioModule.dll`, `UnityEngine.UI.dll`, `UnityEngine.TextRenderingModule.dll`, `UnityEngine.TerrainModule.dll`, `UnityEngine.ParticleSystemModule.dll`, `UnityEngine.ScreenCaptureModule.dll`
- `Unity.TextMeshPro.dll`, `Unity.Mathematics.dll`, `Unity.Burst.dll`
- `Newtonsoft.Json.dll`, `Stat Curves.dll`, `colyseus.nativewebsocket.dll`, `XInputDotNetPure.dll`

---

## 3. Phase 1: Structured Symbol & System Map

### A. Game Loop, State & Settings Managers
| Class | Base / Kind | Key Verified Members | Notes |
| :--- | :--- | :--- | :--- |
| `State` | `abstract MonoBehaviour` | `Awake()`, `Init()`, `Close()` | Base class for top-level game states (`Game` inherits from it) |
| `Game` | `State` (`Game.cs`, ~7,800 lines) | `public static Game Instance`<br>`public static int CurrentAreaID`<br>`public static int CurrentCellID`<br>`public static string CurrentAreaName`<br>`public static float Max_Click_Distance`<br>`public static bool IngoreResponses` *(sic)*<br>`enableMainCamera()`, `disableMainCamera()`<br>`Notify(string message, GameNotificationType type)`<br>`OnPress(GameObject go, bool isPressed, IInteractable)`<br>`SetObjectParentToBaseTF(GameObject GO)`<br>`this.camController` (assigned via `GetComponentInParent<CameraController>()` at line 223) | Central scene/area/interaction coordinator; registers `UICamera.onClick` and `UICamera.onDoubleClick` |
| `Session` | `public static class` | `IsGuest`, `IsReconnectable`, `Account`, `MyPlayerData`, `HousingManager`, `SummonWord`, `pendingGoto`, `pendingServer`, `AutoConnectServer`, `LoginStopwatch`, `EditorShowMapMachineShapes`, `Get/Set/Has/Clear(string key)`, `OnSessionDataUpdated` | Persistent cross-scene client session state |
| `GameTime` | `public class` | `realtimeSinceServerStartup` | Used by `ClientMovementController` and `EntityController` timestamps |
| `SettingsManager` | `public static class` | `CameraSpeed`, `IsFullScreen`, `Keybinds`, `KeyMappingUpdated` | Line 1044 sets `Cursor.lockState` based on `IsFullScreen` |

### B. Entity Registry, Player & NPC Hierarchy
```text
Entity (abstract base — Entity.cs)
├── Player : Entity          (Player.cs)
└── NPC : Entity, ITrackable (NPC.cs)

MovementController (abstract MonoBehaviour — MovementController.cs)
├── ClientMovementController (abstract — ClientMovementController.cs)
│   ├── KeyboardMovementController  (KeyboardMovementController.cs)
│   ├── OmniMovementController      (OmniMovementController.cs)
│   └── TouchMovementController     (TouchMovementController.cs)
├── NPCMovementController           (NPCMovementController.cs)
└── RemoteMovementController        (RemoteMovementController.cs)

AssetController (abstract MonoBehaviour — AssetController.cs)
├── PlayerAssetController           (PlayerAssetController.cs)
└── NPCAssetController              (NPCAssetController.cs)
```

| Class | Key Verified Members |
| :--- | :--- |
| `Entities` (`Entities.cs`) | `public static Entities Instance`<br>`public Player me { get; private set; }`<br>`public List<NPC> NpcList`<br>`public List<Player> PlayerList`<br>`public IEnumerable<Entity> AllEntities`<br>Events: `EntityListUpdated`, `MeInitialized`<br>Lookups: `GetNpcById(int)`, `GetNpcBySpawnId(int)`, `GetNpcByName(string)`, `GetActiveNPCs()`, `GetPlayerById(int)`, `GetPlayerByName(string)`, `GetEntityByID(int)`, `GetEntity(Entity.Type, int)`, `GetPlayerCountByCellId(int)` |
| `Entity` (`Entity.cs`) | `public bool isMe`<br>`public int ID`, `public Entity.Type type`, `public string name`, `public int AccessLevel { get; set; }`<br>`public int areaID`, `public int cellID`<br>`public GameObject wrapper`, `public Transform wrapperTransform`, `public GameObject _wrapper`<br>`public EntityController entitycontroller`<br>`public MovementController moveController`<br>`public AssetController assetController { get; set; }`<br>`public EntityStats statsBaseline`, `public EntityStats statsCurrent`<br>`public Entity Target`, `public ResourceNode TargetNode`, `public Transform TargetTransform`<br>`public float WalkSpeed`, `BackpedalSpeed`, `SideSpeed`, `RunSpeed` (`Run_Speed = 6.5f`, `Walk_Speed_Percent = 0.25f`, `Side_Speed_Percent = 0.9f`, `Backpedal_Speed_Percent = 0.6f`)<br>`public float HealthPercent`, `Damage`, `CastSpeed`, `SkillSpeed`, `AASpeed`<br>`public void Teleport(float x, float y, float z, float rotY)`<br>`public bool PlayAnimation(EntityAnimation, float, bool, float, float)`<br>Enums: `Type`, `StatusType : long`, `State`, `Reaction`, `Resource`, `ImpactSource`, `EffectsToApply`, `PhaseState` |
| `Player` (`Player.cs`) | `EnableControl()`, `DisableControl()`, `TryMove()`, `Respawn(ComEntity)`, `CanAttack(Entity)`, `IsInPvp`, `EndNPCInteraction()`, `SpawnBobber()`, `DespawnBobber(bool)`, `InteractingNPC`, `guildID/guildTag/guildName`, `DuelOpponentID`, `spectateLocked` |
| `EntityStats` (`EntityStats.cs`) | Indexers `this[int i]`, `this[Stat s]`; `GetValues()`, `SetValues(float[])`, `DoesCreatePopup(Stat)` |
| `EntityController` (`EntityController.cs`) | `public Entity Entity`<br>`public Animator AssetAnimator`<br>`public CharacterController CharacterController { get; private set; }`<br>`private const float Gravity = 20f;` (line 1680)<br>`private float verticalSpeed;` (line 1743)<br>`private float CalculateJumpVerticalSpeed(float targetJumpHeight)` (line 897; called with `1.5f` at line 949)<br>`private float GetMovementSpeed()` (line 1041)<br>`private Vector3 GetMovement()` / `GetPlayerMovement()` / `GetNpcMovement()` / `GetDashMovement()`<br>`public bool IsJumping()`, `public bool IsDead()`, `public bool IsBlockingMovement`<br>`public bool IsMoveWithinBounds(Vector3 movement)`<br>`public Vector3 GetDynamicCameraPosition()` / `GetDynamicCameraRotation()` |
| `ClientMovementController` (`ClientMovementController.cs`) | `public bool isAutoRunEnabled` / `IsAutoRunEnabled`<br>`public void BroadcastMovement(bool forcesync, bool jump, bool forceFullPacket)` *(sends `RequestMovement` via `AEC`)*<br>`public void SendCollisionSync()` *(sends `cmd = 3` via `AEC`)*<br>`public void TargetAutoRun(Transform target, float range, AutoRun)`<br>`public void SetCamController(CameraController)`<br>`protected bool ShouldTurnWithCamera` |

### C. Camera, Built-In FreeCam & Input/Cursor Stack
| Class | Key Verified Members | Behavior / Integration Notes |
| :--- | :--- | :--- |
| `CameraController` (`CameraController.cs`) | `public bool lockedOnTarget { get; private set; }`<br>`public bool IsSpectating`<br>`public void Init(Transform target)`<br>`public void BeginSpectate()` / `SetSpectateTarget(Transform)` / `EndSpectate()`<br>`public void OnPress(bool isPressed)` / `OnDrag(Vector2 delta)`<br>`public void RotateHorizontal(float deg)` / `RotateVertical(float degrees)`<br>`public void ZoomInStep()` / `ZoomOutStep()`<br>`public void SetDepthOfField(bool)` / `SetBloom(bool)`<br>`public void PlayCameraShake(...)`<br>`public void DisableCamera()` / `EnableCamera()`<br>`public void SetupCellCamera(...)` | Lines 512/517 update `Cursor.lockState` during mouse drag (`Confined` vs `None`); line 68 resets to `None` on `OnDisable` |
| `FlyCam` (`FlyCam.cs`) | `mainSpeed = 1f`, `shiftAdd = 20f`, `maxShift = 20f`, `mouseSensitivity = 5f`, `camSens = 0.2f`, `amIRotating()`<br>`OnEnable()`/`OnDisable()` toggle `Layers.CLICKIES` bit on camera culling mask | **Already built into AQ3D.** Uses RMB to look, `WASD` + `Q`/`X` (down) + `E`/`Space` (up) + `LeftShift` boost. Exits early when `UICamera.inputHasFocus == true`! |
| `InputManager` (`InputManager.cs`) | `public static bool InputEnabled { get; }` (`!UICamera.inputHasFocus && allowInput`)<br>`EnableInput()`, `DisableInput()`, `Update()`<br>`GetActionKey(InputAction)`, `GetActionKeyDown(...)`, `GetActionKeyUp(...)`<br>`IsMouseInWindow()`, `ActionEvent` | Static class backed by `UnityEngine.Input` and `SettingsManager.Keybinds`. Automatically suppressed when `UICamera.inputHasFocus` is `true` |
| `UICamera` (`UICamera.cs`) | `public static bool inputHasFocus`<br>`public static bool isOverUI`<br>`public static GameObject hoveredObject`, `selectedObject`<br>`public static Camera mainCamera`, `currentCamera`<br>`onClick`, `onDoubleClick`, `onHover`, `onPress`, `onSelect`, `onScroll` | NGUI's global input router. Both `InputManager` and `FlyCam` honor `UICamera.inputHasFocus` |
| `UIGame` (`UIGame.cs`) | `public static UIGame Instance`<br>`public static ControlScheme ControlScheme`<br>`public Chat Chat` | Primary gameplay UI root; `CursorManager` checks `UIGame.ControlScheme == ControlScheme.PC` |
| `Assets.Scripts.Game.CursorManager` (`CursorManager.cs`) | `public static CursorManager Instance`<br>`public void SetCursor(CursorManager.Icon icon)` (`Default`, `Combat`, `Talk`, `Interact`) | Desktop + PC scheme only; wraps `Cursor.SetCursor` |

### D. Content, Asset & Spawn Registries (Read-Only Inspection Targets)
| Class | Key Verified Members |
| :--- | :--- |
| `AssetBundleManager` | `GetBundle(string url)`, `IsLoaded(BundleInfo)`, `LoadAssetBundle(BundleInfo, Action<AssetBundle>)`, `Remove(AssetBundleLoader)`, `UnloadAll()`, `GetProgress(AssetBundleLoader)` |
| `NPCAssetPreloader` | `public static AssetController GetPrototype(EntityAsset spawnAsset)` |
| `NPCSpawn` | Inherits `NPCPathNode`, implements `IClickable`, `IInteractable`; holds `AnimationOverride` struct |
| `Items` | `public static class` — `Get(int ID)`, `Add(Item)`, `Add(List<Item>)`, `Clear()`, `OnItemAddedToMap` |
| `Emotes` | `GetAll()`, `GetUnlockedEmotes()`, `GetByState(int)`, `GetByCommand(string)`, `IsEmoteUnlocked(Emote)`, `PrintEmoteList()` |
| `Quests` | `Get(int ID)`, `HasKey(int ID)`, `GetObjective(int qoid)`, `GetSagaQuests(int sagaID)` |
| `Shops` | `Get(int ID, ShopType)`, `Add(Shop)`, `Clear()` |
| `SpellTemplates` | `GetAllBaseSpells()`, `GetUpgradeNames(int spellId)`, `SpellsLoaded` |

### E. Networking Layer (Reference Only — Do Not Tamper)
| Class | Key Verified Members |
| :--- | :--- |
| `AEC` (`AEC.cs`) | `public static AEC getInstance()`, `public void sendRequest(Request r)`, `public void Disconnect()` |
| `WebAPI` (`Assets/Scripts/Game/WebAPI.cs`) | HTTP API helper for login/account/server list requests |

---

## 4. Hook & Patch Target Table

All entries below follow the offline/local-play, camera, UI, and inspection scope defined in `AGENTS.md` §1.4.

| Feature | Target Class | Target Method / Field | Hook Type | Risk / Notes |
| :--- | :--- | :--- | :--- | :--- |
| **Input Isolation (block game hotkeys/attacks)** | `InputManager` | `InputEnabled` (getter) or `allowInput` | Harmony `Prefix`/`Postfix` (or call `DisableInput()`/`EnableInput()`) | Prefer `InputManager.DisableInput()` + `UICamera.inputHasFocus` toggle and restore prior state on close |
| **Camera Drag Isolation (menu open)** | `CameraController` | `OnDrag(Vector2 delta)`, `OnPress(bool isPressed)` | Harmony `Prefix` (return `false` if `ModState.MenuOpen`) | Prevents spinning camera while dragging IMGUI window/sliders |
| **Cursor Unlock / Restore** | `CameraController` / `SettingsManager` | `Cursor.lockState`, `Cursor.visible` (lines 512, 517, 1044) | Direct API + `Postfix` guard when menu open | Also check `HarpoonMachineController` (lines 74–101) & `UICamera` (lines 170–176) |
| **Free-Fly Camera / Photo Mode** | `FlyCam` | `mainSpeed`, `shiftAdd`, `maxShift`, `mouseSensitivity` + `enabled` | Direct Unity component toggle / add to `Game.Instance.cam` | Already in `Assembly-CSharp`! Disable `CameraController` cleanly while active and restore on exit |
| **Spectate Any Local Entity** | `CameraController` | `BeginSpectate()`, `SetSpectateTarget(Transform)`, `EndSpectate()` | Direct Singleton/Component Call | Verify `target != null` and not destroyed on area change |
| **Local Visual Camera FX (DoF/Bloom/Shake)** | `CameraController` | `SetDepthOfField(bool)`, `SetBloom(bool)`, `PlayCameraShake(...)` | Direct Method Call | Safe client-only visual controls |
| **Local Time Scale (offline/cinema testing)** | `UnityEngine.Time` | `Time.timeScale` | Direct Unity API | **Caution:** `CinemaDirector` (`SetTimeScaleEvent`, `TimeScaleCurveAction`) and `TakeScreenshot` overwrite `Time.timeScale`; avoid on live servers (may desync local anim/timers) |
| **Player Local Scale / Big-Head Visual** | `Entity` | `Entities.Instance.me.wrapperTransform.localScale` (or bone transforms via `AssetAnimator`) | Direct Transform / Cached `LateUpdate` | Purely visual client-side; save original scale for "Reset to Vanilla" |
| **Client-Side Movement Telemetry / Preview** | `EntityController` | `GetMovementSpeed()`, `verticalSpeed` (field), `IsJumping()`, `IsDead()` | Read-only cached `FieldRefAccess` / `Postfix` | Must check `if (!__instance.Entity.isMe) return;` — shared by all entities |
| **Local Emote / Animation Trigger Preview** | `Entity` / `Emotes` | `PlayAnimation(EntityAnimation, ...)` + `Emotes.GetAll()` | Direct Reflection / Singleton Call | Must run on Unity main thread; verify `entity != null && entity.isMe` |
| **Live Telemetry Inspector** | `Entities`, `Game`, `EntityController` | `Entities.Instance.me`, `Game.CurrentAreaName`, `Game.CurrentAreaID`, `Game.CurrentCellID`, `NpcList.Count`, `PlayerList.Count`, `wrapperTransform.position` | Read-only polling (throttled, not every frame allocation) | Guard against `Entities.Instance == null` or `me == null` on login/loading screens |
| **Read-Only Registry Browser** | `Items`, `Emotes`, `Quests`, `Shops`, `SpellTemplates` | `GetAll()`, `Get(int)`, `GetAllBaseSpells()` | Direct Static Call | Populate cached UI list only when tab opens or search changes |
| **Reset All to Vanilla (Panic Button)** | `ModState` + cached refs | Restore scale, `Time.timeScale = 1f`, `FlyCam` off, `CameraController` on, cursor state, input enabled | Direct Restore Handler | Also run on `OnDestroy` / scene unload |

---

## 5. Decompilation Red Flags & Gotchas

1. **Shared `Entity` & `EntityController` Base Classes (`AGENTS.md` §2.C)**
   - Both `Player` and `NPC` inherit from `Entity`, and all loaded characters (local player, remote players, NPCs) share `EntityController`.
   - **Rule:** Every patch on `Entity` or `EntityController` **must** guard with `if (__instance.Entity == null || !__instance.Entity.isMe) return true;` (or check `__instance.isMe` on `Entity`).
2. **Hardcoded Gravity (NOT `Physics.gravity`)**
   - `Physics.gravity` has **0 references** in `Assembly-CSharp`. Gravity is hardcoded as `private const float Gravity = 20f;` in `EntityController.cs:1680` and subtracted directly via `this.verticalSpeed -= 20f * Time.deltaTime;` at line 862. Jump height `1.5f` is passed to `CalculateJumpVerticalSpeed(1.5f)` at line 949.
3. **Self-Fall Safety Kill Trigger**
   - `EntityController.cs:868` triggers a fall-death check when `this.entity.isMe && this.verticalSpeed < -100f && this.entity.serverState != Entity.State.Dead` (guarded by `lastSelfKillTS`). Keep this in mind during any local physics/camera debugging.
4. **Server-Authoritative Movement & Actions**
   - `ClientMovementController.FixedUpdate()` calls `BroadcastMovement(false, false, false)` which sends `RequestMovement` packets via `AEC.getInstance().sendRequest(...)` every ~0.5s or on rotation/state changes (`cmd = 1, 2, 3, 4`).
   - Do **not** patch or spoof `BroadcastMovement`, `SendCollisionSync`, or `AEC.sendRequest`. Local visual/camera tweaks should detach the camera (`FlyCam` / spectate) rather than fighting server position corrections.
5. **Multiple Cursor & TimeScale Writers**
   - Cursor lock state is mutated in `CameraController.cs` (lines 68, 512, 517), `SettingsManager.cs` (line 1044), `HarpoonMachineController.cs` (lines 74–101), and `UICamera.cs` (lines 170–176).
   - `Time.timeScale` is mutated in `CinemaDirector/SetTimeScaleEvent.cs`, `CinemaDirector/TimeScaleCurveAction.cs`, `TakeScreenshot.cs` (lines 61, 135), and `FBWindowsInitManager.cs` (lines 36, 39).
6. **NGUI Focus Coupling**
   - `UICamera.inputHasFocus` gates both `InputManager.InputEnabled` and `FlyCam.Update()`. Store the previous value before forcing it when the IMGUI menu opens, and restore it cleanly on close so chat/UI text boxes never get stuck.
7. **Exact Decompiled Typo**
   - `Game.IngoreResponses` is spelled `Ingore` (not `Ignore`). Cite the exact identifier if referenced.
8. **Double-Nested Folder Path**
   - Source files live under `Quack3D-RnD/Assembly-CSharp/Assembly-CSharp/` — verify paths carefully when searching or referencing scripts.
9. **Unity Scene Transitions & Destroyed Objects**
   - `Game.Instance`, `Entities.Instance.me`, `camController`, and `wrapperTransform` can become `null` (Unity fake-null) between Login, CharSelect, and Map loads. Always guard with Unity's overloaded `== null` check.

---

## 6. Phase 2: Proposed Mod Menu Architecture

Following `AGENTS.md` §3, keep UI rendering completely decoupled from patching and game references:

```text
Quack3DModMenu/
├── Quack3DModMenu.csproj        # .NET Framework 4.0 class library referencing Managed/*.dll + BepInEx + 0Harmony
├── Plugin.cs                    # [BepInPlugin] entry point, Harmony.PatchAll(), ConfigEntry hotkey (default F1/Insert)
├── Core/
│   ├── GameRefs.cs              # Safe cached singletons (Game.Instance, Entities.Instance, CameraController) & AccessTools.FieldRefAccess delegates
│   └── ModState.cs              # Central toggles/sliders, prior cursor/input snapshot, ResetAllToVanilla()
├── Patches/
│   ├── InputPatches.cs          # Blocks CameraController.OnDrag/OnPress & protects cursor state while MenuOpen
│   └── EntityVisualPatches.cs   # Guarded (isMe) client-only visual/scale/telemetry hooks
└── UI/
    ├── MenuRenderer.cs          # OnGUI() window, clamped screen Rect, tab router, hotkey listener
    ├── MenuTheme.cs             # Cached GUIStyle / Texture2D initialized once in InitStyles()
    └── Tabs/
        ├── InspectorTab.cs      # Area, Cell, XYZ pos, rot, entity counts, velocity, Reset-All button
        ├── CameraTab.cs         # Built-in FlyCam toggle & speed sliders, Spectate picker, DoF/Bloom toggles
        ├── VisualsTab.cs        # Local player scale/big-head visual preview, emote animation preview
        └── RegistryTab.cs       # Read-only searchable browser for Items, Emotes, Quests, Shops, SpellTemplates
```

### Build Context Checklist (`AGENTS.md` §5.3)
When compiling `Quack3DModMenu`:
- Target Framework: `net40` / `.NET Framework 4.0`
- Required references: `BepInEx.dll`, `0Harmony.dll`, `UnityEngine.dll`, `UnityEngine.CoreModule.dll`, `UnityEngine.IMGUIModule.dll`, `UnityEngine.InputLegacyModule.dll`, `UnityEngine.PhysicsModule.dll`, `Assembly-CSharp.dll`
- Output: Drop compiled `Quack3DModMenu.dll` into `AQ3D/BepInEx/plugins/`

---

## 7. Development Roadmap & Milestones

- [x] **Step 1 — `Assembly-CSharp` Audit & Symbol Map** *(Completed)*
  - Verified Mono `.NET v4.0` runtime, unobfuscated decompilation, NGUI + Legacy Input stack, core singletons (`Game`, `Entities`, `Entity`, `Player`, `EntityController`, `CameraController`, `FlyCam`, `InputManager`, `UICamera`, `CursorManager`, `Session`, `SettingsManager`, `AEC`), hardcoded gravity constant, and offline-scope guardrails.
- [ ] **Step 2 — Core Mod Skeleton & Compilation Proof**
  - Create `Plugin.cs`, `Core/GameRefs.cs`, `Core/ModState.cs`, `Patches/InputPatches.cs`, `UI/MenuTheme.cs`, and minimal `UI/MenuRenderer.cs`.
  - Verify: hotkey toggle (`F1` / `Insert`), cursor unlock & restore, camera drag blocking while open, and one safe test toggle (e.g., show/hide telemetry box).
  - Deliver full, drop-in `.cs` files with explicit `.csproj` references (`AGENTS.md` §5.1–§5.3).
- [ ] **Step 3 — Live Inspector & Camera / FlyCam Tools**
  - Implement `InspectorTab.cs` (read-only area, cell, coords, rotation, `NpcList.Count`, `PlayerList.Count`, `EntityController.verticalSpeed` via cached `FieldRefAccess`, panic reset button).
  - Implement `CameraTab.cs` (attach/toggle built-in `FlyCam`, speed/sensitivity sliders, `CameraController` spectate entity selector, DoF/Bloom toggles).
- [ ] **Step 4 — Local Visual Sandbox & Registry Browser**
  - Implement `VisualsTab.cs` (local-only `wrapperTransform.localScale` & bone scale preview with original scale restore, local `Emotes` animation preview).
  - Implement `RegistryTab.cs` (lazy-loaded, searchable read-only browsers for `Items`, `Emotes`, `Quests`, `Shops`, and `SpellTemplates`).
- [ ] **Step 5 — Polish & Stability Hardening**
  - Stress-test scene transitions (Login → CharSelect → Area transfer → Logout) for Unity fake-null refs.
  - Ensure `ResetAllToVanilla()` executes cleanly on panic button click, menu disable, and `Plugin.OnDestroy()`.

---

## 8. Quick Working Guardrails (Cheat Sheet for Future Turns)

- Always cite exact class/method/field names from this file or verify directly against `Quack3D-RnD/Assembly-CSharp/Assembly-CSharp/` before writing patches.
- Never allocate `new GUIStyle()` or `new Texture2D()` inside `OnGUI()` — initialize once in `MenuTheme.InitStyles()`.
- Cache `AccessTools.FieldRefAccess<T, F>` delegates once in `GameRefs` — never call `GetField().GetValue()` per frame.
- Never call `FindObjectOfType` or `Resources.FindObjectsOfTypeAll` inside per-frame patches.
- Clamp `GUILayout.Window` / `GUI.Window` `Rect` to `Screen.width` and `Screen.height`.
- Guard every `Entity` / `EntityController` hook with an `isMe` check.
- Keep everything scoped to local/visual/camera/inspection tooling; never alter `AEC.sendRequest` or server-bound gameplay packets.
- Batch complete, drop-in `.cs` files rather than partial diff snippets.
