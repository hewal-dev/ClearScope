# Changelog – Klares Zielfernrohr (ClearScope)

Aktuelle Version: `1.2.4`

## [1.2.4] – 2026-12-25
- **Verbessert:** Das vergrößerte Bild erscheint beim Zielen mit Zielfernrohr sofort. Vorher gab es eine kurze Wartezeit, in der noch nichts vergrößert war.
- **Verbessert:** Kein kurzes Stocken mehr beim ersten Zielen nach dem Spielstart.
- **Status:** Auf NexusMods veröffentlicht (2026-12-25)

## [1.2.3] – 2026-12-23
- **Behoben:** Im Multiplayer kann jetzt jeder Spieler `cs mouse` und `cs bright` benutzen, unabhängig von seinen Rechten beim Host. Die Werte gelten nur für den eigenen Rechner.
- **Status:** Auf NexusMods veröffentlicht (2026-12-23)

NexusMods-Text (Englisch, zum Kopieren, eine Zeile = ein Stichpunkt; enthält auch 1.2.2, das nie veröffentlicht wurde):

```text
Fixed: "cs mouse" now also works with the mouse (it only affected controllers before) and goes down to 0.01.
Fixed: In multiplayer every player can now use the "cs" commands, no permissions on the host needed.
Note: If you had lowered the value before, start again with "cs mouse 1".
```

## [1.2.2] – 2026-12-23
- **Behoben:** `cs mouse` wirkte bisher nur beim Controller, nicht bei der Maus. Dadurch schwenkte das gezoomte Bild mit der Maus zu schnell, egal welcher Wert eingestellt war.
- **Geändert:** `cs mouse` lässt sich jetzt bis `0.01` herunterstellen (vorher `0.1`).
- **Hinweis:** Wer wegen des Fehlers einen sehr kleinen Wert eingestellt hat, sollte zuerst mit `cs mouse 1` neu beginnen.
- **Status:** Interne Zwischenversion (durch 1.2.3 abgelöst)

## [1.2.1] – 2026-11-29
- **Geändert:** Konsolenbefehle zur Feineinstellung auf `cs` (Kurzform) und `clearscope` mit den Optionen `bright` (Helligkeit) und `mouse` (Mausempfindlichkeit) vereinheitlicht.
- **Status:** Auf NexusMods veröffentlicht

## [1.2.0] – 2026-11-29
- **Behoben:** Zu dunkle Darstellung im vergrößerten Zielkreis korrigiert und Mausempfindlichkeit beim Zielen mit starker Vergrößerung angepasst.
- **Neu:** Helligkeit und Mausempfindlichkeit lassen sich im Spiel über die Konsole anpassen.
- **Status:** Interne Zwischenversion (durch 1.2.1 abgelöst)

## [1.1.0] – 2026-11-29
- **Neu:** Bild-im-Bild-Zoom — nur noch der runde Bereich im Zielfernrohr wird vergrößert (2x / 4x–8x / 8x–16x per Mausrad), während die restliche Umgebung rundherum normal sichtbar bleibt.
- **Status:** Interne Zwischenversion (durch 1.2.1 abgelöst)

## [1.0.0] – 2026-11-29
- **Neu:** Erstversion ohne schwarzen Vollbild-Rand beim Zielen mit Zielfernrohren; Munition, Ladezustand und Lebensbalken bleiben jederzeit sichtbar.
- **Status:** Interne Zwischenversion
