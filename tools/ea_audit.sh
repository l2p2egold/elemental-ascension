#!/usr/bin/env bash
set -euo pipefail

ROOT="${1:-$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)}"

echo "=== EA AUDIT ==="
echo "ROOT: $ROOT"
echo

fail(){ echo "FAIL: $*" >&2; exit 1; }
warn(){ echo "WARN: $*" >&2; }

test -d "$ROOT" || fail "Root folder not found: $ROOT"

# --- Git status (optional but useful)
if [ -d "$ROOT/.git" ]; then
  echo "== Git =="
  (cd "$ROOT" && git rev-parse --abbrev-ref HEAD >/dev/null 2>&1 && echo "Branch: $(git rev-parse --abbrev-ref HEAD)") || true
  (cd "$ROOT" && git status --porcelain | sed -n '1,20p') || true
  if [ -n "$(cd "$ROOT" && git status --porcelain)" ]; then
    warn "Working tree has uncommitted changes."
  else
    echo "OK: Working tree clean."
  fi
  echo
else
  warn "Not a git repository (no .git)."
  echo
fi

# --- Find Unity project (prefer client/EAClient if it is valid)
echo "== Unity project detection =="
CANDIDATES=()
if [ -d "$ROOT/client" ]; then
  while IFS= read -r -d '' d; do
    if [ -d "$d/Assets" ] && [ -d "$d/Packages" ] && [ -d "$d/ProjectSettings" ]; then
      CANDIDATES+=("$d")
    fi
  done < <(find "$ROOT/client" -maxdepth 2 -type d -print0)
fi

if [ ${#CANDIDATES[@]} -eq 0 ]; then
  fail "No Unity projects found under: $ROOT/client (missing Assets/Packages/ProjectSettings)."
fi

# Prefer EAClient if present
PROJECT=""
for d in "${CANDIDATES[@]}"; do
  if [[ "$d" == *"/EAClient" ]]; then PROJECT="$d"; break; fi
done
if [ -z "$PROJECT" ]; then
  PROJECT="${CANDIDATES[0]}"
fi

echo "Detected Unity project: $PROJECT"
echo

MANIFEST="$PROJECT/Packages/manifest.json"
PROJVER="$PROJECT/ProjectSettings/ProjectVersion.txt"
PROJSET="$PROJECT/ProjectSettings/ProjectSettings.asset"
BUILDSET="$PROJECT/ProjectSettings/EditorBuildSettings.asset"

test -f "$MANIFEST" || fail "Missing: $MANIFEST"
test -f "$PROJVER"  || warn "Missing: $PROJVER (Unity may not have written it yet)."
test -f "$PROJSET"  || warn "Missing: $PROJSET (Unity may not have written it yet)."
test -f "$BUILDSET" || warn "Missing: $BUILDSET (Build Settings not generated yet)."

if [ -f "$PROJVER" ]; then
  echo "== Unity version =="
  cat "$PROJVER" | sed -n '1,5p'
  echo
fi

echo "== Package checks (manifest.json) =="
python3 - <<PY
import json, sys
m = r"$MANIFEST"
data = json.load(open(m,"r",encoding="utf-8"))
deps = data.get("dependencies",{})
need = ["com.unity.inputsystem","com.unity.cinemachine"]
missing = [k for k in need if k not in deps]
print("Found:", ", ".join([f"{k}={deps.get(k)}" for k in need if k in deps]) or "(none)")
if missing:
    print("MISSING:", ", ".join(missing))
    sys.exit(2)
print("OK: required packages present in manifest.json")
PY
echo

echo "== Input System setting =="
if [ -f "$PROJSET" ]; then
  if grep -q "activeInputHandler:" "$PROJSET"; then
    VAL="$(grep -n "activeInputHandler:" "$PROJSET" | head -1)"
    echo "$VAL"
    if echo "$VAL" | grep -q "activeInputHandler: 1"; then
      echo "OK: New Input System enabled (activeInputHandler: 1)"
    else
      warn "activeInputHandler is not 1. Expected: activeInputHandler: 1"
    fi
  else
    warn "activeInputHandler not found in ProjectSettings.asset"
  fi
else
  warn "ProjectSettings.asset missing, cannot confirm Input System toggle."
fi
echo

echo "== Scene files =="
SCENES_DIR="$PROJECT/Assets/EA/Scenes"
SCENES=("Bootstrap" "Login" "CharacterSelect" "HavenHub")
if [ ! -d "$SCENES_DIR" ]; then
  warn "Missing scenes folder: $SCENES_DIR"
else
  for s in "${SCENES[@]}"; do
    if [ -f "$SCENES_DIR/$s.unity" ]; then
      echo "OK: $SCENES_DIR/$s.unity"
    else
      warn "Missing: $SCENES_DIR/$s.unity"
    fi
  done
fi
echo

echo "== Build Settings order (0..3) =="
if [ -f "$BUILDSET" ]; then
  # Show matching scene paths in the order they appear
  grep -n "Assets/EA/Scenes/" "$BUILDSET" || warn "No EA scenes referenced in EditorBuildSettings.asset"
  # Quick order validation (best-effort)
  ORDER="$(grep -o "Assets/EA/Scenes/[A-Za-z]*\.unity" "$BUILDSET" | tr '\n' ' ')"
  echo "Order seen: $ORDER"
else
  warn "EditorBuildSettings.asset missing, cannot confirm scene order."
fi
echo

echo "== Bootstrapper presence and wiring =="
BOOT_CS="$PROJECT/Assets/EA/Scripts/Runtime/Bootstrap/Bootstrapper.cs"
BOOT_META="$PROJECT/Assets/EA/Scripts/Runtime/Bootstrap/Bootstrapper.cs.meta"
BOOT_SCENE="$PROJECT/Assets/EA/Scenes/Bootstrap.unity"

if [ ! -f "$BOOT_CS" ]; then
  warn "Missing: $BOOT_CS"
else
  echo "OK: $BOOT_CS"
fi

if [ -f "$BOOT_META" ] && [ -f "$BOOT_SCENE" ]; then
  GUID="$(python3 - <<PY
import re
p=r"$BOOT_META"
t=open(p,"r",encoding="utf-8").read()
m=re.search(r"^guid:\s*([0-9a-f]+)\s*$", t, re.M)
print(m.group(1) if m else "")
PY
)"
  if [ -z "$GUID" ]; then
    warn "Could not extract GUID from: $BOOT_META"
  else
    if grep -q "$GUID" "$BOOT_SCENE"; then
      echo "OK: Bootstrap scene references Bootstrapper script GUID ($GUID)"
    else
      warn "Bootstrap scene does NOT reference Bootstrapper GUID ($GUID). EA_Bootstrap may be missing the component."
    fi
  fi
else
  warn "Cannot verify wiring (need both Bootstrapper.cs.meta and Bootstrap.unity)."
fi

if [ -f "$BOOT_SCENE" ]; then
  if grep -q "EA_Bootstrap" "$BOOT_SCENE"; then
    echo "OK: Bootstrap scene contains GameObject name 'EA_Bootstrap' (best-effort check)"
  else
    warn "Bootstrap scene does not contain 'EA_Bootstrap' string (may still exist if scene serialization differs)."
  fi
fi
echo

echo "=== AUDIT COMPLETE ==="
echo "If you saw any FAIL or WARN lines, paste the output here and I’ll give exact fix commands."
