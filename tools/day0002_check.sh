#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

echo "1) Repo + asset audit"
tools/verify.sh
echo

echo "2) CI-safe verification"
tools/ci_verify.sh
echo

echo "3) Unity headless compile (must have Unity closed for this project)"
tools/unity_compile.sh "$ROOT/client/EAClient"
echo
echo "OK: Day0002 local validation complete."
