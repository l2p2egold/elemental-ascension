using UnityEngine;

namespace EA.Runtime.Scenes
{
    /// <summary>
    /// Scene navigation entrypoints intended for UI Button OnClick() wiring.
    /// Does not require scene asset edits today; can be added later where needed.
    /// </summary>
    public sealed class EASceneCommands : MonoBehaviour
    {
        public void ToLogin() => EASceneRouter.LoadImmediate(EAScenes.Login);
        public void ToCharacterSelect() => EASceneRouter.LoadImmediate(EAScenes.CharacterSelect);
        public void ToHavenHub() => EASceneRouter.LoadImmediate(EAScenes.HavenHub);
        public void ToBootstrap() => EASceneRouter.LoadImmediate(EAScenes.Bootstrap);
    }
}
