using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace EA.Runtime.Characters
{
    public class EACharacterSelectFlow : MonoBehaviour
    {
        [Header("API")]
        [SerializeField] private string baseUrl = "http://127.0.0.1:8081";
        [SerializeField] private string deviceId = "";

        [Header("Behavior")]
        [SerializeField] private bool autoCreateIfNone = true;
        [SerializeField] private string defaultName = "KozakOne";
        [SerializeField] private string defaultRaceId = "human";
        [SerializeField] private string defaultClassId = "novice";
        [SerializeField] private string defaultElementId = "neutral";

        public EACharacter[] Characters { get; private set; } = Array.Empty<EACharacter>();
        public string SelectedId { get; private set; } = "";
        public EACharacter SelectedCharacter
        {
            get
            {
                if (string.IsNullOrEmpty(SelectedId)) return null;
                for (int i = 0; i < Characters.Length; i++)
                {
                    if (Characters[i] != null && Characters[i].id == SelectedId) return Characters[i];
                }
                return null;
            }
        }

        public event Action OnReady;
        public event Action<string> OnError;
        public event Action OnCharactersUpdated;

        private const string PrefDeviceId = "EA_DEVICE_ID";
        private const string PrefApiUrl = "EA_API_URL";

        private void Awake()
        {
            // Base URL (allow overriding via PlayerPrefs)
            var prefUrl = PlayerPrefs.GetString(PrefApiUrl, "");
            if (!string.IsNullOrEmpty(prefUrl)) baseUrl = prefUrl;

            // Device ID (persisted)
            if (string.IsNullOrEmpty(deviceId))
            {
                deviceId = PlayerPrefs.GetString(PrefDeviceId, "");
                if (string.IsNullOrEmpty(deviceId))
                {
                    deviceId = "dev-" + Guid.NewGuid().ToString("N").Substring(0, 8);
                    PlayerPrefs.SetString(PrefDeviceId, deviceId);
                    PlayerPrefs.Save();
                }
            }
        }

        private void Start()
        {
            StartCoroutine(Bootstrap());
        }

        public void Refresh()
        {
            StartCoroutine(ListCharacters());
        }

        private IEnumerator Bootstrap()
        {
            yield return ListCharacters();

            if (Characters.Length == 0 && autoCreateIfNone)
            {
                yield return CreateDefaultCharacter();
                yield return ListCharacters();
            }

            // Ensure we have a selectedId; if server doesn't set, select first
            if (Characters.Length > 0 && string.IsNullOrEmpty(SelectedId))
            {
                yield return SelectCharacter(Characters[0].id);
                yield return ListCharacters();
            }

            OnReady?.Invoke();
        }

        private IEnumerator ListCharacters()
        {
            var url = $"{TrimEndSlash(baseUrl)}/v1/characters";
            using (var req = UnityWebRequest.Get(url))
            {
                req.SetRequestHeader("x-ea-device-id", deviceId);

                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    Fail($"List failed: {req.error}");
                    yield break;
                }

                var txt = req.downloadHandler.text ?? "";
                var parsed = JsonUtility.FromJson<ListCharactersResponse>(txt);

                if (parsed == null)
                {
                    Fail("List parse failed: null response");
                    yield break;
                }

                if (!parsed.ok)
                {
                    Fail(parsed.error != null ? parsed.error.message : "List failed (unknown error).");
                    yield break;
                }

                Characters = parsed.characters ?? Array.Empty<EACharacter>();
                SelectedId = parsed.selectedId ?? "";
                OnCharactersUpdated?.Invoke();
            }
        }

        private IEnumerator CreateDefaultCharacter()
        {
            var url = $"{TrimEndSlash(baseUrl)}/v1/characters";

            var name = defaultName;
            // Avoid duplicates by suffixing
            name = $"{name}-{Guid.NewGuid().ToString("N").Substring(0, 4)}";

            var body = new CreateCharacterRequest
            {
                name = name,
                raceId = defaultRaceId,
                classId = defaultClassId,
                elementId = defaultElementId
            };

            var json = JsonUtility.ToJson(body);

            using (var req = new UnityWebRequest(url, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("content-type", "application/json");
                req.SetRequestHeader("x-ea-device-id", deviceId);

                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    Fail($"Create failed: {req.error}");
                    yield break;
                }

                var txt = req.downloadHandler.text ?? "";
                var parsed = JsonUtility.FromJson<CreateCharacterResponse>(txt);

                if (parsed == null)
                {
                    Fail("Create parse failed: null response");
                    yield break;
                }

                if (!parsed.ok)
                {
                    Fail(parsed.error != null ? parsed.error.message : "Create failed (unknown error).");
                    yield break;
                }
            }
        }

        public IEnumerator SelectCharacter(string id)
        {
            var url = $"{TrimEndSlash(baseUrl)}/v1/characters/{id}/select";
            using (var req = new UnityWebRequest(url, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(Array.Empty<byte>());
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("x-ea-device-id", deviceId);

                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    Fail($"Select failed: {req.error}");
                    yield break;
                }

                var txt = req.downloadHandler.text ?? "";
                var parsed = JsonUtility.FromJson<SelectCharacterResponse>(txt);

                if (parsed == null)
                {
                    Fail("Select parse failed: null response");
                    yield break;
                }

                if (!parsed.ok)
                {
                    Fail(parsed.error != null ? parsed.error.message : "Select failed (unknown error).");
                    yield break;
                }

                SelectedId = parsed.selectedId ?? "";
                OnCharactersUpdated?.Invoke();
            }
        }

        private void Fail(string message)
        {
            Debug.LogError($"[EACharacterSelectFlow] {message}");
            OnError?.Invoke(message);
        }

        private static string TrimEndSlash(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.EndsWith("/") ? s.Substring(0, s.Length - 1) : s;
        }

        [Serializable]
        public class EACharacter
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
        public class ApiError
        {
            public string code;
            public string message;
        }

        [Serializable]
        public class ListCharactersResponse
        {
            public bool ok;
            public EACharacter[] characters;
            public string selectedId;
            public ApiError error;
        }

        [Serializable]
        public class CreateCharacterRequest
        {
            public string name;
            public string raceId;
            public string classId;
            public string elementId;
        }

        [Serializable]
        public class CreateCharacterResponse
        {
            public bool ok;
            public EACharacter character;
            public ApiError error;
        }

        [Serializable]
        public class SelectCharacterResponse
        {
            public bool ok;
            public string selectedId;
            public ApiError error;
        }
    }
}
