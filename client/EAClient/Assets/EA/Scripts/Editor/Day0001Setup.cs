using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.EditorTools
{
    public static class Day0001Setup
    {
        private static readonly string ScenesDir = "Assets/EA/Scenes";
        private static readonly string[] SceneNames = { "Bootstrap", "Login", "CharacterSelect", "HavenHub" };

        // Run via CLI:
        // Unity -batchmode -projectPath <path> -executeMethod EA.EditorTools.Day0001Setup.Run -quit
        public static void Run()
        {
            EnsureScenesFolder();
            CreateOrUpdateScenes();
            EnsureBootstrapObject();
            SetBuildSettingsOrder();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[EA] Day0001Setup complete.");
        }

        private static void EnsureScenesFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/EA"))
            {
                AssetDatabase.CreateFolder("Assets", "EA");
            }
            if (!AssetDatabase.IsValidFolder(ScenesDir))
            {
                AssetDatabase.CreateFolder("Assets/EA", "Scenes");
            }
        }

        private static void CreateOrUpdateScenes()
        {
            foreach (var name in SceneNames)
            {
                var path = $"{ScenesDir}/{name}.unity";
                if (File.Exists(path))
                    continue;

                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                scene.name = name;
                EditorSceneManager.SaveScene(scene, path);
                Debug.Log($"[EA] Created scene: {path}");
            }
        }

        private static void EnsureBootstrapObject()
        {
            var bootstrapPath = $"{ScenesDir}/Bootstrap.unity";
            var scene = EditorSceneManager.OpenScene(bootstrapPath, OpenSceneMode.Single);

            var go = GameObject.Find("EA_Bootstrap");
            if (go == null)
                go = new GameObject("EA_Bootstrap");

            // Add Bootstrapper component if missing
            var type = System.Type.GetType("EA.Runtime.Bootstrap.Bootstrapper, Assembly-CSharp");
            if (type == null)
            {
                Debug.LogError("[EA] Could not find EA.Runtime.Bootstrap.Bootstrapper. Ensure Bootstrapper.cs compiles.");
            }
            else if (go.GetComponent(type) == null)
            {
                go.AddComponent(type);
                Debug.Log("[EA] Added Bootstrapper component to EA_Bootstrap.");
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void SetBuildSettingsOrder()
        {
            var scenes = SceneNames
                .Select(n => new EditorBuildSettingsScene($"{ScenesDir}/{n}.unity", true))
                .ToArray();

            EditorBuildSettings.scenes = scenes;

            Debug.Log("[EA] Build Settings scenes set in order: " + string.Join(", ", SceneNames));
        }
    }
}
