ClearScope - Scope Zoom Without the Black Border

[heading][color=#e8892a]Short description[/color][/heading]

[quote]ClearScope magnifies your view in a circle in the middle of the screen while you aim through a scope, keeping the original reticle and the complete HUD visible. No black border, no hidden ammo counter, no hidden health bar.[/quote]

[line]
[heading][color=#e8892a]What does ClearScope do?[/color][/heading]

In 7 Days to Die, aiming through a scope covers the whole screen with the scope overlay and four black borders. You see the target, but you lose everything around it: the compass, your ammunition, the magazine, your health and stamina, the hotbar and the quest tracker. In a fight with several zombies that is exactly the information you need.

ClearScope keeps the scope, but draws it the way a real picture-in-picture works. Only the round area in the middle of the screen is magnified. Around it the normal view stays fully visible, and outside the circle no overlay or black border is drawn at all.

[b]ClearScope does not change item stats or recipes.[/b] It changes how aiming through a scope is drawn, and it replaces the vanilla zoom steps (fixed camera fields of view) with magnification values relative to your own field of view.

[line]
[heading][color=#e8892a]Features[/color][/heading]

[list]
[*]Circular magnified view instead of a full-screen scope overlay
[*]The rest of the screen keeps the normal view, so the HUD is never covered
[*]Original reticle of the scope is kept inside the circle
[*]Small scope: 2x
[*]Medium scope: 4x, adjustable up to 8x with the mouse wheel
[*]Large scope: 8x, adjustable up to 16x with the mouse wheel
[*]Magnification is relative to your own field of view setting
[*]Optional console commands for brightness inside the circle and mouse sensitivity while zoomed
[*]Settings are stored outside the mod folder and survive mod updates
[*]No black border, no full-screen overlay, also when a server does not run the mod
[/list]

[line]
[heading][color=#e8892a]How it works[/color][/heading]

7 Days to Die hides the weapon model while you aim through a scope and then draws the scope image plus four black rectangles over the whole screen. ClearScope replaces that drawing step: instead of the full-screen overlay it renders a second camera with the narrowed field of view into a square texture and draws it as a circle with the size and position of the vanilla scope view. The weapon model stays hidden exactly as in vanilla, so the 3D scope does not block your view.

The circle is filled with the vanilla scope reticle, so the aiming point is the centre of the circle, as usual. Outside the circle you see the normal camera image with the full HUD.

Magnification is converted into a camera field of view relative to your own FOV setting, which is why the values look consistent no matter which FOV you play with.

[line]
[heading][color=#e8892a]How to use[/color][/heading]

[list=1]
[*]Install a small, medium or large scope on a compatible weapon if it does not have one yet.
[*]Aim as usual with the right mouse button.
[*]From 4x upward, turn the mouse wheel while aiming to change the magnification.
[/list]

The mod works without any further input. Two optional console commands (F1) let you tune the result:

[list]
[*][b]cs[/b] or [b]clearscope[/b] shows the current values
[*][b]cs bright 0.5[/b] makes the zoom area brighter, [b]cs bright -0.5[/b] darker, [b]0[/b] matches the rest of the screen (range -3 to 3)
[*][b]cs mouse 0.7[/b] makes the mouse calmer inside the zoom, [b]1[/b] equals the normal game (range 0.01 to 3)
[/list]

In multiplayer every player can use these commands. No permissions on the host are needed, and the values only affect your own computer.

The values apply immediately and are saved to [b]ClearScope.cfg[/b] in your 7 Days to Die user folder.

[line]
[heading][color=#e8892a]Installation[/color][/heading]

[list=1]
[*]Download and extract the archive.
[*]Copy the complete [b]ClearScope[/b] folder into the [b]Mods[/b] folder of your 7 Days to Die installation.
[*]Disable Easy Anti-Cheat. ClearScope uses Harmony and will not load while EAC is enabled.
[*]Fully restart the game.
[/list]

The resulting path should look similar to this:

[code]7 Days To Die/Mods/ClearScope/ModInfo.xml[/code]

[line]
[heading][color=#e8892a]Requirements[/color][/heading]

[list]
[*]7 Days to Die V3.4 - V3.5
[*]Easy Anti-Cheat must be disabled
[*]No additional gameplay mod is required
[*]Harmony is provided by 7 Days to Die itself (Mods/0_TFP_Harmony); the package contains [b]no[/b] Harmony DLL
[/list]

For multiplayer, use the same version of ClearScope on the server and on the clients. The magnification values are read from the mod's XML, so the mod belongs on the server as well. If the server does not run ClearScope, clients still get a magnified picture without the black border, but with the vanilla zoom levels.

[line]
[heading][color=#e8892a]Compatibility[/color][/heading]

ClearScope changes the drawing of the scope overlay and the camera field of view while aiming. It does not touch items, recipes, loot, save files or the crafting and inventory windows.

Mods that add their own weapons with a scope overlay can use ClearScope as well, as long as they use the game's own zoom action. UI mods that replace the whole aiming overlay may conflict with ClearScope because both want to draw at the same place.

[line]
[heading][color=#e8892a]Known limitations[/color][/heading]

[list]
[*]Reflex sights and iron sights stay unchanged, because they have no scope overlay.
[*]Reticle size and colour are fixed in the mod.
[*]The circle keeps the size and position of the vanilla scope view for the respective scope.
[*]A server without ClearScope keeps the vanilla zoom levels for clients.
[/list]

[line]
[heading][color=#e8892a]Uninstallation[/color][/heading]

Close the game and delete the [b]ClearScope[/b] folder from your [b]Mods[/b] directory. You may keep or delete [b]ClearScope.cfg[/b] in your 7 Days to Die user folder. ClearScope does not modify items, recipes or save files, so no save-game cleanup is required.

[line]
[heading][color=#e8892a]Bug reports[/color][/heading]

Please report problems through the [b]Bugs[/b] tab on this mod page and include the following information:

[list]
[*]Your 7 Days to Die version and build number
[*]Your ClearScope version
[*]Single-player or multiplayer
[*]The scope you used and the weapon it was installed on
[*]Any other installed UI or aiming mods
[*]A screenshot of the situation
[*]The relevant section of the client log
[/list]

[line]
[heading][color=#e8892a]Credits[/color][/heading]

Developed by [b]Eltern vs Zombies[/b]

[url=https://www.youtube.com/@ElternVSZombies]Eltern vs Zombies on YouTube[/url]

Source code, build instructions and issue tracker:

[url=https://github.com/hewal-dev/ClearScope]github.com/hewal-dev/ClearScope[/url]

ClearScope uses Harmony, which 7 Days to Die ships itself, to replace the scope overlay drawing.

[line]
[heading][color=#e8892a]Permissions[/color][/heading]

You may modify this mod and include it in other projects, such as overhauls, as long as [b]Eltern vs Zombies[/b] is credited as the original author of the mod. Translations are welcome; please mention the original mod in your translation page.
