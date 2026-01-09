#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using EA.Login;

internal static class EALoginSceneWiringEnsurer
{
    private const string LoginScenePath = "Assets/EA/Scenes/Login.unity";

    [MenuItem("EA/Ensure Login Scene Wiring")]
    private static void EnsureMenu()
    {
        Ensure();
    }

    public static void Ensure()
    {
        var scene = EditorSceneManager.OpenScene(LoginScenePath, OpenSceneMode.Single);

        var existing = Object.FindFirstObjectByType<LoginHealthProbe>();
        if (existing != null)
        {
            Debug.Log("[EA] EALoginSceneWiringEnsurer: verified LoginHealthProbe exists");
            return;
        }

        var go = new GameObject("EA_LoginHealthProbe");
        go.AddComponent<LoginHealthProbe>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[EA] EALoginSceneWiringEnsurer: added EA_LoginHealthProbe + LoginHealthProbe and saved scene");
    }
}
#endif
