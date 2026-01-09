#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"
tools/ea_audit.sh
git diff --quiet && git diff --cached --quiet || { echo "FAIL: working tree not clean"; git status; exit 1; }
