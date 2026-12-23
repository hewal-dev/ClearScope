ClearScope - Scope Zoom Without the Black Border

[heading][color=#e8892a]Kurzbeschreibung[/color][/heading]

[quote]ClearScope vergrößert beim Zielen mit Zielfernrohr nur einen Kreis in der Bildschirmmitte, mit dem Original-Fadenkreuz und vollständig sichtbarem HUD. Kein schwarzer Rand, keine verdeckte Munitionsanzeige, keine verdeckten Lebensbalken.[/quote]

[line]
[heading][color=#e8892a]Was macht ClearScope?[/color][/heading]

Beim Zielen mit einem Zielfernrohr legt 7 Days to Die das Scope-Overlay über den ganzen Bildschirm und zieht vier schwarze Balken darüber. Du siehst das Ziel, verlierst aber alles drumherum: Kompass, Munition, Magazin, Leben und Ausdauer, Hotbar und Quest-Anzeige. Genau diese Informationen brauchst du, wenn mehrere Zombies auf dich zukommen.

ClearScope behält das Zielfernrohr, zeichnet es aber wie ein Bild im Bild. Nur der runde Bereich in der Bildschirmmitte ist vergrößert. Außen bleibt die normale Sicht vollständig sichtbar, und außerhalb des Kreises wird überhaupt kein Overlay und kein schwarzer Rand gezeichnet.

[b]ClearScope verändert keine Item-Werte und keine Rezepte.[/b] Es ändert, wie das Zielen durch ein Zielfernrohr dargestellt wird, und ersetzt die Vanilla-Zoomstufen (feste Kamera-Sichtfelder) durch Vergrößerungen relativ zur eigenen Sichtfeld-Einstellung.

[line]
[heading][color=#e8892a]Funktionen[/color][/heading]

[list]
[*]Runder vergrößerter Bereich statt Vollbild-Overlay
[*]Der Rest des Bildschirms behält die normale Sicht, das HUD bleibt immer sichtbar
[*]Original-Fadenkreuz des Zielfernrohrs bleibt im Kreis erhalten
[*]Kleines Zielfernrohr: 2x
[*]Mittleres Zielfernrohr: 4x, mit dem Mausrad bis 8x
[*]Großes Zielfernrohr: 8x, mit dem Mausrad bis 16x
[*]Vergrößerung bezieht sich auf die eigene Sichtfeld-Einstellung
[*]Optionale Konsolenbefehle für Helligkeit im Kreis und Mausempfindlichkeit beim Zoomen
[*]Einstellungen liegen außerhalb des Mod-Ordners und überstehen Mod-Updates
[*]Kein schwarzer Rand und kein Vollbild-Overlay, auch wenn der Server die Mod nicht nutzt
[/list]

[line]
[heading][color=#e8892a]So funktioniert es[/color][/heading]

7 Days to Die blendet beim Zielen durch ein Zielfernrohr das Waffenmodell aus und zeichnet danach das Scope-Bild plus vier schwarze Rechtecke über den ganzen Bildschirm. ClearScope ersetzt genau diesen Zeichenschritt: Statt des Vollbild-Overlays rendert eine zweite Kamera mit verengtem Sichtfeld in eine quadratische Textur, die als Kreis in Größe und Lage des Vanilla-Sichtkreises gezeichnet wird. Das Waffenmodell bleibt wie im Original ausgeblendet, damit das 3D-Zielfernrohr die Sicht nicht blockiert.

Im Kreis liegt das Original-Fadenkreuz, der Treffpunkt bleibt also wie gewohnt die Kreismitte. Außerhalb siehst du das normale Kamerabild mit dem vollständigen HUD.

Die Vergrößerung wird relativ zur eigenen Sichtfeld-Einstellung in ein Kamera-Sichtfeld umgerechnet. Die Zoomstufen wirken deshalb unabhängig davon, mit welchem FOV du spielst.

[line]
[heading][color=#e8892a]Bedienung[/color][/heading]

[list=1]
[*]Ein kleines, mittleres oder großes Zielfernrohr auf eine passende Waffe bauen, falls noch keins montiert ist.
[*]Wie gewohnt mit der rechten Maustaste zielen.
[*]Ab 4x während des Zielens am Mausrad drehen, um die Vergrößerung zu ändern.
[/list]

Die Mod arbeitet ohne weitere Eingabe. Zwei optionale Konsolenbefehle (F1) passen das Ergebnis an:

[list]
[*][b]cs[/b] oder [b]clearscope[/b] zeigt die aktuellen Werte
[*][b]cs bright 0.5[/b] macht den Zoombereich heller, [b]cs bright -0.5[/b] dunkler, [b]0[/b] entspricht dem Rest des Bildschirms (Bereich −3 bis 3)
[*][b]cs mouse 0.7[/b] macht die Maus im Zoom ruhiger, [b]1[/b] entspricht dem normalen Spiel (Bereich 0.01 bis 3)
[/list]

Im Multiplayer kann jeder Spieler diese Befehle benutzen. Rechte beim Host sind nicht nötig, die Werte gelten nur für den eigenen Rechner.

Die Werte werden sofort übernommen und in [b]ClearScope.cfg[/b] im 7-Days-Benutzerordner gespeichert.

[line]
[heading][color=#e8892a]Installation[/color][/heading]

[list=1]
[*]Archiv herunterladen und entpacken.
[*]Den vollständigen Ordner [b]ClearScope[/b] in den Ordner [b]Mods[/b] der 7-Days-to-Die-Installation kopieren.
[*]Easy Anti-Cheat deaktivieren. ClearScope nutzt Harmony und lädt bei aktivem EAC nicht.
[*]Spiel vollständig neu starten.
[/list]

Der Pfad sollte danach so aussehen:

[code]7 Days To Die/Mods/ClearScope/ModInfo.xml[/code]

[line]
[heading][color=#e8892a]Anforderungen[/color][/heading]

[list]
[*]7 Days to Die V3.4 - V3.5
[*]Easy Anti-Cheat muss deaktiviert sein
[*]Keine weitere Gameplay-Mod erforderlich
[*]Harmony bringt 7 Days to Die selbst mit (Mods/0_TFP_Harmony); im Paket ist [b]keine[/b] Harmony-DLL
[/list]

Im Multiplayer dieselbe ClearScope-Version auf Server und Clients verwenden. Die Zoomstufen kommen aus der XML der Mod, deshalb gehört die Mod auch auf den Server. Läuft sie dort nicht, erhalten Clients trotzdem ein vergrößertes Bild ohne schwarzen Rand, aber mit den Vanilla-Zoomstufen.

[line]
[heading][color=#e8892a]Kompatibilität[/color][/heading]

ClearScope ändert die Darstellung des Scope-Overlays und das Kamerafeld beim Zielen. Items, Rezepte, Loot, Spielstände sowie Crafting- und Inventarfenster bleiben unangetastet.

Mods mit eigenen Waffen und eigenem Scope-Overlay funktionieren mit ClearScope, solange sie die Zoom-Aktion des Spiels verwenden. UI-Mods, die das gesamte Ziel-Overlay ersetzen, können mit ClearScope kollidieren, weil beide an derselben Stelle zeichnen wollen.

[line]
[heading][color=#e8892a]Bekannte Einschränkungen[/color][/heading]

[list]
[*]Reflexvisier und Kimme/Korn bleiben unverändert, weil sie kein Scope-Overlay haben.
[*]Größe und Farbe des Fadenkreuzes sind fest in der Mod hinterlegt.
[*]Der Kreis behält Größe und Lage des Vanilla-Sichtkreises des jeweiligen Zielfernrohrs.
[*]Ein Server ohne ClearScope behält für Clients die Vanilla-Zoomstufen.
[/list]

[line]
[heading][color=#e8892a]Deinstallation[/color][/heading]

Spiel schließen und den Ordner [b]ClearScope[/b] aus [b]Mods[/b] löschen. Die Datei [b]ClearScope.cfg[/b] im 7-Days-Benutzerordner kann bleiben oder gelöscht werden. ClearScope verändert keine Items, Rezepte oder Spielstände, eine Bereinigung des Spielstands ist also nicht nötig.

[line]
[heading][color=#e8892a]Fehlerberichte (Bug reports)[/color][/heading]

Probleme bitte über den Reiter [b]Bugs[/b] auf dieser Modseite melden und folgende Angaben beilegen:

[list]
[*]7-Days-to-Die-Version und Build-Nummer
[*]ClearScope-Version
[*]Einzelspieler oder Multiplayer
[*]Verwendetes Zielfernrohr und die Waffe, auf der es montiert war
[*]Weitere installierte UI- oder Ziel-Mods
[*]Screenshot der Situation
[*]Passende Stelle aus dem Client-Log
[/list]

[line]
[heading][color=#e8892a]Credits[/color][/heading]

Entwickelt von [b]Eltern vs Zombies[/b]

[url=https://www.youtube.com/@ElternVSZombies]Eltern vs Zombies auf YouTube[/url]

Quellcode, Bauanleitung und Fehlermeldungen:

[url=https://github.com/hewal-dev/ClearScope]github.com/hewal-dev/ClearScope[/url]

ClearScope nutzt Harmony, das 7 Days to Die selbst mitbringt, um das Zeichnen des Scope-Overlays zu ersetzen.

[line]
[heading][color=#e8892a]Berechtigungen[/color][/heading]

Die Mod darf verändert und als Bestandteil anderer Projekte, zum Beispiel Overhauls, verwendet werden, wenn [b]Eltern vs Zombies[/b] als ursprünglicher Autor genannt wird. Übersetzungen sind willkommen; bitte auf der Übersetzungsseite auf die Original-Mod verweisen.
