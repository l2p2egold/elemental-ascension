#!/usr/bin/env bash
set -euo pipefail


# --- CI preflight: clear stale Unity lock (Temp/UnityLockfile) ---
PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../client/EAClient" && pwd)"
LOCK_A="$PROJECT_DIR/Temp/UnityLockfile"
LOCK_B="$PROJECT_DIR/Library/UnityLockfile"

if [[ -f "$LOCK_A" || -f "$LOCK_B" ]]; then
  if pgrep -f '/Applications/Unity/Hub/Editor/.*/Unity\.app/Contents/MacOS/Unity' >/dev/null; then
    echo "FAIL: Unity lock file detected and Unity is running. Close Unity and retry."
    exit 1
  fi
  echo "WARN: stale Unity lock file present; removing (no Unity process detected)."
  rm -f "$LOCK_A" "$LOCK_B" || true
fi
# ----------------------------------------------------------------


PROJECT="${1:-$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)/client/EAClient}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

UNITY="$(tools/unity_path.sh "$PROJECT")"
LOG="$ROOT/tools/unity_compile.log"

# Guard: Unity must not already be running on this project (prevents lock error).
# Unity commonly creates Temp/UnityLockfile when open.
LOCKFILE="$PROJECT/Temp/UnityLockfile"
if [[ -f "$LOCKFILE" ]]; then
  echo "FAIL: UnityLockfile exists; project appears open: $LOCKFILE" >&2
  echo "Close Unity for this project, then rerun." >&2
  exit 1
fi

# Best-effort process check (won't catch everything, but helps).
if pgrep -fl "Unity.app/Contents/MacOS/Unity" >/dev/null 2>&1; then
  echo "WARN: Unity process detected. If compile fails with 'another Unity instance', quit Unity and rerun." >&2
fi

rm -f "$LOG"

echo "Unity: $UNITY"
echo "Project: $PROJECT"
echo "Log: $LOG"
echo

# Compile/import/resolve packages (Unity compiles on startup in batchmode)
"$UNITY" --burst-disable-compilation -batchmode -nographics -quit \
  -projectPath "$PROJECT" \
  -executeMethod EAEnsureScenesInBuildRunner.Run \
  -logFile "$LOG" || true

# Hard fail if we see C# compiler errors or compilation failure markers.
if grep -E -n "error CS[0-9]+:|Compilation failed|Scripts have compiler errors" "$LOG" >/dev/null 2>&1; then
  echo "FAIL: Unity compile errors detected."
  echo "---- last 200 log lines ----"
  tail -n 200 "$LOG"
  exit 1
fi

# Also fail on a subset of fatal markers (avoid overly broad 'Exception' checks).
if grep -E -n "Fatal Error!|Aborting batchmode due to fatal error" "$LOG" >/dev/null 2>&1; then
  echo "FAIL: Unity fatal error detected."
  echo "---- last 200 log lines ----"
  tail -n 200 "$LOG"
  exit 1
fi

echo "OK: Unity headless compile/import completed with no compiler errors."
echo "---- last 80 log lines ----"
tail -n 80 "$LOG"
