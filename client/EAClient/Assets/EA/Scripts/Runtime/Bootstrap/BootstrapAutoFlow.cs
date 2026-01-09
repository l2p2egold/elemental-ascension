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
