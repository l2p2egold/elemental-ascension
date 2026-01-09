using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EA.Config;
using EA.Net;

namespace EA.Runtime.Login
{
    public sealed class LoginHealthProbe : MonoBehaviour
    {
        [Header("UI (optional)")]
        [Tooltip("Assign TextMeshProUGUI/TMP_Text or UnityEngine.UI.Text. If empty, we auto-find by name.")]
        public UnityEngine.Object statusText;

        [Tooltip("Assign a UnityEngine.UI.Button (UGUI). If empty, we auto-find by name.")]
        public UnityEngine.Object continueButton;

        [Header("Behavior")]
        [Min(0.2f)]
        public float pollIntervalSeconds = 1.0f;

        [Tooltip("If true, automatically load nextSceneName as soon as /health is OK.")]
        public bool autoAdvanceWhenHealthy = false;

        [Tooltip("Scene name to load when Continue is pressed (or auto-advance triggers).")]
        public string nextSceneName = "CharacterSelect";

        private bool _healthy;
        private bool _wired;
        private bool _transitioned;
        private Button _uguiButton;

        private void Awake()
        {
            #if UNITY_EDITOR || DEVELOPMENT_BUILD
            try
            {
                var BF = global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic;
                var t = GetType();
            
                string url = null;
                string timeout = null;
            
                var fUrl = t.GetField("_url", BF) ?? t.GetField("url", BF) ?? t.GetField("Url", BF);
                if (fUrl != null)
                {
                    var v = fUrl.GetValue(this);
                    if (v != null) url = v.ToString();
                }
                if (url == null)
                {
                    var pUrl = t.GetProperty("Url", BF) ?? t.GetProperty("url", BF);
                    if (pUrl != null)
                    {
                        var v = pUrl.GetValue(this, null);
                        if (v != null) url = v.ToString();
                    }
                }
            
                var fTo = t.GetField("_timeoutSeconds", BF) ?? t.GetField("timeoutSeconds", BF) ?? t.GetField("TimeoutSeconds", BF);
                if (fTo != null)
                {
                    var v = fTo.GetValue(this);
                    if (v != null) timeout = v.ToString();
                }
                if (timeout == null)
                {
                    var pTo = t.GetProperty("TimeoutSeconds", BF) ?? t.GetProperty("timeoutSeconds", BF);
                    if (pTo != null)
                    {
                        var v = pTo.GetValue(this, null);
                        if (v != null) timeout = v.ToString();
                    }
                }
            
                UnityEngine.Debug.Log($"[EA_DEBUG_DUMP_PROBE] url={url ?? "<null>"} timeout={timeout ?? "<null>"}");
            }
            catch (global::System.Exception e)
            {
                UnityEngine.Debug.Log($"[EA_DEBUG_DUMP_PROBE] failed: {e.GetType().Name}: {e.Message}");
            }
            #endif
TryAutoWireUI();
            WireContinueButton();
            SetContinueInteractable(false);
            SetStatus("Checking server...");
        }

        private void OnEnable()
        {
            StartCoroutine(ProbeLoop());
        }

        private IEnumerator ProbeLoop()
        {
            while (isActiveAndEnabled)
            {
                yield return ProbeOnce();

                if (_healthy && autoAdvanceWhenHealthy && !_transitioned)
                {
                    LoadNextScene();
                    yield break;
                }

                yield return new WaitForSeconds(Mathf.Max(0.2f, pollIntervalSeconds));
            }
        }

        private IEnumerator ProbeOnce()
        {
            var baseUrl = EAConfig.Client.ApiBaseUrlNormalized();
            var url = $"{baseUrl}/health";

            using var req = EAHttp.CreateGet(ResolveHealthUrl(url));
            yield return req.SendWebRequest();

            if (EAHttp.IsSuccess(req))
            {
                if (!_healthy)
                {
                    Debug.Log("[EA] LoginHealthProbe: server ONLINE");
                }

                _healthy = true;
                SetStatus("Server: ONLINE");
                SetContinueInteractable(true);
                yield break;
            }

            _healthy = false;

            var code = req.responseCode;
            var err = req.error ?? "unknown";
            SetStatus($"Server: OFFLINE ({code})");
            SetContinueInteractable(false);

            if (EAConfig.Client.verboseNetworkLogging)
            {
                Debug.LogWarning($"[EA] LoginHealthProbe: health failed code={code} err={err}");
            }
        }

        public void OnContinuePressed()
        {
            if (!_healthy)
            {
                Debug.LogWarning("[EA] LoginHealthProbe: Continue pressed while server OFFLINE (ignored)");
                return;
            }

            LoadNextScene();
        }

        private void LoadNextScene()
        {
            if (_transitioned)
            {
                return;
            }

            _transitioned = true;

            var scene = string.IsNullOrWhiteSpace(nextSceneName) ? "CharacterSelect" : nextSceneName.Trim();
            Debug.Log($"[EA] LoginHealthProbe: loading scene '{scene}'");
            SceneManager.LoadScene(scene, LoadSceneMode.Single);
        }

        private void TryAutoWireUI()
        {
            if (statusText == null)
            {
                statusText = FindFirstByNames("EA_StatusText", "LoginStatusText", "StatusText");
            }

            if (continueButton == null)
            {
                continueButton = FindFirstByNames("EA_ContinueButton", "ContinueButton", "LoginContinueButton", "LoginButton");
            }

            if (continueButton is GameObject go)
            {
                _uguiButton = go.GetComponent<Button>();
            }
            else if (continueButton is Component c)
            {
                _uguiButton = c.GetComponent<Button>();
            }
            else if (continueButton is Button b)
            {
                _uguiButton = b;
            }
        }

        private void WireContinueButton()
        {
            if (_wired)
            {
                return;
            }

            if (_uguiButton != null)
            {
                _uguiButton.onClick.RemoveListener(OnContinuePressed);
                _uguiButton.onClick.AddListener(OnContinuePressed);
                _wired = true;
            }
        }

        private void SetContinueInteractable(bool enabled)
        {
            if (_uguiButton != null)
            {
                _uguiButton.interactable = enabled;
                return;
            }

            try
            {
                if (continueButton == null)
                {
                    return;
                }

                var t = continueButton.GetType();
                var prop = t.GetProperty("interactable", BindingFlags.Public | BindingFlags.Instance);
                if (prop != null && prop.PropertyType == typeof(bool) && prop.CanWrite)
                {
                    prop.SetValue(continueButton, enabled);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[EA] LoginHealthProbe: failed to set continueButton.interactable via reflection: {e.Message}");
            }
        }

        private UnityEngine.Object FindFirstByNames(params string[] names)
        {
            foreach (var n in names)
            {
                if (string.IsNullOrWhiteSpace(n))
                {
                    continue;
                }

                var go = GameObject.Find(n);
                if (go != null)
                {
                    return go;
                }
            }

            return null;
        }

        private void SetStatus(string s)
        {
            if (statusText == null)
            {
                if (EAConfig.Client.verboseNetworkLogging)
                {
                    Debug.Log($"[EA] LoginHealthProbe: {s}");
                }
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

    private static bool __eaHealthCfgLogged;

    private static string ResolveHealthUrl(string current)
    {
        // 1) explicit override via environment variable
        var env = System.Environment.GetEnvironmentVariable("EA_HEALTH_URL");
        var resolved = !string.IsNullOrEmpty(env)
            ? env
            : (!string.IsNullOrEmpty(current) ? current : "http://127.0.0.1:8080/health");

        if (!__eaHealthCfgLogged)
        {
            var envTo = System.Environment.GetEnvironmentVariable("EA_HEALTH_TIMEOUT");
            UnityEngine.Debug.Log($"[EA_HEALTH_PROBE_CFG] url={resolved} env_timeout={envTo ?? "<null>"}");
            __eaHealthCfgLogged = true;
        }
        return resolved;
    }

    private static int ResolveTimeoutSeconds(int current)
    {
        var env = System.Environment.GetEnvironmentVariable("EA_HEALTH_TIMEOUT");
        if (int.TryParse(env, out var v) && v > 0) return v;
        return current > 0 ? current : 2;
    }

    private static float ResolveTimeoutSeconds(float current)
    {
        var env = System.Environment.GetEnvironmentVariable("EA_HEALTH_TIMEOUT");
        if (float.TryParse(env, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) && v > 0f) return v;
        return current > 0f ? current : 2f;
    }

}
}
