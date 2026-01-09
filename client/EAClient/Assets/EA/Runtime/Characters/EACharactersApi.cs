using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace EA.Characters
{
    [Serializable]
    public sealed class EACharacter
    {
        public string id;
        public string deviceId;
        public string name;
        public string raceId;
        public string classId;
        public string elementId;
        public int level;
        public string createdAt;
    }

    [Serializable]
    public sealed class ListCharactersResponse
    {
        public bool ok;
        public EACharacter[] characters;
        public string selectedId;
    }

    [Serializable]
    public sealed class CreateCharacterRequest
    {
        public string name;
        public string raceId;
        public string classId;
        public string elementId;
    }

    [Serializable]
    public sealed class CreateCharacterResponse
    {
        public bool ok;
        public EACharacter character;
    }

    [Serializable]
    public sealed class SelectCharacterResponse
    {
        public bool ok;
        public string selectedId;
    }

    [Serializable]
    public sealed class ErrorEnvelope
    {
        public bool ok;
        public ErrorBody error;

        [Serializable]
        public sealed class ErrorBody
        {
            public string code;
            public string message;
        }
    }

    public static class EACharactersApi
    {
        // Priority:
        // 1) EA_API_URL (full base, e.g. http://127.0.0.1:8080)
        // 2) EA_HEALTH_URL (e.g. http://127.0.0.1:8080/health) -> base derived
        // 3) default http://127.0.0.1:8080
        private static string ResolveBaseUrl()
        {
            var api = Environment.GetEnvironmentVariable("EA_API_URL");
            if (!string.IsNullOrWhiteSpace(api)) return api.Trim().TrimEnd('/');

            var health = Environment.GetEnvironmentVariable("EA_HEALTH_URL");
            if (!string.IsNullOrWhiteSpace(health))
            {
                var h = health.Trim();
                if (h.EndsWith("/health", StringComparison.OrdinalIgnoreCase))
                    h = h.Substring(0, h.Length - "/health".Length);
                return h.TrimEnd('/');
            }

            return "http://127.0.0.1:8080";
        }

        private static string DeviceId()
        {
            // deterministic per device install; acceptable for dev.
            var id = SystemInfo.deviceUniqueIdentifier;
            if (string.IsNullOrWhiteSpace(id)) id = "unknown-device";
            return id;
        }

        private static UnityWebRequest WithHeaders(UnityWebRequest req)
        {
            req.SetRequestHeader("x-ea-device-id", DeviceId());
            req.SetRequestHeader("accept", "application/json");
            return req;
        }

        public static IEnumerator List(Action<ListCharactersResponse> onOk, Action<string> onErr)
        {
            var url = ResolveBaseUrl() + "/v1/characters";
            using (var req = WithHeaders(UnityWebRequest.Get(url)))
            {
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    onErr?.Invoke($"HTTP error: {req.error}");
                    yield break;
                }

                var txt = req.downloadHandler.text ?? "";
                try
                {
                    var parsed = JsonUtility.FromJson<ListCharactersResponse>(txt);
                    if (parsed != null && parsed.ok)
                    {
                        onOk?.Invoke(parsed);
                        yield break;
                    }

                    var err = JsonUtility.FromJson<ErrorEnvelope>(txt);
                    onErr?.Invoke(err?.error?.message ?? "Unknown API error.");
                }
                catch (Exception e)
                {
                    onErr?.Invoke($"Parse error: {e.Message}");
                }
            }
        }

        public static IEnumerator Create(CreateCharacterRequest body, Action<CreateCharacterResponse> onOk, Action<string> onErr)
        {
            var url = ResolveBaseUrl() + "/v1/characters";
            var json = JsonUtility.ToJson(body);
            var bytes = Encoding.UTF8.GetBytes(json);

            using (var req = new UnityWebRequest(url, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(bytes);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("content-type", "application/json");
                WithHeaders(req);

                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    onErr?.Invoke($"HTTP error: {req.error}");
                    yield break;
                }

                var txt = req.downloadHandler.text ?? "";
                try
                {
                    var parsed = JsonUtility.FromJson<CreateCharacterResponse>(txt);
                    if (parsed != null && parsed.ok)
                    {
                        onOk?.Invoke(parsed);
                        yield break;
                    }

                    var err = JsonUtility.FromJson<ErrorEnvelope>(txt);
                    onErr?.Invoke(err?.error?.message ?? "Unknown API error.");
                }
                catch (Exception e)
                {
                    onErr?.Invoke($"Parse error: {e.Message}");
                }
            }
        }

        public static IEnumerator Select(string characterId, Action<SelectCharacterResponse> onOk, Action<string> onErr)
        {
            var url = ResolveBaseUrl() + "/v1/characters/" + characterId + "/select";
            using (var req = WithHeaders(UnityWebRequest.Post(url, "")))
            {
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    onErr?.Invoke($"HTTP error: {req.error}");
                    yield break;
                }

                var txt = req.downloadHandler.text ?? "";
                try
                {
                    var parsed = JsonUtility.FromJson<SelectCharacterResponse>(txt);
                    if (parsed != null && parsed.ok)
                    {
                        onOk?.Invoke(parsed);
                        yield break;
                    }

                    var err = JsonUtility.FromJson<ErrorEnvelope>(txt);
                    onErr?.Invoke(err?.error?.message ?? "Unknown API error.");
                }
                catch (Exception e)
                {
                    onErr?.Invoke($"Parse error: {e.Message}");
                }
            }
        }
    }
}
