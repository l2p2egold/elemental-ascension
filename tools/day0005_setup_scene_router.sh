#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

echo "=== Day0005: Scene router + flow commands ==="
echo "ROOT: $ROOT"

# Require a clean tree at start (keeps day scripts deterministic).
if [[ -n "$(git status --porcelain)" ]]; then
  echo "FAIL: working tree not clean. Commit/stash first."
  git status --porcelain
  exit 1
fi

# 0) Make PlayMode runner robust: remove -quit if present (prevents missing XML)
if grep -q -- " -quit" tools/unity_playmode_tests.sh; then
  perl -i -pe 's/\s+-quit\b//g' tools/unity_playmode_tests.sh
  echo "OK: removed -quit from tools/unity_playmode_tests.sh"
fi

# 1) Write runtime scene constants + router
mkdir -p client/EAClient/Assets/EA/Scripts/Runtime/Scenes

cat > client/EAClient/Assets/EA/Scripts/Runtime/Scenes/EAScenes.cs <<'CS'
using System;

namespace EA.Runtime.Scenes
{
    /// <summary>
    /// Canonical scene names (must match the .unity filenames in Assets/EA/Scenes).
    /// Keep all scene references centralized here to avoid string drift.
    /// </summary>
    public static class EAScenes
    {
        public const string Bootstrap = "Bootstrap";
        public const string Login = "Login";
        public const string CharacterSelect = "CharacterSelect";
        public const string HavenHub = "HavenHub";

        public static readonly string[] All = { Bootstrap, Login, CharacterSelect, HavenHub };

        public static void ValidateNotEmpty(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
                throw new ArgumentException("sceneName is null/empty", nameof(sceneName));
        }
    }
}
CS

cat > client/EAClient/Assets/EA/Scripts/Runtime/Scenes/EASceneRouter.cs <<'CS'
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.Runtime.Scenes
{
    /// <summary>
    /// Minimal deterministic scene router for CI-safe PlayMode tests and runtime flows.
    /// Uses LoadSceneAsync(Single) and yields until complete.
    /// </summary>
    public static class EASceneRouter
    {
        private static bool _isLoading;
        private static string _target;

        public static bool IsLoading => _isLoading;

        public static string ActiveSceneName => SceneManager.GetActiveScene().name;

        public static IEnumerator LoadSingle(string sceneName, float timeoutSeconds = 15f)
        {
            EAScenes.ValidateNotEmpty(sceneName);

            // Wait if another load is in flight (prevents double-load races in tests).
            while (_isLoading)
                yield return null;

            if (string.Equals(ActiveSceneName, sceneName, StringComparison.Ordinal))
                yield break;

            _isLoading = true;
            _target = sceneName;

            var start = Time.realtimeSinceStartup;
            AsyncOperation op;

            try
            {
                op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                if (op == null)
                    throw new InvalidOperationException($"LoadSceneAsync returned null for scene '{sceneName}'.");

                op.allowSceneActivation = true;

                while (!op.isDone)
                {
                    if (Time.realtimeSinceStartup - start > timeoutSeconds)
                        throw new TimeoutException($"Timed out loading scene '{sceneName}' after {timeoutSeconds:0.0}s.");

                    yield return null;
                }

                // One extra frame for Awake/Start stability in tests
                yield return null;

                if (!string.Equals(ActiveSceneName, sceneName, StringComparison.Ordinal))
                    throw new InvalidOperationException($"Expected active scene '{sceneName}', got '{ActiveSceneName}'.");
            }
            finally
            {
                _isLoading = false;
                _target = string.Empty;
            }
        }

        /// <summary>
        /// Convenience for UI Button hooks (synchronous call).
        /// Use only for early prototypes; prefer LoadSingle in controlled flows.
        /// </summary>
        public static void LoadImmediate(string sceneName)
        {
            EAScenes.ValidateNotEmpty(sceneName);
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}
CS

cat > client/EAClient/Assets/EA/Scripts/Runtime/Scenes/EASceneCommands.cs <<'CS'
using UnityEngine;

namespace EA.Runtime.Scenes
{
    /// <summary>
    /// Scene navigation entrypoints intended for UI Button OnClick() wiring.
    /// Does not require scene asset edits today; can be added later where needed.
    /// </summary>
    public sealed class EASceneCommands : MonoBehaviour
    {
        public void ToLogin() => EASceneRouter.LoadImmediate(EAScenes.Login);
        public void ToCharacterSelect() => EASceneRouter.LoadImmediate(EAScenes.CharacterSelect);
        public void ToHavenHub() => EASceneRouter.LoadImmediate(EAScenes.HavenHub);
        public void ToBootstrap() => EASceneRouter.LoadImmediate(EAScenes.Bootstrap);
    }
}
CS

# 2) Add PlayMode test that validates router-driven transitions
mkdir -p client/EAClient/Assets/EA/Tests/PlayMode

cat > client/EAClient/Assets/EA/Tests/PlayMode/SceneRouterSmokeTests.cs <<'CS'
using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using EA.Runtime.Scenes;

public sealed class SceneRouterSmokeTests
{
    [UnityTest]
    public IEnumerator Router_Can_Load_CharacterSelect_And_HavenHub()
    {
        // Start from Login to avoid coupling to Bootstrap auto-flow behavior.
        SceneManager.LoadScene(EAScenes.Login, LoadSceneMode.Single);
        yield return null;

        Assert.AreEqual(EAScenes.Login, SceneManager.GetActiveScene().name);

        yield return EASceneRouter.LoadSingle(EAScenes.CharacterSelect);
        Assert.AreEqual(EAScenes.CharacterSelect, SceneManager.GetActiveScene().name);

        yield return EASceneRouter.LoadSingle(EAScenes.HavenHub);
        Assert.AreEqual(EAScenes.HavenHub, SceneManager.GetActiveScene().name);
    }
}
CS

echo "OK: Files written."

# 3) Compile (Unity closed)
tools/unity_compile.sh

# 4) Run checks (includes PlayMode tests)
tools/day0003_check.sh

# 5) Confirm our new test is present in Day0003 results file
RESULTS="$ROOT/tools/testresults_playmode.xml"
if [[ ! -f "$RESULTS" ]]; then
  echo "FAIL: expected test results at $RESULTS"
  exit 1
fi

if ! grep -q "Router_Can_Load_CharacterSelect_And_HavenHub" "$RESULTS"; then
  echo "FAIL: expected test case Router_Can_Load_CharacterSelect_And_HavenHub in $RESULTS"
  echo "Hint: if tests were compiled out, verify EA.PlayModeTests.asmdef includePlatforms has PlayMode and no excludes."
  exit 1
fi

echo "OK: SceneRouterSmokeTests present in test results."

# 6) Commit (including metas Unity generated)
git add \
  tools/unity_playmode_tests.sh \
  client/EAClient/Assets/EA/Scripts/Runtime/Scenes \
  client/EAClient/Assets/EA/Tests/PlayMode/SceneRouterSmokeTests.cs

git commit -m "feat(day0005): scene router + scene constants + router PlayMode smoke test"

echo "OK: Day0005 committed."
