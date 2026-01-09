using System;
using System.Collections;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.TestTools;

namespace EA.Tests.PlayMode
{
    public class EACharactersE2EPlayModeTests
    {
        private const string DeviceId = "e2e-dev-1";

        private static string BaseUrl
        {
            get
            {
                var env = Environment.GetEnvironmentVariable("EA_API_URL");
                if (!string.IsNullOrEmpty(env)) return env.TrimEnd('/');
                return "http://127.0.0.1:8081";
            }
        }

        [Serializable]
        private class HealthResponse
        {
            public bool ok;
            public string service;
        }

        [Serializable]
        private class ApiError
        {
            public string code;
            public string message;
        }

        [Serializable]
        private class EACharacter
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
        private class ListCharactersResponse
        {
            public bool ok;
            public EACharacter[] characters;
            public string selectedId;
            public ApiError error;
        }

        [Serializable]
        private class CreateCharacterResponse
        {
            public bool ok;
            public EACharacter character;
            public ApiError error;
        }

        [Serializable]
        private class SelectCharacterResponse
        {
            public bool ok;
            public string selectedId;
            public ApiError error;
        }

        [UnityTest]
        public IEnumerator CharacterApi_E2E_ListCreateSelect_Works()
        {
            // 1) /health
            {
                var req = UnityWebRequest.Get($"{BaseUrl}/health");
                yield return req.SendWebRequest();
                Assert.AreEqual(UnityWebRequest.Result.Success, req.result, req.error);

                var txt = req.downloadHandler.text ?? "";
                var parsed = JsonUtility.FromJson<HealthResponse>(txt);
                Assert.IsNotNull(parsed);
                Assert.IsTrue(parsed.ok, $"Health not ok: {txt}");
            }

            // 2) list initial
            ListCharactersResponse before;
            {
                var req = UnityWebRequest.Get($"{BaseUrl}/v1/characters");
                req.SetRequestHeader("x-ea-device-id", DeviceId);
                yield return req.SendWebRequest();
                Assert.AreEqual(UnityWebRequest.Result.Success, req.result, req.error);

                var txt = req.downloadHandler.text ?? "";
                before = JsonUtility.FromJson<ListCharactersResponse>(txt);
                Assert.IsNotNull(before);
                Assert.IsTrue(before.ok, $"List not ok: {txt}");
            }

            // 3) create new (unique name)
            string newId;
            string newName = $"E2E-{Guid.NewGuid().ToString("N").Substring(0, 6)}";
            {
                var body = $"{{\"name\":\"{newName}\",\"raceId\":\"human\",\"classId\":\"novice\",\"elementId\":\"neutral\"}}";
                var bytes = Encoding.UTF8.GetBytes(body);

                var req = new UnityWebRequest($"{BaseUrl}/v1/characters", "POST");
                req.uploadHandler = new UploadHandlerRaw(bytes);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("content-type", "application/json");
                req.SetRequestHeader("x-ea-device-id", DeviceId);

                yield return req.SendWebRequest();
                Assert.AreEqual(UnityWebRequest.Result.Success, req.result, req.error);

                var txt = req.downloadHandler.text ?? "";
                var created = JsonUtility.FromJson<CreateCharacterResponse>(txt);
                Assert.IsNotNull(created);
                Assert.IsTrue(created.ok, $"Create not ok: {txt}");
                Assert.IsNotNull(created.character);
                Assert.IsFalse(string.IsNullOrEmpty(created.character.id));
                newId = created.character.id;
            }

            // 4) select the newly created
            {
                var req = new UnityWebRequest($"{BaseUrl}/v1/characters/{newId}/select", "POST");
                req.uploadHandler = new UploadHandlerRaw(Array.Empty<byte>());
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("x-ea-device-id", DeviceId);

                yield return req.SendWebRequest();
                Assert.AreEqual(UnityWebRequest.Result.Success, req.result, req.error);

                var txt = req.downloadHandler.text ?? "";
                var sel = JsonUtility.FromJson<SelectCharacterResponse>(txt);
                Assert.IsNotNull(sel);
                Assert.IsTrue(sel.ok, $"Select not ok: {txt}");
                Assert.AreEqual(newId, sel.selectedId);
            }

            // 5) list again and verify selectedId + presence
            {
                var req = UnityWebRequest.Get($"{BaseUrl}/v1/characters");
                req.SetRequestHeader("x-ea-device-id", DeviceId);
                yield return req.SendWebRequest();
                Assert.AreEqual(UnityWebRequest.Result.Success, req.result, req.error);

                var txt = req.downloadHandler.text ?? "";
                var after = JsonUtility.FromJson<ListCharactersResponse>(txt);
                Assert.IsNotNull(after);
                Assert.IsTrue(after.ok, $"List after not ok: {txt}");
                Assert.AreEqual(newId, after.selectedId);

                bool found = false;
                if (after.characters != null)
                {
                    foreach (var c in after.characters)
                    {
                        if (c != null && c.id == newId && c.name == newName)
                        {
                            found = true;
                            break;
                        }
                    }
                }
                Assert.IsTrue(found, "Created character not found in list.");
            }
        }
    }
}
