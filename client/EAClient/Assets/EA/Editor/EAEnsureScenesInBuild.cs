#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class EAEnsureScenesInBuild
{
    // Keep this explicit to avoid cross-assembly coupling.
    private static readonly string[] RequiredScenePaths =
    {
        "Assets/EA/Scenes/Bootstrap.unity",
        "Assets/EA/Scenes/Login.unity",
        "Assets/EA/Scenes/CharacterSelect.unity",
        "Assets/EA/Scenes/HavenHub.unity",
    };

    static EAEnsureScenesInBuild()
    {
        // Delay to ensure AssetDatabase is ready in both editor + batchmode.
        EditorApplication.delayCall += Ensure;
    }

    private static void Ensure()
    {
        var existing = (EditorBuildSettings.scenes ?? new EditorBuildSettingsScene[0]).ToList();
        bool changed = false;
        var added = new List<string>();

        foreach (var path in RequiredScenePaths)
        {
            // Only add if the scene asset actually exists (prevents "missing scene" noise).
            var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            if (sceneAsset == null)
                continue;

            if (existing.Any(s => s != null && s.path == path))
                continue;

            existing.Add(new EditorBuildSettingsScene(path, true));
            added.Add(System.IO.Path.GetFileNameWithoutExtension(path));
            changed = true;
        }

        if (changed)
        {
            EditorBuildSettings.scenes = existing.ToArray();
            Debug.Log($"[EA] EAEnsureScenesInBuild: updated Build Settings (added: {string.Join(", ", added)})");
        }
        else if (Application.isBatchMode)
        {
            Debug.Log("[EA] EAEnsureScenesInBuild: verified Build Settings (no changes needed)");
        }
    }
}
#endif
