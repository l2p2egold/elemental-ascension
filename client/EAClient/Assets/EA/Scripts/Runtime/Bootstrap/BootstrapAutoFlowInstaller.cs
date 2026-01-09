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
