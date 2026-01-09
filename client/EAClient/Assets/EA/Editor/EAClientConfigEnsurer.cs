#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using EA.Config;

internal static class EAClientConfigEnsurer
{
    private const string AssetPath = "Assets/EA/Resources/EAClientConfig.asset";

    [MenuItem("EA/Ensure Client Config Asset")]
    private static void EnsureMenu()
    {
        Ensure();
    }

    public static void Ensure()
    {
        EnsureFolder("Assets/EA");
        EnsureFolder("Assets/EA/Resources");

        var cfg = AssetDatabase.LoadAssetAtPath<EAClientConfig>(AssetPath);
        if (cfg == null)
        {
            cfg = ScriptableObject.CreateInstance<EAClientConfig>();
            cfg.apiBaseUrl = "http://127.0.0.1:8080";
            cfg.timeoutSeconds = 10;
            cfg.verboseNetworkLogging = true;

            AssetDatabase.CreateAsset(cfg, AssetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[EA] EAClientConfigEnsurer: created {AssetPath}");
        }
        else
        {
            Debug.Log($"[EA] EAClientConfigEnsurer: verified {AssetPath}");
        }
    }

    private static void EnsureFolder(string assetPath)
    {
        if (AssetDatabase.IsValidFolder(assetPath))
        {
            return;
        }

        var parent = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
        var name = Path.GetFileName(assetPath);

        if (string.IsNullOrEmpty(parent))
        {
            return;
        }

        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
#endif
