# ClearScope – Scope Zoom Without the Black Border

**Picture-in-picture scope zoom for 7 Days to Die v3.x (PC / Linux).**

Aiming through a scope normally covers the whole screen with the scope overlay and four black
borders. ClearScope keeps the scope, but magnifies only a circle in the middle of the screen —
around it the normal view and the complete HUD stay visible.

An independent development by **Eltern vs Zombies**, released under the **MIT License**.

---

## Features

| Feature | Description |
|---------|-------------|
| 🔭 **Picture in picture** | Only the round area in the centre is magnified, the rest of the screen keeps the normal view |
| 🚫 **No black border** | No full-screen overlay and no black rectangles while aiming |
| 📊 **HUD stays visible** | Ammunition, magazine, health, stamina, hotbar, compass and quest tracker are never covered |
| 🎯 **Vanilla reticle** | The scope's own reticle is drawn inside the circle, so the aim point is still the centre |
| 🔢 **Magnification steps** | Small scope 2x, medium 4x (wheel up to 8x), large 8x (wheel up to 16x) |
| 📐 **FOV relative** | Magnification is relative to your own field-of-view setting, not a fixed camera FOV |
| 🎛️ **Console tuning** | `cs bright` for the brightness inside the circle, `cs mouse` for the mouse sensitivity while zoomed |
| 💾 **Settings survive updates** | Values are stored in `ClearScope.cfg` in the user folder, outside the mod folder |
| 🧩 **Graceful fallback** | Without the mod's XML (e.g. on a server that does not run it) the client still zooms without the black border |

---

## Usage

1. Install a small, medium or large scope on a compatible weapon.
2. Aim with the right mouse button as usual.
3. From 4x upwards, turn the mouse wheel while aiming to change the magnification.

Two optional console commands (F1) tune the result:

| Command | Effect |
|---------|--------|
| `cs` / `clearscope` | show the current values |
| `cs bright 0.5` | zoom area brighter (`-0.5` darker, `0` = same as the rest of the screen), range −3 to 3 |
| `cs mouse 0.7` | calmer (`smaller`) or faster (`larger`) mouse inside the zoom, `1` = normal game, range 0.01 to 3 |

In multiplayer every player can use them without any permissions on the host; the values only
affect the player's own computer.

---

## Installation

1. Download `ClearScope-Scope-Zoom-Without-the-Black-Border-<version>.zip` from the
   [Releases page](https://github.com/hewal-dev/ClearScope/releases) (or build from source, below).
2. Extract the `ClearScope` folder into your mods directory:
   ```
   .../7 Days To Die/Mods/ClearScope/
   ```
   After extracting you should see `ClearScope.dll`, `ModInfo.xml`, `Config/` and `README.txt`.
   **Do not add `0Harmony.dll` here:** the game ships Harmony itself in
   `<Mods>/0_TFP_Harmony/` (Harmony 2.13), and an extra copy inside a mod folder can produce
   errors at startup.
3. **Disable EAC** (Easy Anti-Cheat) for the game — required for any Harmony mod.
4. Start the game. `[ClearScope] 1.2.3 geladen - Zielfernrohr ohne schwarzen Rand aktiv` appears
   in the client log.

For a clean install, only copy build outputs — never the source files, build scripts or project
configuration into the game's mods folder.

Multiplayer: client and server should run the **same mod version**. The magnification values are
read from the mod's XML, so the mod belongs on the server as well. If the server does not run
ClearScope, clients still get the magnified picture without the black border, but with the vanilla
zoom steps.

---

## Building from Source

The mod is plain C# compiled against the game's own assemblies. Nothing from the game is bundled —
you compile against your own local installation.

### Requirements

- **7 Days to Die v3.x** installed locally (used only as a compile-time reference)
- **Mono** (`mcs`) on Linux
- `0Harmony.dll` from your own installation, at `<Game>/Mods/0_TFP_Harmony/0Harmony.dll`
  (Harmony 2.13, MIT-licensed). The build script picks it up automatically — never copy a Harmony
  DLL into a mod folder.

### Linux (Mono)

```bash
# auto-detect the game directory
bash build.sh

# or point it explicitly
bash build.sh "/path/to/7 Days To Die"
GAME_DIR="/path/to/7 Days To Die" bash build.sh
```

The script checks its prerequisites (compiler, game assemblies, Harmony, `netstandard.dll`) and
fails with a clear message if something is missing. It writes `bin/ClearScope.dll` and prepares the
ready-to-copy runtime tree in `dist/ClearScope/` (DLL + `ModInfo.xml` + `Config/` + `README.txt`).

### Windows

No MSBuild project is shipped — the compile line from `build.sh` maps directly to the .NET
compiler:

```bat
csc -target:library -out:ClearScope.dll ^
    -lib:"C:\Program Files (x86)\Steam\steamapps\common\7 Days To Die\7DaysToDie_Data\Managed" ^
    -r:Assembly-CSharp.dll -r:LogLibrary.dll -r:InControl.dll ^
    -r:UnityEngine.dll -r:UnityEngine.CoreModule.dll -r:UnityEngine.InputLegacyModule.dll ^
    -r:UnityEngine.AnimationModule.dll -r:UnityEngine.IMGUIModule.dll ^
    -r:Unity.Postprocessing.Runtime.dll ^
    -r:"C:\Program Files (x86)\Steam\steamapps\common\7 Days To Die\Mods\0_TFP_Harmony\0Harmony.dll" ^
    src\*.cs
```

Then copy `ClearScope.dll`, `ModInfo.xml`, `Config/` and `README.txt` into
`.../7 Days To Die/Mods/ClearScope/`.

### Deploy to a test installation

`sync.sh` mirrors `dist/ClearScope/` into `/home/hewal/7 Days/0 einzelne mods/ClearScope/` with a
dry run first and a SHA-256 comparison afterwards. It is hard-wired to the author's test layout and
is **not** needed to use or build the mod.

---

## How it works

7 Days to Die hides the weapon model while aiming through a scope and then draws the scope image
plus four black rectangles over the whole screen. ClearScope replaces that drawing step: a second
camera with a narrowed field of view renders into a square render texture, which is drawn as a
circle at the size and position of the vanilla scope view. The weapon model stays hidden as in
vanilla, so the 3D scope does not block the view.

| Patch | Purpose |
|-------|---------|
| `ItemActionZoom.OnScreenOverlay` (prefix) | skips the overlay and the black rectangles, draws the circle instead |
| `ItemActionZoom.IsHUDDisabled` (postfix) | keeps the HUD enabled while aiming |
| `ItemActionZoom.GetIronSights` (prefix) | keeps the main camera at the normal FOV |
| `ItemActionZoom.OnModificationsChanged` (postfix) | reads the `ClearScopeZoom` property from the mod's XML |
| `ItemActionZoom.ConsumeScrollWheel` (prefix) | mouse wheel changes the magnification, from 4x upwards |
| `PlayerMoveController.Update` (transpiler) | feeds the equivalent full-screen FOV into the vanilla sensitivity damping and applies `cs mouse` |
| `GUIWindowConsole.EnterCommand` (transpiler) | runs `cs` on the player's own computer, so no host permissions are needed; all other commands are untouched |

Fallback: if the `ClearScopeZoom` property or a required shader is missing, the mod falls back to
the v1.0.0 behaviour — a full-screen zoom without the black border and with the HUD visible.

---

## Project Layout

```
ClearScope/
├── src/ClearScopeMain.cs         Mod entry point + Harmony bootstrap
├── src/Patches.cs                Harmony patches on the zoom action, HUD and zoom steps
├── src/ScopeRenderer.cs          Second camera, render texture, circle drawing
├── src/Sensitivity.cs            Transpiler for the mouse sensitivity while zoomed
├── src/ConsoleAccess.cs          Runs `cs` locally for multiplayer clients
├── src/Settings.cs               Settings file + console command
├── Config/item_modifiers.xml     ClearScopeZoom on the three vanilla scopes
├── README.txt                    Player manual, shipped inside the release ZIP
├── build.sh                      Linux/Mono build script
├── sync.sh                       Deploy to a local test installation (author tooling)
├── tools/build_nexus_media.py    Promo-image generator (optional, needs Pillow)
├── LICENSE, NEXUS_DESCRIPTION_*  License and the Nexus mod page text
└── ClearScope.md (in the parent workspace)   Developer log, German
```

---

## Compatibility

ClearScope changes the drawing of the scope overlay and the camera field of view while aiming. It
does not touch items, recipes, loot, save files, or the crafting and inventory windows.

Mods that add their own weapons with a scope overlay work with ClearScope as long as they use the
game's own zoom action. UI mods that replace the whole aiming overlay may conflict, because both
want to draw at the same place.

Reflex sights and iron sights are unchanged — they have no scope overlay.

---

## License & Credits

**MIT License** — see [LICENSE](LICENSE). Copyright (c) 2026 Eltern vs Zombies.

You may modify this mod and include it in other projects, including overhauls, as long as
**Eltern vs Zombies** is credited as the original author.

- **Author:** Eltern vs Zombies — [YouTube](https://www.youtube.com/@ElternVSZombies)
- **Third-party:** the mod is compiled against the [Harmony](https://github.com/pardeike/Harmony)
  library by Andreas Pardeike (MIT). **No Harmony binary is included in this repository or in the
  release ZIP** — 7 Days to Die ships its own copy in `<Mods>/0_TFP_Harmony/`. 7 Days to Die game
  assemblies are **not** included and are referenced only at compile time.

**Not affiliated with The Fun Pimps.** 7 Days to Die is a trademark of The Fun Pimps Entertainment LLC.
