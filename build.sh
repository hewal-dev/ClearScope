#!/usr/bin/env bash
# ClearScope Build Script (7 Days to Die v3.3, Linux / Mono)
#
# Usage:
#   bash build.sh                    # Spielverzeichnis automatisch suchen
#   bash build.sh "/path/to/game"    # explizit angeben
#   GAME_DIR="/path/to/game" bash build.sh
#
# Benoetigt Mono (mcs). Die Spiel-Assemblies werden nur zum Kompilieren referenziert und
# niemals kopiert. Harmony kommt ausschliesslich aus der Spielinstallation
# (<Game>/Mods/0_TFP_Harmony/) und ist nie Teil des Build-Ergebnisses.

set -u

MOD_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SRC_DIR="$MOD_ROOT/src"
BIN_DIR="$MOD_ROOT/bin"
DIST="$MOD_ROOT/dist/ClearScope"
OUT_DLL="$BIN_DIR/ClearScope.dll"

find_game_dir() {
    local candidates=(
        "${GAME_DIR:-}"
        "$HOME/.steam/steam/steamapps/common/7 Days To Die"
        "$HOME/.local/share/Steam/steamapps/common/7 Days To Die"
        "$HOME/.steam/steam/steamapps/common/7 Days to Die"
        "/mnt/c/Program Files (x86)/Steam/steamapps/common/7 Days To Die"
    )
    local c
    for c in "${candidates[@]}"; do
        [ -n "$c" ] || continue
        if [ -d "$c/7DaysToDie_Data/Managed" ]; then
            printf '%s\n' "$c"
            return 0
        fi
    done
    return 1
}

GAME_DIR="${1:-$(find_game_dir || true)}"

if [ -z "$GAME_DIR" ] || [ ! -d "$GAME_DIR/7DaysToDie_Data/Managed" ]; then
    echo "ERROR: Spielverzeichnis nicht gefunden." >&2
    echo "Explizit angeben:  bash build.sh \"/path/to/7 Days To Die\"" >&2
    exit 1
fi

MANAGED="$GAME_DIR/7DaysToDie_Data/Managed"
# Harmony wird aus dem aktiven Mods-Ordner genommen (Symlink-Ziel), sonst aus der Installation.
HARMONY="${HARMONY:-}"
if [ -z "$HARMONY" ]; then
    if [ -f "$GAME_DIR/Mods/0_TFP_Harmony/0Harmony.dll" ]; then
        HARMONY="$(readlink -f "$GAME_DIR/Mods/0_TFP_Harmony/0Harmony.dll")"
    else
        HARMONY="$(find "$GAME_DIR" -name '0Harmony.dll' 2>/dev/null | head -1)"
    fi
fi

echo "=== ClearScope Build ==="
echo "Spielverzeichnis: $GAME_DIR"
echo "Harmony:          $HARMONY"
echo "Ausgabe:          $OUT_DLL"
echo

if ! command -v mcs >/dev/null 2>&1; then
    echo "ERROR: 'mcs' (Mono C# Compiler) fehlt. Installieren: sudo pacman -S mono" >&2
    exit 1
fi

if [ ! -f "$HARMONY" ]; then
    echo "ERROR: 0Harmony.dll nicht gefunden. Sie gehoert in die Spielinstallation (Mods/0_TFP_Harmony/)" >&2
    echo "       und darf NIE in einen Mod-Ordner kopiert werden. Alternativ HARMONY=/pfad/0Harmony.dll" >&2
    exit 1
fi

MISSING=0
for req in Assembly-CSharp.dll LogLibrary.dll InControl.dll UnityEngine.dll UnityEngine.CoreModule.dll \
           UnityEngine.InputLegacyModule.dll UnityEngine.AnimationModule.dll; do
    if [ ! -f "$MANAGED/$req" ]; then
        echo "ERROR: Referenz fehlt: $MANAGED/$req" >&2
        MISSING=1
    fi
done
[ "$MISSING" -eq 0 ] || exit 1

NETSTANDARD="${NETSTANDARD:-$(find /usr/lib/mono -name "netstandard.dll" -path "*/4.8-api/*" 2>/dev/null | head -1)}"
if [ -z "$NETSTANDARD" ]; then
    NETSTANDARD="$(find /usr/lib/mono -name "netstandard.dll" 2>/dev/null | head -1)"
fi
if [ -z "$NETSTANDARD" ]; then
    echo "ERROR: netstandard.dll nicht gefunden (Mono-Installation pruefen)." >&2
    exit 1
fi

mkdir -p "$BIN_DIR" "$DIST"

mcs -target:library -debug \
    -out:"$OUT_DLL" \
    -lib:"$MANAGED" \
    -r:Assembly-CSharp.dll \
    -r:LogLibrary.dll \
    -r:InControl.dll \
    -r:UnityEngine.dll \
    -r:UnityEngine.CoreModule.dll \
    -r:UnityEngine.InputLegacyModule.dll \
    -r:UnityEngine.AnimationModule.dll \
    -r:UnityEngine.IMGUIModule.dll \
    -r:Unity.Postprocessing.Runtime.dll \
    -r:"$HARMONY" \
    -r:"$NETSTANDARD" \
    "$SRC_DIR"/*.cs || { echo "BUILD FEHLGESCHLAGEN" >&2; exit 1; }

cp "$OUT_DLL" "$DIST/ClearScope.dll"
cp "$MOD_ROOT/ModInfo.xml" "$DIST/ModInfo.xml"
cp "$MOD_ROOT/README.txt" "$DIST/README.txt"
rm -f "$DIST/README.md"   # alte Markdown-Anleitung aus frueheren Builds
rm -rf "$DIST/Config"; cp -r "$MOD_ROOT/Config" "$DIST/Config"

# Harmony/MonoMod niemals mitliefern - das Spiel bringt Harmony selbst mit.
rm -f "$DIST/0Harmony.dll"
if find "$DIST" -type f \( -iname '*harmony*.dll' -o -iname 'monomod*' -o -iname 'mono.cecil*' \) | grep -q .; then
    echo "ERROR: Harmony/MonoMod-DLL im Laufzeitbaum ($DIST) - niemals ausliefern." >&2
    exit 1
fi

echo
echo "BUILD ERFOLGREICH"
sha256sum "$OUT_DLL"
echo
echo "Installation: den Ordner"
echo "  $DIST"
echo "nach"
echo "  <Mods>/ClearScope/"
echo "kopieren (oder sync.sh benutzen)."
