using UnityEngine;

namespace EA.Config
{
    [CreateAssetMenu(fileName = "EAClientConfig", menuName = "EA/Client Config", order = 0)]
    public sealed class EAClientConfig : ScriptableObject
    {
        [Header("Networking")]
        [Tooltip("Base URL for the EA API (no trailing slash). Example: http://127.0.0.1:8080")]
        public string apiBaseUrl = "http://127.0.0.1:8080";

        [Tooltip("Request timeout in seconds.")]
        [Range(1, 120)]
        public int timeoutSeconds = 10;

        [Tooltip("If true, log HTTP activity (dev only).")]
        public bool verboseNetworkLogging = true;

        public string ApiBaseUrlNormalized()
        {
            if (string.IsNullOrWhiteSpace(apiBaseUrl))
            {
                return "http://127.0.0.1:8080";
            }

            return apiBaseUrl.Trim().TrimEnd('/');
        }
    }
}
