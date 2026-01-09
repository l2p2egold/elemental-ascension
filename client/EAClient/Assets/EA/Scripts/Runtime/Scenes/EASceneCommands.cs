using UnityEngine.SceneManagement;

namespace EA.Scenes
{
    /// <summary>
    /// Lightweight command representation for scene transitions.
    /// (Day0005 baseline: keep it minimal; expand later for stacks, additive, payloads, etc.)
    /// </summary>
    public readonly struct EASceneCommand
    {
        public readonly string SceneName;
        public readonly LoadSceneMode Mode;

        public EASceneCommand(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
        {
            SceneName = sceneName;
            Mode = mode;
        }

        public static EASceneCommand Single(string sceneName) => new(sceneName, LoadSceneMode.Single);
        public static EASceneCommand Additive(string sceneName) => new(sceneName, LoadSceneMode.Additive);
    }
}
