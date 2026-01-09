#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace EA.EditorTools
{
    internal static class EAEnsureScenesInBuild
    {
        [InitializeOnLoadMethod]
        private static void Ensure()
        {
            // Adjust paths only if your scene assets live elsewhere.
            var required = new[]
            {
                "Assets/EA/Scenes/Bootstrap.unity",
                "Assets/EA/Scenes/Login.unity",
                "Assets/EA/Scenes/CharacterSelect.unity",
                "Assets/EA/Scenes/HavenHub.unity",
            };

            var existing = (EditorBuildSettings.scenes ?? new EditorBuildSettingsScene[0]).ToList();
            var changed = false;

            foreach (var path in required)
            {
                // Only add if the scene asset actually exists (prevents "missing scene" noise).
                var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
                if (sceneAsset == null)
                    continue;

                if (existing.Any(s => s != null && s.path == path))
                    continue;

                existing.Add(new EditorBuildSettingsScene(path, true));
                changed = true;
            }

            if (changed)
                EditorBuildSettings.scenes = existing.ToArray();
        }
    }
}
#endif
