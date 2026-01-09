using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.Scenes
{
    /// <summary>
    /// Minimal scene router for smoke tests and early runtime flows.
    /// Uses async scene loading and persists across scene loads.
    /// </summary>
    public sealed class EASceneRouter : MonoBehaviour
    {
        private static EASceneRouter _instance;

        public static EASceneRouter Instance
        {
            get
            {
                if (_instance != null) return _instance;

                var existing = Object.FindAnyObjectByType<EASceneRouter>();
                if (existing != null)
                {
                    _instance = existing;
                    return _instance;
                }

                var go = new GameObject("EA_SceneRouter");
                _instance = go.AddComponent<EASceneRouter>();
                return _instance;
            }
        }

        private void Awake()
        {
            if ((_instance != null) && (_instance != this))
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public IEnumerator Execute(EASceneCommand cmd)
        {
            if (string.IsNullOrWhiteSpace(cmd.SceneName))
                yield break;

            var op = SceneManager.LoadSceneAsync(cmd.SceneName, cmd.Mode);
            if (op == null)
                yield break;

            while (!op.isDone)
                yield return null;
        }

        public IEnumerator LoadSingle(string sceneName) => Execute(EASceneCommand.Single(sceneName));
    }
}
