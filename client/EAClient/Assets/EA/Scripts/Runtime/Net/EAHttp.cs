using UnityEngine;
using UnityEngine.Networking;
using EA.Config;

namespace EA.Net
{
    public static class EAHttp
    {
        public static string BuildUrl(string path)
        {
            var baseUrl = EAConfig.Client.ApiBaseUrlNormalized();

            if (string.IsNullOrEmpty(path))
            {
                return baseUrl;
            }

            if (!path.StartsWith("/"))
            {
                path = "/" + path;
            }

            return baseUrl + path;
        }

        public static UnityWebRequest Get(string path)
        {
            var url = BuildUrl(path);
            var req = UnityWebRequest.Get(url);
            req.timeout = Mathf.Clamp(EAConfig.Client.timeoutSeconds, 1, 120);

            if (EAConfig.Client.verboseNetworkLogging)
            {
                Debug.Log($"[EA] HTTP GET {url}");
            }

            return req;
        }

        public static bool IsSuccess(UnityWebRequest req)
        {
#if UNITY_2020_2_OR_NEWER
            return req.result == UnityWebRequest.Result.Success;
#else
            return !req.isNetworkError && !req.isHttpError;
#endif
        }
    }
}
