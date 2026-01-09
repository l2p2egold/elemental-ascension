#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
PROJECT="$ROOT/client/EAClient"
MANIFEST="$PROJECT/Packages/manifest.json"

if [ ! -d "$PROJECT/Assets" ] || [ ! -f "$PROJECT/ProjectSettings/ProjectVersion.txt" ]; then
  echo "FAIL: Unity project not found at: $PROJECT"
  exit 1
fi

echo "== Day0003: Add Unity Test Framework =="
python3 - <<'PY'
import json, pathlib
manifest_path = pathlib.Path("client/EAClient/Packages/manifest.json")
data = json.loads(manifest_path.read_text(encoding="utf-8"))
deps = data.setdefault("dependencies", {})

# Unity Test Framework (works across modern Unity versions; Unity will resolve if a newer compatible is needed)
deps.setdefault("com.unity.test-framework", "1.4.5")

manifest_path.write_text(json.dumps(data, indent=2, sort_keys=True) + "\n", encoding="utf-8")
print("OK: manifest.json updated (com.unity.test-framework ensured).")
PY

echo
echo "== Day0003: Create PlayMode smoke tests =="
TEST_DIR="$PROJECT/Assets/EA/Tests/PlayMode"
mkdir -p "$TEST_DIR"

cat > "/EA.PlayModeTests.asmdef" <<'JSON'
{
  "name": "EA.PlayModeTests",
  "references": [],
  "includePlatforms": [],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "overrideReferences": false,
  "precompiledReferences": [],
  "autoReferenced": true,
  "defineConstraints": [],
  "versionDefines": [],
  "noEngineReferences": false,
  "optionalUnityReferences": [
    "TestAssemblies"
  ]
}
JSON

cat > "$TEST_DIR/BootstrapSmokeTests.cs" <<'CS'
#if UNITY_INCLUDE_TESTS
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EA.Tests.PlayMode
{
    public class BootstrapSmokeTests
    {
        [UnityTest]
        public IEnumerator BootstrapScene_Loads_And_HasBootstrapper()
        {
            // Load Bootstrap scene by name (file: Assets/EA/Scenes/Bootstrap.unity)
            var op = SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            Assert.IsNotNull(op, "LoadSceneAsync returned null (Bootstrap scene missing from build settings?).");

            while (!op.isDone)
                yield return null;

            // Verify expected bootstrap GameObject exists
            var go = GameObject.Find("EA_Bootstrap");
            Assert.IsNotNull(go, "EA_Bootstrap GameObject not found in Bootstrap scene.");

            // Verify Bootstrapper component exists (namespace used in your runtime code)
            var bootstrapper = go.GetComponent<EA.Runtime.Bootstrap.Bootstrapper>();
            Assert.IsNotNull(bootstrapper, "Bootstrapper component missing from EA_Bootstrap.");

            yield return null;
        }
    }
}
CS
#endif
CS

echo
echo "== Day0003: Add terminal runner for PlayMode tests =="
cat > "$ROOT/tools/unity_playmode_tests.sh" <<'BASH'
#!/usr/bin/env bash
set -euo pipefail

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

"$UNITY" -batchmode -nographics -quit \
  -projectPath "$PROJECT" \
  -runTests -testPlatform playmode \
  -testResults "$RESULTS" \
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
BASH
chmod +x "$ROOT/tools/unity_playmode_tests.sh"

echo
echo "== Day0003: Add check wrapper =="
cat > "$ROOT/tools/day0003_check.sh" <<'BASH'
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
BASH
chmod +x "$ROOT/tools/day0003_check.sh"

echo
echo "== Day0003: Ignore test artifacts =="
grep -q '^tools/testresults_.*\.xml$' .gitignore 2>/dev/null || cat >> .gitignore <<'EOF'

# Unity Test Framework artifacts
tools/testresults_*.xml
tools/unity_*tests.log
EOF

echo
echo "DONE: Day0003 setup created."
