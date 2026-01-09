using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.Runtime.UI
{
    public sealed class EASceneNav : MonoBehaviour
    {
        // Scene names must match the .unity filenames in Build Settings.
        public void GoLogin() => SceneManager.LoadScene("Login");
        public void GoCharacterSelect() => SceneManager.LoadScene("CharacterSelect");
        public void GoHavenHub() => SceneManager.LoadScene("HavenHub");
    }
}
