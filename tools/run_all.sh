#!/usr/bin/env bash
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$REPO_ROOT"

# Keep the tree clean
find . -name ".DS_Store" -print -delete || true
rm -f client/EAClient/Temp/UnityLockfile || true

# Unity compile + playmode
tools/unity_compile.sh
tools/unity_playmode_tests.sh

# Fail on scary patterns
grep -nE "error CS|Compilation failed|Scripts have compiler errors|Exception:|NullReferenceException|MissingReferenceException|FAIL" \
  tools/unity_compile.log tools/unity_playmode_tests.log && exit 1 || true

# Fail if NUnit XML reports failures
python3 - <<'PY'
import xml.etree.ElementTree as ET
from pathlib import Path

p = Path("tools/testresults_playmode.xml")
if not p.exists():
    raise SystemExit("FAIL: tools/testresults_playmode.xml not found")

root = ET.parse(p).getroot()
fails = []
for tc in root.iter():
    name = tc.attrib.get("name") or tc.attrib.get("fullname")
    result = (tc.attrib.get("result") or tc.attrib.get("outcome") or "").lower()
    if name and result in ("failed","failure"):
        fails.append(name)

print("Total failures:", len(fails))
if fails:
    print("FAILED TESTS:")
    for f in fails[:50]:
        print(" -", f)
    raise SystemExit(1)

print("RESULT: OK (compile + tests + log scan)")
PY
