using UnityEngine;

namespace EA.Config
{
    public static class EAConfig
    {
        private static EAClientConfig _client;

        public static EAClientConfig Client
        {
            get
            {
                if (_client == null)
                {
                    _client = Resources.Load<EAClientConfig>("EAClientConfig");
                    if (_client == null)
                    {
                        _client = ScriptableObject.CreateInstance<EAClientConfig>();
                        Debug.LogWarning("[EA] EAClientConfig not found at Resources/EAClientConfig. Using in-memory defaults.");
                    }
                }

                return _client;
            }
        }
    }
}
