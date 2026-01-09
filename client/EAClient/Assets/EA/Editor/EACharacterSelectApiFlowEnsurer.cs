#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using EA.Runtime.Characters;

namespace EA.Editor
{
    [InitializeOnLoad]
    public static class EACharacterSelectApiFlowEnsurer
    {
        static EACharacterSelectApiFlowEnsurer()
        {
            EditorApplication.delayCall += Ensure;
        }

        private static void Ensure()
        {
            // Only act when scenes are loaded (batchmode runner opens scenes; this will run then too).
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded) continue;

                // Target only CharacterSelect scene (name-based; safe no-op if absent)
                if (!scene.name.ToLowerInvariant().Contains("character")) continue;

                var root = FindOrCreateRoot(scene, "EACharacterSelectFlow");
                var flow = root.GetComponent<EACharacterSelectFlow>();
                if (flow == null)
                {
                    root.AddComponent<EACharacterSelectFlow>();
                    EditorSceneManager.MarkSceneDirty(scene);
                }
            }

            // Save if anything changed
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.isDirty)
                {
                    EditorSceneManager.SaveScene(scene);
                }
            }
        }

        private static GameObject FindOrCreateRoot(Scene scene, string name)
        {
            foreach (var go in scene.GetRootGameObjects())
            {
                if (go != null && go.name == name) return go;
            }

            var created = new GameObject(name);
            SceneManager.MoveGameObjectToScene(created, scene);
            return created;
        }
    }
}
#endif
