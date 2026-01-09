#!/usr/bin/env bash
set -euo pipefail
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
# Ensure exactly these four paths appear, in order.
EXPECTED=(
  "Assets/EA/Scenes/Bootstrap.unity"
  "Assets/EA/Scenes/Login.unity"
  "Assets/EA/Scenes/CharacterSelect.unity"
  "Assets/EA/Scenes/HavenHub.unity"
)

# Extract all build settings scene paths (order preserved)
mapfile -t SEEN < <(grep -E '^\s*path:\s' "$BUILDSET" | sed -E 's/^\s*path:\s*//')

# Find first occurrence indexes for each expected scene in SEEN
idx() {
  local target="$1"
  for i in "${!SEEN[@]}"; do
    [[ "${SEEN[$i]}" == "$target" ]] && { echo "$i"; return 0; }
  done
  echo "-1"
}

i0="$(idx "${EXPECTED[0]}")"
i1="$(idx "${EXPECTED[1]}")"
i2="$(idx "${EXPECTED[2]}")"
i3="$(idx "${EXPECTED[3]}")"

[[ "$i0" -ge 0 ]] || fail "BuildSettings missing: ${EXPECTED[0]}"
[[ "$i1" -ge 0 ]] || fail "BuildSettings missing: ${EXPECTED[1]}"
[[ "$i2" -ge 0 ]] || fail "BuildSettings missing: ${EXPECTED[2]}"
[[ "$i3" -ge 0 ]] || fail "BuildSettings missing: ${EXPECTED[3]}"

# Ensure order increases
if ! ([[ "$i0" -lt "$i1" ]] && [[ "$i1" -lt "$i2" ]] && [[ "$i2" -lt "$i3" ]]); then
  fail "BuildSettings scenes not in the required order 0..3"
fi

echo "OK: build settings include EA scenes in correct order"
echo

echo "== Bootstrapper wiring =="
BS="$PROJECT/Assets/EA/Scripts/Runtime/Bootstrap/Bootstrapper.cs"
BSC="$PROJECT/Assets/EA/Scenes/Bootstrap.unity"
[[ -f "$BS" ]] || fail "Missing Bootstrapper script: $BS"
[[ -f "$BSC" ]] || fail "Missing Bootstrap scene: $BSC"

# Best-effort checks (GUID-based wiring is what matters).
GUID_LINE="$(grep -n "guid:" "$PROJECT/Assets/EA/Scripts/Runtime/Bootstrap/Bootstrapper.cs.meta" 2>/dev/null || true)"
if [[ -z "$GUID_LINE" ]]; then
  warn "Cannot read Bootstrapper.cs.meta GUID; scene wiring check may be partial."
else
  GUID="$(awk -F': ' '{print $2}' <<<"$GUID_LINE" | tr -d '\r')"
  if ! grep -q "$GUID" "$BSC"; then
    fail "Bootstrap scene does not reference Bootstrapper GUID: $GUID"
  fi
  echo "OK: Bootstrap scene references Bootstrapper GUID"
fi

if grep -q "EA_Bootstrap" "$BSC"; then
  echo "OK: Bootstrap scene includes 'EA_Bootstrap' string (best-effort)"
else
  warn "Bootstrap scene did not contain 'EA_Bootstrap' string (serialization may differ)."
fi

echo
echo "=== CI VERIFY OK ==="
