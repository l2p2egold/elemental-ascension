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
        private class CreateCharacterRequest
        {
            public string name;
            public string raceId;
            public string classId;
            public string elementId;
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

        [Serializable]
        private class DeleteCharacterResponse
        {
            public bool ok;
            public string deletedId;
            public string selectedId;
            public ApiError error;
        }

        private static string GetEnv(string key, string fallback)
        {
            var v = Environment.GetEnvironmentVariable(key);
            return string.IsNullOrWhiteSpace(v) ? fallback : v.Trim();
        }

        private static string BaseUrl()
        {
            return GetEnv("EA_API_URL", "http://127.0.0.1:8081");
        }

        private static IEnumerator Send(UnityWebRequest req, Action<string> onText)
        {
            req.downloadHandler = new DownloadHandlerBuffer();
            yield return req.SendWebRequest();

            var txt = req.downloadHandler != null ? req.downloadHandler.text : "";
            onText?.Invoke(txt);

            Assert.IsTrue(req.result == UnityWebRequest.Result.Success,
                $"HTTP failed: {req.method} {req.url}\nresult={req.result}\ncode={req.responseCode}\nbody={txt}");
        }

        private static IEnumerator GetJson<T>(string url, string deviceId, Action<T, string> onDone) where T : class
        {
            using (var req = UnityWebRequest.Get(url))
            {
                req.SetRequestHeader("x-ea-device-id", deviceId);
                string txt = null;
                yield return Send(req, t => txt = t);
                var obj = JsonUtility.FromJson<T>(txt);
                onDone(obj, txt);
            }
        }

        private static IEnumerator PostJson<T>(string url, string deviceId, string bodyJson, Action<T, string> onDone) where T : class
        {
            using (var req = new UnityWebRequest(url, "POST"))
            {
                var bytes = Encoding.UTF8.GetBytes(bodyJson);
                req.uploadHandler = new UploadHandlerRaw(bytes);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("content-type", "application/json");
                req.SetRequestHeader("x-ea-device-id", deviceId);

                string txt = null;
                yield return Send(req, t => txt = t);
                var obj = JsonUtility.FromJson<T>(txt);
                onDone(obj, txt);
            }
        }

        private static IEnumerator DeleteJson<T>(string url, string deviceId, Action<T, string> onDone) where T : class
        {
            using (var req = UnityWebRequest.Delete(url))
            {
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("x-ea-device-id", deviceId);

                string txt = null;
                yield return Send(req, t => txt = t);
                var obj = JsonUtility.FromJson<T>(txt);
                onDone(obj, txt);
            }
        }

        [UnityTest]
        public IEnumerator CharacterApi_E2E_List_Create_Select_Delete()
        {
            var baseUrl = BaseUrl().TrimEnd('/');
            var deviceId = "e2e-" + Guid.NewGuid().ToString("N").Substring(0, 8);

            // 1) health
            {
                string txt = null;
                using (var req = UnityWebRequest.Get(baseUrl + "/health"))
                {
                    yield return Send(req, t => txt = t);
                    var h = JsonUtility.FromJson<HealthResponse>(txt);
                    Assert.IsNotNull(h);
                    Assert.IsTrue(h.ok, $"Health not ok: {txt}");
                }
            }

            // 2) list
            ListCharactersResponse list0 = null;
            yield return GetJson<ListCharactersResponse>(baseUrl + "/v1/characters", deviceId, (r, txt) =>
            {
                list0 = r;
                Assert.IsNotNull(r, $"List parse failed: {txt}");
                Assert.IsTrue(r.ok, $"List not ok: {txt}");
            });

            // 3) create
            var newName = "E2E-" + Guid.NewGuid().ToString("N").Substring(0, 6);
            CreateCharacterResponse created = null;
            var createReq = new CreateCharacterRequest { name = newName, raceId = "human", classId = "novice", elementId = "neutral" };
            var createJson = JsonUtility.ToJson(createReq);

            yield return PostJson<CreateCharacterResponse>(baseUrl + "/v1/characters", deviceId, createJson, (r, txt) =>
            {
                created = r;
                Assert.IsNotNull(r, $"Create parse failed: {txt}");
                Assert.IsTrue(r.ok, $"Create not ok: {txt}");
                Assert.IsNotNull(r.character, $"Create missing character: {txt}");
                Assert.IsFalse(string.IsNullOrWhiteSpace(r.character.id), $"Create missing id: {txt}");
            });

            var id = created.character.id;

            // 4) select
            SelectCharacterResponse sel = null;
            yield return PostJson<SelectCharacterResponse>(baseUrl + "/v1/characters/" + id + "/select", deviceId, "{}", (r, txt) =>
            {
                sel = r;
                Assert.IsNotNull(r, $"Select parse failed: {txt}");
                Assert.IsTrue(r.ok, $"Select not ok: {txt}");
                Assert.AreEqual(id, r.selectedId, $"Select mismatch: {txt}");
            });

            // 5) delete
            DeleteCharacterResponse del = null;
            yield return DeleteJson<DeleteCharacterResponse>(baseUrl + "/v1/characters/" + id, deviceId, (r, txt) =>
            {
                del = r;
                Assert.IsNotNull(r, $"Delete parse failed: {txt}");
                Assert.IsTrue(r.ok, $"Delete not ok: {txt}");
                Assert.AreEqual(id, r.deletedId, $"Delete mismatch: {txt}");
            });

            // 6) list after delete -> ensure character is gone
            ListCharactersResponse list1 = null;
            yield return GetJson<ListCharactersResponse>(baseUrl + "/v1/characters", deviceId, (r, txt) =>
            {
                list1 = r;
                Assert.IsNotNull(r, $"List-after parse failed: {txt}");
                Assert.IsTrue(r.ok, $"List-after not ok: {txt}");

                bool found = false;
                if (r.characters != null)
                {
                    foreach (var c in r.characters)
                    {
                        if (c != null && c.id == id) { found = true; break; }
                    }
                }
                Assert.IsFalse(found, "Deleted character still present in list.");
            });
        }
    }
}
