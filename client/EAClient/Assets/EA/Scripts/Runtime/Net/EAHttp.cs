using UnityEngine;
using UnityEngine.Networking;
using EA.Config;
using System.Collections.Generic;


namespace EA.Net
{
    public static class EAHttp
    {

    // ---------------------------------------------------------------------
    // Compatibility shim (used by LoginHealthProbe)
    // ---------------------------------------------------------------------

    public static UnityWebRequest CreateGet(string url)
    {
        return CreateGet(url, timeoutSeconds: 10, headers: null);
    }

    public static UnityWebRequest CreateGet(string url, int timeoutSeconds)
    {
        return CreateGet(url, timeoutSeconds, headers: null);
    }

    public static UnityWebRequest CreateGet(string url, int timeoutSeconds, IDictionary<string, string> headers)
    {
        var req = UnityWebRequest.Get(url);

        // Unity timeout is seconds; 0 means "no timeout"
        if (timeoutSeconds > 0)
        {
            req.timeout = timeoutSeconds;
        }

        if (headers != null)
        {
            foreach (var kv in headers)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && kv.Value != null)
                {
                    req.SetRequestHeader(kv.Key, kv.Value);
                }
            }
        }

        return req;
    }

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