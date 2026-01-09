#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

echo "=== Day0004: Runtime spine setup ==="
echo "ROOT: $ROOT"

if [[ -n "$(git status --porcelain)" ]]; then
  echo "FAIL: working tree not clean. Commit/stash first."
  git status --porcelain
  exit 1
fi

# Paths
RUNTIME_APP="client/EAClient/Assets/EA/Scripts/Runtime/App"
RUNTIME_BOOT="client/EAClient/Assets/EA/Scripts/Runtime/Bootstrap"
TESTS_PM="client/EAClient/Assets/EA/Tests/PlayMode"
RESULTS="tools/testresults_playmode.xml"

mkdir -p "$RUNTIME_APP" "$RUNTIME_BOOT" "$TESTS_PM"

# 1) Minimal structured logger
cat > "$RUNTIME_APP/EALog.cs" <<'CS'
using UnityEngine;

namespace EA.Runtime
{
    public static class EALog
    {
        public static bool Enabled = true;

        public static void Info(string message)
        {
            if (!Enabled) return;
            Debug.Log($"[EA] {message}");
        }

        public static void Warn(string message)
        {
            if (!Enabled) return;
            Debug.LogWarning($"[EA] {message}");
        }

        public static void Error(string message)
        {
            if (!Enabled) return;
            Debug.LogError($"[EA] {message}");
        }
    }
}
CS

# 2) App bootstrap state
cat > "$RUNTIME_APP/EAApp.cs" <<'CS'
using UnityEngine;

namespace EA.Runtime
{
    public static class EAApp
    {
        private static bool _booted;

        public static bool IsBooted => _booted;

        public static void EnsureBooted()
        {
            if (_booted) return;
            _booted = true;

            EALog.Info($"Booted. Unity={Application.unityVersion} Platform={Application.platform} Env={Application.version}");
        }
    }
}
CS

# 3) Persistent root (DontDestroyOnLoad)
cat > "$RUNTIME_APP/EAAppRoot.cs" <<'CS'
using UnityEngine;

namespace EA.Runtime
{
    public sealed class EAAppRoot : MonoBehaviour
    {
        public static EAAppRoot Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            EAApp.EnsureBooted();
        }
    }
}
CS

# 4) Bootstrap -> Login auto-flow (buildIndex 0 -> 1)
cat > "$RUNTIME_BOOT/BootstrapAutoFlow.cs" <<'CS'
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.Runtime.Bootstrap
{
    public sealed class BootstrapAutoFlow : MonoBehaviour
    {
        private bool _started;

        private IEnumerator Start()
        {
            if (_started) yield break;
            _started = true;

            // Give Unity 1 frame to settle after scene load / domain reload.
            yield return null;

            var active = SceneManager.GetActiveScene();
            if (active.buildIndex != 0)
                yield break; // only run in Bootstrap

            if (SceneManager.sceneCountInBuildSettings < 2)
            {
                EA.Runtime.EALog.Error("SceneCountInBuildSettings < 2. Expected Bootstrap at 0 and Login at 1.");
                yield break;
            }

            EA.Runtime.EALog.Info("Auto-flow: Bootstrap (0) -> Login (1)");
            var op = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
            if (op == null)
            {
                EA.Runtime.EALog.Error("LoadSceneAsync(1) returned null.");
                yield break;
            }

            while (!op.isDone)
                yield return null;
        }
    }
}
CS

# 5) Installer: ensure EA_Runtime root + auto-flow exists when Bootstrap scene loads
cat > "$RUNTIME_BOOT/BootstrapAutoFlowInstaller.cs" <<'CS'
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.Runtime.Bootstrap
{
    public static class BootstrapAutoFlowInstaller
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.buildIndex != 0)
                return; // only install for Bootstrap scene

            // Ensure root exists
            var root = Object.FindAnyObjectByType<EA.Runtime.EAAppRoot>();
            GameObject go;

            if (root == null)
            {
                go = new GameObject("EA_Runtime");
                go.AddComponent<EA.Runtime.EAAppRoot>();
            }
            else
            {
                go = root.gameObject;
            }

            // Ensure flow exists
            if (go.GetComponent<BootstrapAutoFlow>() == null)
            {
                go.AddComponent<BootstrapAutoFlow>();
            }
        }
    }
}
CS

# 6) PlayMode test: validates Bootstrap -> Login auto-flow (no dependency on EA.Runtime types)
cat > "$TESTS_PM/SceneFlowSmokeTests.cs" <<'CS'
#if UNITY_INCLUDE_TESTS
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class SceneFlowSmokeTests
{
    [UnityTest]
    public IEnumerator Bootstrap_AutoFlows_To_Login()
    {
        // Start from Bootstrap (buildIndex 0)
        SceneManager.LoadScene(0);

        // Wait until we reach Login (buildIndex 1) or timeout
        var timeoutAt = Time.realtimeSinceStartup + 8f;
        while (Time.realtimeSinceStartup < timeoutAt && SceneManager.GetActiveScene().buildIndex != 1)
            yield return null;

        Assert.AreEqual(
            1,
            SceneManager.GetActiveScene().buildIndex,
            "Expected to auto-flow from Bootstrap (0) to Login (1). Check build settings order and BootstrapAutoFlowInstaller."
        );
    }
}
#endif
CS

echo "OK: Files written."

# 7) Compile (generates .meta for new assets)
tools/unity_compile.sh

# 8) Run existing Day0003 checks (includes PlayMode tests)
tools/day0003_check.sh

# 9) Confirm our new test is present in results
if [[ ! -f "$RESULTS" ]]; then
  echo "FAIL: expected test results at $RESULTS"
  exit 1
fi

if ! grep -q "Bootstrap_AutoFlows_To_Login" "$RESULTS"; then
  echo "FAIL: expected test case Bootstrap_AutoFlows_To_Login in $RESULTS"
  echo "Hint: if UNITY_INCLUDE_TESTS wasn't defined for this run, the test may have been compiled out."
  exit 1
fi

echo "OK: SceneFlowSmokeTests present in test results."

# 10) Commit everything (including metas Unity generated)
git add \
  tools/day0004_setup_runtime_spine.sh \
  client/EAClient/Assets/EA/Scripts/Runtime \
  client/EAClient/Assets/EA/Tests

git commit -m "feat(day0004): runtime root + bootstrap auto-flow + scene flow PlayMode test"

echo "OK: Day0004 committed."
