#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

echo "1) Day0002 checks (repo + CI verify + headless compile)"
tools/day0002_check.sh

echo
echo "2) PlayMode smoke tests (Unity must be closed)"
tools/unity_playmode_tests.sh

echo
echo "OK: Day0003 local validation complete."
