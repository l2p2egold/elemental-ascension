using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;
using EA.Net;

namespace EA.Login
{
    public sealed class LoginHealthProbe : MonoBehaviour
    {
        [Header("Behavior")]
        [SerializeField] private bool runOnStart = true;
        [SerializeField] private float initialDelaySeconds = 0.25f;
        [SerializeField] private float retrySeconds = 2.0f;

        [Header("UI (optional)")]
        [Tooltip("Assign any Text component (UnityEngine.UI.Text or TMPro.TMP_Text). Reflection is used to set .text.")]
        [SerializeField] private Component statusText;

        private Coroutine _co;

        private void Start()
        {
            if (runOnStart)
            {
                Begin();
            }
        }

        public void Begin()
        {
            if (_co != null)
            {
                StopCoroutine(_co);
            }

            _co = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            if (initialDelaySeconds > 0f)
            {
                yield return new WaitForSeconds(initialDelaySeconds);
            }

            while (true)
            {
                yield return ProbeOnce();

                if (retrySeconds <= 0f)
                {
                    yield break;
                }

                yield return new WaitForSeconds(retrySeconds);
            }
        }

        private IEnumerator ProbeOnce()
        {
            using var req = EAHttp.Get("/health");
            var url = req.url;

            SetStatus("API: checking…");

            yield return req.SendWebRequest();

            if (EAHttp.IsSuccess(req))
            {
                var body = req.downloadHandler?.text ?? string.Empty;

                // Minimal, robust check: most backends respond with {"ok":true,...}
                var ok = body.IndexOf("\"ok\":true", StringComparison.OrdinalIgnoreCase) >= 0
                      || body.IndexOf("\"ok\" : true", StringComparison.OrdinalIgnoreCase) >= 0;

                var msg = ok ? "API: OK" : "API: 200 (unexpected body)";
                Debug.Log($"[EA] LoginHealthProbe OK {url} => {msg}");
                SetStatus(msg);
            }
            else
            {
                var code = req.responseCode;
                var err = req.error ?? "request failed";
                Debug.LogWarning($"[EA] LoginHealthProbe FAIL {url} => {code} {err}");
                SetStatus($"API: DOWN ({code})");
            }
        }

        private void SetStatus(string s)
        {
            if (statusText == null)
            {
                return;
            }

            try
            {
                var t = statusText.GetType();
                var prop = t.GetProperty("text", BindingFlags.Public | BindingFlags.Instance);
                if (prop != null && prop.PropertyType == typeof(string) && prop.CanWrite)
                {
                    prop.SetValue(statusText, s);
                    return;
                }

                var field = t.GetField("text", BindingFlags.Public | BindingFlags.Instance);
                if (field != null && field.FieldType == typeof(string))
                {
                    field.SetValue(statusText, s);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[EA] LoginHealthProbe: failed to set statusText.text via reflection: {e.Message}");
            }
        }
    }
}
