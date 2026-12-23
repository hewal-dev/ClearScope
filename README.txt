ClearScope - Klares Zielfernrohr
================================

Zielfernrohre zeigen beim Zielen einen runden, vergroesserten Bereich mit dem
Original-Fadenkreuz. Ausserhalb des Kreises bleibt die normale Sicht - Munition,
Ladezustand und Lebensbalken bleiben sichtbar. Kein schwarzer Rand.


Vergroesserung
--------------

  Zielfernrohr klein    2x
  Zielfernrohr mittel   4x, mit dem Mausrad bis 8x
  Zielfernrohr gross    8x, mit dem Mausrad bis 16x

Der Zoom bezieht sich auf dein eigenes Sichtfeld (Option "Sichtfeld"/FOV).
Die Kreisgroesse entspricht dem Vanilla-Sichtkreis des jeweiligen Zielfernrohrs.


Konsolenbefehle (F1)
--------------------

Statt "clearscope" geht ueberall auch die Kurzform "cs".

  cs                 aktuelle Werte anzeigen
  cs bright 0.5      Zoombereich heller (z. B. 0.5) oder dunkler (z. B. -0.5);
                     0 = so hell wie aussen. Bereich -3 bis 3
  cs mouse 0.7       Maus im Zoom ruhiger (kleiner) oder schneller (groesser);
                     1 = wie im normalen Spiel. Bereich 0.01 bis 3

Im Multiplayer kann jeder Spieler diese Befehle benutzen, Rechte beim Host sind
nicht noetig. Die Werte gelten nur fuer den eigenen Rechner.

Die Werte werden sofort uebernommen und gespeichert (Datei ClearScope.cfg im
7-Days-Benutzerordner). Sie bleiben also auch bei Updates der Mod erhalten.


Installation
------------

  1. Spiel schliessen.
  2. Diesen Ordner "ClearScope" komplett nach
        7 Days To Die/Mods/ClearScope/
     kopieren. (Im Steam-Client: Rechtsklick auf das Spiel -> Verwalten ->
     Lokale Dateien durchsuchen -> Ordner "Mods".)
  3. Easy Anti-Cheat deaktivieren: Steam -> Rechtsklick auf das Spiel ->
     Eigenschaften -> Startoptionen -> "-noeac" ergaenzen.
  4. Spiel komplett neu starten.

Der Pfad muss danach so aussehen:

  7 Days To Die/Mods/ClearScope/ModInfo.xml


Deinstallation
--------------

Spiel schliessen, Ordner "ClearScope" aus "Mods" loeschen. Die Datei
ClearScope.cfg im 7-Days-Benutzerordner kann bleiben oder geloescht werden.


Hinweise
--------

- Reflexvisier und Kimme/Korn bleiben unveraendert (sie haben kein Overlay).
- Multiplayer: Die DLL wirkt clientseitig. Damit die Zoomstufen gelten, muss
  die Mod auch auf dem Server liegen; fehlt sie dort, bleibt der Vanilla-Zoom,
  aber ohne schwarzen Rand.
- Benoetigt Harmony - das bringt 7 Days to Die selbst mit
  (Mods/0_TFP_Harmony). In diesem Paket ist bewusst keine Harmony-DLL.


==============================================================================
English
==============================================================================

ClearScope - Clear Scope Zoom
-----------------------------

Scopes now show a round magnified area with the original reticle while you aim.
Outside the circle the normal view stays visible, so ammo, magazine state and
health bars are never hidden. No black border.


Magnification
-------------

  Small scope      2x
  Medium scope     4x, mouse wheel up to 8x
  Large scope      8x, mouse wheel up to 16x

Magnification is relative to your own field of view setting. The circle size
matches the vanilla scope view of the respective scope.


Console commands (F1)
---------------------

"cs" is a short form of "clearscope", both work everywhere.

  cs                 show the current values
  cs bright 0.5      brighter zoom area (e.g. 0.5) or darker (e.g. -0.5);
                     0 = same brightness as outside. Range -3 to 3
  cs mouse 0.7       calmer (smaller) or faster (larger) mouse in the zoom;
                     1 = same as the normal game. Range 0.01 to 3

In multiplayer every player can use these commands, no permissions on the host
are needed. The values only affect your own computer.

Values apply immediately and are stored in ClearScope.cfg inside your 7 Days to
Die user folder, so they survive mod updates.


Installation
------------

  1. Close the game.
  2. Copy this complete "ClearScope" folder to
        7 Days To Die/Mods/ClearScope/
     (Steam: right-click the game -> Manage -> Browse local files -> "Mods".)
  3. Disable Easy Anti-Cheat: Steam -> right-click the game -> Properties ->
     Launch Options -> add "-noeac".
  4. Fully restart the game.

The resulting path must look like this:

  7 Days to Die/Mods/ClearScope/ModInfo.xml


Uninstallation
--------------

Close the game and delete the "ClearScope" folder from "Mods". You may keep or
delete ClearScope.cfg in your 7 Days to Die user folder.


Notes
-----

- Reflex sights and iron sights stay unchanged (they have no overlay).
- Multiplayer: the DLL works client side. Zoom levels come from the mod's XML,
  so install the mod on the server as well; without it the server keeps vanilla
  zoom, but still without the black border.
- Requires Harmony, which 7 Days to Die ships itself (Mods/0_TFP_Harmony). This
  package deliberately contains no Harmony DLL.


Eltern vs Zombies - https://www.youtube.com/@ElternVSZombies
