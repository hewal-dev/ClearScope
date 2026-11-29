#!/usr/bin/env bash
# ClearScope Sync: gebauten Laufzeitbaum in das Live-Testziel kopieren.
#   Ziel (verbindlich): /home/hewal/7 Days/0 einzelne mods/ClearScope/
# Usage: bash sync.sh          -> nur Trockenlauf anzeigen
#        bash sync.sh --yes    -> Trockenlauf + echtes rsync + Hash-Vergleich
set -eu
MOD_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SRC="$MOD_ROOT/dist/ClearScope/"
DST="${CLEARSCOPE_TEST_DIR:-/home/hewal/7 Days/0 einzelne mods/ClearScope/}"
[ -f "$SRC/ClearScope.dll" ] || { echo "ERROR: erst build.sh ausfuehren." >&2; exit 1; }
rsync -av --delete --dry-run "$SRC" "$DST"
[ "${1:-}" = "--yes" ] || { echo "Trockenlauf. Echt synchronisieren: bash sync.sh --yes"; exit 0; }
rsync -av --delete "$SRC" "$DST"
TMP="$(mktemp -d)"; trap 'rm -rf "$TMP"' EXIT
(cd "$SRC" && find . -type f -exec sha256sum {} + | sort -k2) > "$TMP/src.sha"
(cd "$DST" && find . -type f -exec sha256sum {} + | sort -k2) > "$TMP/dst.sha"
diff "$TMP/src.sha" "$TMP/dst.sha" && echo "SYNC OK - Quelle und Ziel identisch"
