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
