#!/usr/bin/env bash
set -euo pipefail

PROJECT="${1:-$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)/client/EAClient}"
PV="$PROJECT/ProjectSettings/ProjectVersion.txt"

if [[ ! -f "$PV" ]]; then
  echo "FAIL: ProjectVersion.txt not found: $PV" >&2
  exit 1
fi

VER="$(awk -F': ' '/m_EditorVersion:/{print $2}' "$PV" | tr -d '\r')"
if [[ -z "${VER:-}" ]]; then
  echo "FAIL: Could not read m_EditorVersion from: $PV" >&2
  exit 1
fi

UNITY="/Applications/Unity/Hub/Editor/$VER/Unity.app/Contents/MacOS/Unity"
if [[ ! -x "$UNITY" ]]; then
  echo "FAIL: Unity binary not found/executable: $UNITY" >&2
  echo "Hint: Install this Editor version in Unity Hub: $VER" >&2
  exit 1
fi

echo "$UNITY"
