# Single-Player Mod Menu — BepInEx 5 Install & Setup Guide

> **Scope:** For **local, single-player Unity Mono** games only. Do not install mods into live multiplayer or anti-cheat protected games.

---

## 1. Verify Your Game Folder Structure

Before installing BepInEx, open your single-player game's root folder and confirm:
- It has a `<GameName>_Data\Managed\` folder containing `Assembly-CSharp.dll` (**Mono** build).
  - If you instead see `GameAssembly.dll` and `il2cpp_data\Metadata\global-metadata.dat`, the game is **IL2CPP** (which requires BepInEx 6 IL2CPP instead of BepInEx 5 Mono).
- Check whether the executable is **64-bit** (`x64`, most modern Unity games) or **32-bit** (`x86`).

---

## 2. Install BepInEx 5 (Mono)

1. Download the latest **BepInEx 5.x** release for your OS and architecture (usually `BepInEx_win_x64_5.x.x.zip` on Windows) from the official BepInEx GitHub releases page.
2. Extract the **contents** of the zip directly into your game's root folder (the folder containing the game `.exe` and `<GameName>_Data\`).
   After extracting, the folder should look like:
   ```text
   YourSinglePlayerGame/
   ├── YourGame.exe
   ├── YourGame_Data/
   ├── BepInEx/
   ├── doorstop_config.ini
   └── winhttp.dll
   ```
3. **Run the game once** to the main menu, then close it. BepInEx will generate `BepInEx\config\`, `BepInEx\plugins\`, and `BepInEx\LogOutput.log`.

---

## 3. Configure & Build `SinglePlayerModMenu`

1. Make sure you have the **.NET SDK** (`.NET 6+` or `.NET Framework 4.x` targeting pack) installed.
2. Open `SinglePlayerModMenu/SinglePlayerModMenu.csproj` and update these two lines to match your local game:
   ```xml
   <UnityGameDir>C:\Games\YourSinglePlayerGame</UnityGameDir>
   <ManagedDir>$(UnityGameDir)\YourGame_Data\Managed</ManagedDir>
   ```
   *(If your game doesn't include one of the optional modules like `UnityEngine.AudioModule.dll` or `UnityEngine.ParticleSystemModule.dll`, remove that `<Reference>` entry or replace with `UnityEngine.dll`.)*
3. From inside the `SinglePlayerModMenu/` folder, run:
   ```powershell
   dotnet build -c Release
   ```
4. The compiled plugin will be at:
   ```text
   SinglePlayerModMenu\bin\Release\net40\SinglePlayerModMenu.dll
   ```

---

## 4. Install the Mod Plugin

1. Copy `SinglePlayerModMenu.dll` into:
   ```text
   YourSinglePlayerGame\BepInEx\plugins\SinglePlayerModMenu.dll
   ```
2. Launch your single-player game.
3. Press **`F1`** in-game to open/close the **Single-Player Sandbox Menu**.

### Where Settings Are Saved
After the first launch, BepInEx creates:
```text
YourSinglePlayerGame\BepInEx\config\local.sandbox.singleplayermodmenu.cfg
```
You can change `ToggleMenuKey` (e.g. `Insert`, `F2`) or edit saved game folder paths there.

---

## 5. Available Tabs & Controls

- **Player:** Speed Boost (additive WASD), Super Jump (`Space`), Fly Mode (`WASD` + `Space`/`E` up + `Ctrl`/`Q` down + `Shift` boost), Character Scale, Teleport to Crosshair, and 3-slot Waypoints.
- **World:** Time Scale (slow-mo / freeze / turbo), `Physics.gravity` slider (Moon / Earth / Zero-G), Main Camera FOV override.
- **Chaos:** Bouncy World, Freeze Nearby Dynamic Objects, Shockwave Burst (force/radius sliders), Camera Shake, Quick Gravity Flips (Invert / Zero-G / Heavy 3x / Earth), Big-Head Mode, Disco Ambient Lighting, and Randomize/Restore Nearby Object Scales.
- **Toybox:** Spawn physics primitives (Cube, Sphere, Capsule, Cylinder) with configurable scale, launch speed, bouncy material, random colors, 5-block Tower Builder, 6-object Cannon Volley, and Clear All Spawned Toys.
- **Options:** Fog toggle & density, Ambient intensity, Shadow distance, Master volume, VSync, Target FPS cap.
- **Effects:** Scan & control scene `ParticleSystem`, `Animator` speed, and `AudioSource` playback.
- **Vars:** Browse and edit public `bool` / `int` / `float` / `string` fields on components attached to the `Player`-tagged object.
- **Triggers:** Invoke parameterless public void methods on `Player` components.
- **Env:** Inspect the running game's Unity version, backend (Mono/IL2CPP), and input system—or scan additional local game folders to get copy-ready `.csproj` paths.
- **Inspector:** Read-only scene, position, velocity, gravity, time scale, spawned toy count, and FPS readout.
- **Reset All to Vanilla:** Restores time scale, gravity, ambient lighting, bouncy materials, frozen objects, scattered scales, head/player scale, FOV, fly state, and clears spawned toys immediately.

---

## 6. Troubleshooting & Uninstall

- **Menu doesn't appear:** Open `BepInEx\LogOutput.log` and confirm you see `Single-Player Sandbox Menu v1.0.0 loaded.`
- **Player controls say `"Player object not found"`:** Some Unity games don't tag the player GameObject as `"Player"`. World/Options/Effects/Env/Inspector tabs still work; for custom player objects, update `GameRefs.Refresh()` to locate your game's player object.
- **Fly/Speed behaves strangely with custom controllers:** Games using `CharacterController` or custom physics scripts may override `transform.position` each frame; use `Vars` or a dedicated single-player Harmony patch for that game's controller.
- **Clean uninstall:** Delete `BepInEx\plugins\SinglePlayerModMenu.dll` (or remove `BepInEx\`, `doorstop_config.ini`, and `winhttp.dll` to remove BepInEx completely).
