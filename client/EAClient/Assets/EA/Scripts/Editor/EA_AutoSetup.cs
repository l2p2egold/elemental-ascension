using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using EA.Runtime.Bootstrap;

namespace EA.Editor
{
    public static class EA_AutoSetup
    {
        private const string ScenesDir = "Assets/EA/Scenes";

        public static void Run()
        {
            Directory.CreateDirectory(ScenesDir);

            CreateSceneWithOptionalBootstrap("Bootstrap", addBootstrapper: true);
            CreateSceneWithOptionalBootstrap("Login", addBootstrapper: false);
            CreateSceneWithOptionalBootstrap("CharacterSelect", addBootstrapper: false);
            CreateSceneWithOptionalBootstrap("HavenHub", addBootstrapper: false);

            // Build Settings order 0..3
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{ScenesDir}/Bootstrap.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/Login.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/CharacterSelect.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/HavenHub.unity", true),
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("EA_AutoSetup complete: scenes created + build settings configured.");
        }

        private static void CreateSceneWithOptionalBootstrap(string sceneName, bool addBootstrapper)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            if (addBootstrapper)
            {
                var go = new GameObject("EA_Bootstrap");
                go.AddComponent<Bootstrapper>();
            }

            // Ensure the scene is saved to Assets/EA/Scenes/<name>.unity
            var path = $"{ScenesDir}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, path);

            // Give the scene a friendly name in the editor
            SceneManager.SetActiveScene(scene);
        }
    }
}
