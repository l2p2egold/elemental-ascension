using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.Runtime.Bootstrap
{
    public sealed class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private SceneId firstScene = SceneId.Login;
        private static bool _booted;

        private void Awake()
        {
            if (_booted)
            {
                Destroy(gameObject);
                return;
            }

            _booted = true;
            DontDestroyOnLoad(gameObject);

            // If we're in Bootstrap scene, jump forward.
            var active = SceneManager.GetActiveScene().buildIndex;
            if (active == (int)SceneId.Bootstrap)
            {
                SceneManager.LoadScene((int)firstScene, LoadSceneMode.Single);
            }
        }
    }
}
