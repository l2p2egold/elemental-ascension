#!/usr/bin/env bash
set -euo pipefail


# Auto-delete Finder junk, then fail only if any remain (permission issues)
find . -name ".DS_Store" -print -delete || true
if find . -name ".DS_Store" -print -quit | grep -q .; then
  echo "FAIL: .DS_Store still present (could not delete). Check permissions."
  exit 1
fi

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

PROJECT="$ROOT/client/EAClient"
MANIFEST="$PROJECT/Packages/manifest.json"
BUILDSET="$PROJECT/ProjectSettings/EditorBuildSettings.asset"

fail() { echo "FAIL: $*" >&2; exit 1; }
warn() { echo "WARN: $*" >&2; }

echo "=== CI VERIFY ==="
echo "ROOT: $ROOT"
echo

# Repo should be clean in CI; locally this helps too.
if ! git diff --quiet || ! git diff --cached --quiet; then
  fail "working tree not clean"
fi

[[ -d "$PROJECT" ]] || fail "Unity project not found at: $PROJECT"
[[ -f "$MANIFEST" ]] || fail "Missing manifest.json: $MANIFEST"
[[ -f "$BUILDSET" ]] || fail "Missing EditorBuildSettings.asset: $BUILDSET"

echo "== Packages =="
grep -q '"com.unity.inputsystem"' "$MANIFEST" || fail "Input System package missing from manifest.json"
grep -q '"com.unity.cinemachine"' "$MANIFEST" || fail "Cinemachine package missing from manifest.json"
echo "OK: required packages present"
echo

echo "== Scenes exist =="
for s in Bootstrap Login CharacterSelect HavenHub; do
  f="$PROJECT/Assets/EA/Scenes/$s.unity"
  [[ -f "$f" ]] || fail "Missing scene: $f"
  echo "OK: $f"
done
echo

echo "== Build Settings order (0..3) =="

line_for_path() {
  # Returns first line number where "path: <value>" appears, or empty.
  local p="$1"
  grep -n "path: $p" "$BUILDSET" 2>/dev/null | head -n 1 | cut -d: -f1
}

P0="Assets/EA/Scenes/Bootstrap.unity"
P1="Assets/EA/Scenes/Login.unity"
P2="Assets/EA/Scenes/CharacterSelect.unity"
P3="Assets/EA/Scenes/HavenHub.unity"

i0="$(line_for_path "$P0")"
i1="$(line_for_path "$P1")"
i2="$(line_for_path "$P2")"
i3="$(line_for_path "$P3")"

[[ -n "${i0:-}" ]] || fail "BuildSettings missing: $P0"
[[ -n "${i1:-}" ]] || fail "BuildSettings missing: $P1"
[[ -n "${i2:-}" ]] || fail "BuildSettings missing: $P2"
[[ -n "${i3:-}" ]] || fail "BuildSettings missing: $P3"

# Numeric order checks
if ! ([ "$i0" -lt "$i1" ] && [ "$i1" -lt "$i2" ] && [ "$i2" -lt "$i3" ]); then
  echo "Seen line numbers:"
  echo "  $P0 => $i0"
  echo "  $P1 => $i1"
  echo "  $P2 => $i2"
  echo "  $P3 => $i3"
  fail "BuildSettings scenes not in the required order 0..3"
fi

echo "OK: build settings include EA scenes in correct order"
echo "  $P0 => line $i0"
echo "  $P1 => line $i1"
echo "  $P2 => line $i2"
echo "  $P3 => line $i3"
echo

echo "== Bootstrapper wiring =="
BS="$PROJECT/Assets/EA/Scripts/Runtime/Bootstrap/Bootstrapper.cs"
BSC="$PROJECT/Assets/EA/Scenes/Bootstrap.unity"
META="$PROJECT/Assets/EA/Scripts/Runtime/Bootstrap/Bootstrapper.cs.meta"

[[ -f "$BS" ]] || fail "Missing Bootstrapper script: $BS"
[[ -f "$BSC" ]] || fail "Missing Bootstrap scene: $BSC"

if [[ -f "$META" ]]; then
  GUID="$(awk -F': ' '/^guid:/{print $2}' "$META" | tr -d '\r')"
  if [[ -n "${GUID:-}" ]]; then
    grep -q "$GUID" "$BSC" || fail "Bootstrap scene does not reference Bootstrapper GUID: $GUID"
    echo "OK: Bootstrap scene references Bootstrapper GUID"
  else
    warn "Could not parse GUID from: $META"
  fi
else
  warn "Missing meta file for Bootstrapper; wiring check partial: $META"
fi

if grep -q "EA_Bootstrap" "$BSC"; then
  echo "OK: Bootstrap scene includes 'EA_Bootstrap' string (best-effort)"
else
  warn "Bootstrap scene did not contain 'EA_Bootstrap' string (serialization may differ)."
fi

echo
echo "=== CI VERIFY OK ==="
