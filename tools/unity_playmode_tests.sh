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


ROOT="$(cd "$(dirname "$0")/.." && pwd)"
PROJECT="$ROOT/client/EAClient"

# Resolve Unity binary from the project version
VER="$(awk -F': ' '/m_EditorVersion:/{print $2}' "$PROJECT/ProjectSettings/ProjectVersion.txt")"
UNITY="/Applications/Unity/Hub/Editor/$VER/Unity.app/Contents/MacOS/Unity"
if [ ! -x "$UNITY" ]; then
  echo "FAIL: Unity binary not found: $UNITY"
  echo "Check Unity Hub installation for version: $VER"
  exit 1
fi

RESULTS="$ROOT/tools/testresults_playmode.xml"
LOG="$ROOT/tools/unity_playmode_tests.log"

echo "Unity:   $UNITY"
echo "Project: $PROJECT"
echo "Results: $RESULTS"
echo "Log:     $LOG"
echo

# Unity must be closed for this project; abort early if lock file suggests it's open
if [ -f "$PROJECT/Temp/UnityLockfile" ] || [ -f "$PROJECT/Library/UnityLockfile" ]; then
  echo "FAIL: Unity lock file detected (project likely open). Close Unity and retry."
  exit 1
fi

"$UNITY" --burst-disable-compilation -batchmode -nographics \
  -projectPath "$PROJECT" \
  -runTests -testPlatform playmode \
  -testResults "$RESULTS" \
  -forgetProjectPath \
  -logFile "$LOG"

echo
echo "---- test summary ----"
# Print the last lines and a quick pass/fail signal
tail -n 80 "$LOG" || true

# Unity generally exits non-zero on test failure; this is an additional guard
if grep -qE "Fail(ed)?\s*:\s*[1-9]" "$LOG"; then
  echo "FAIL: PlayMode tests reported failures. See: $LOG"
  exit 1
fi

echo "OK: PlayMode tests finished with no reported failures."
