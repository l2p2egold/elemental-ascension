#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using EA.Scenes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EA.Editor
{
    /// <summary>
    /// Ensures required EA scenes are present in Build Settings so headless runs and tests
    /// can load scenes by name without manual editor configuration.
    /// </summary>
    [InitializeOnLoad]
    public static class EAEnsureScenesInBuild
    {
        static EAEnsureScenesInBuild()
        {
            Ensure();
        }

        private static void Ensure()
        {
            var existing = (EditorBuildSettings.scenes ?? new EditorBuildSettingsScene[0]).ToList();
            var added = new List<string>();
            var changed = false;

            foreach (var sceneName in EAScenes.All)
            {
                var path = $"Assets/EA/Scenes/{sceneName}.unity";

                // Only add if the scene asset actually exists (prevents "missing scene" noise).
                var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
                if (sceneAsset == null)
                    continue;

                if (existing.Any(s => s != null && s.path == path))
                    continue;

                existing.Add(new EditorBuildSettingsScene(path, true));
                added.Add(sceneName);
                changed = true;
            }

            if (changed)
            {
                EditorBuildSettings.scenes = existing.ToArray();
                Debug.Log("[EA] EAEnsureScenesInBuild: updated Build Settings (added: {string.Join(", ", added)})");
            }
            else if (Application.isBatchMode)
            {
                Debug.Log("[EA] EAEnsureScenesInBuild: verified Build Settings (no changes needed)");
            }
        }
    }
}
#endif
