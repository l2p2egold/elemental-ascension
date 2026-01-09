using UnityEngine;

namespace EA.Runtime
{
    public sealed class EAAppRoot : MonoBehaviour
    {
        public static EAAppRoot Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            EAApp.EnsureBooted();
        }
    }
}
