#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EA.Runtime.Login;

public static class EALoginSceneWiringEnsurer
{
    private const string LoginScenePath = "Assets/EA/Scenes/Login.unity";

    public static void Ensure()
    {
        var scene = EditorSceneManager.OpenScene(LoginScenePath, OpenSceneMode.Single);

        var dirty = false;

        // 1) Ensure LoginHealthProbe exists
        var probe = Object.FindFirstObjectByType<LoginHealthProbe>();
        if (probe == null)
        {
            var go = new GameObject("EA_LoginHealthProbe");
            probe = go.AddComponent<LoginHealthProbe>();
            dirty = true;
        }

        // 2) Ensure minimal UI scaffold exists (only if not already present by name)
        var statusGo = GameObject.Find("EA_StatusText");
        var buttonGo = GameObject.Find("EA_ContinueButton");

        if (statusGo == null || buttonGo == null)
        {
            EnsureEventSystem(ref dirty);

            var canvas = EnsureCanvas(ref dirty);

            if (statusGo == null)
            {
                statusGo = CreateStatusText(canvas.transform);
                dirty = true;
            }

            if (buttonGo == null)
            {
                buttonGo = CreateContinueButton(canvas.transform);
                dirty = true;
            }

            Debug.Log("[EA] EALoginSceneWiringEnsurer: created minimal Login UI scaffold (EA_StatusText + EA_ContinueButton)");
        }

        // 3) Assign UI references into probe (so runtime does not rely on auto-find)
        if (probe != null)
        {
            if (probe.statusText == null && statusGo != null)
            {
                // Prefer Text component but assigning GO also works with reflection approach.
                var t = statusGo.GetComponent<Text>();
                probe.statusText = (UnityEngine.Object)(t != null ? t : statusGo);
                dirty = true;
            }

            if (probe.continueButton == null && buttonGo != null)
            {
                var b = buttonGo.GetComponent<Button>();
                probe.continueButton = (UnityEngine.Object)(b != null ? b : buttonGo);
                dirty = true;
            }

            if (string.IsNullOrWhiteSpace(probe.nextSceneName))
            {
                probe.nextSceneName = "CharacterSelect";
                dirty = true;
            }
        }

        if (dirty)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[EA] EALoginSceneWiringEnsurer: updated Login scene and saved");
        }
        else
        {
            Debug.Log("[EA] EALoginSceneWiringEnsurer: verified LoginHealthProbe + UI scaffold");
        }
    }

    private static void EnsureEventSystem(ref bool dirty)
    {
        var es = Object.FindFirstObjectByType<EventSystem>();
        if (es != null)
        {
            return;
        }

        var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        // EDITOR-SAFE: removed runtime-only call: Object.DontDestroyOnLoad(esGo); // harmless in editor; removed on scene reload
        dirty = true;
    }

    private static Canvas EnsureCanvas(ref bool dirty)
    {
        var existing = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c != null && c.isRootCanvas);

        if (existing != null)
        {
            // Ensure required components exist
            if (existing.GetComponent<CanvasScaler>() == null)
            {
                existing.gameObject.AddComponent<CanvasScaler>();
                dirty = true;
            }
            if (existing.GetComponent<GraphicRaycaster>() == null)
            {
                existing.gameObject.AddComponent<GraphicRaycaster>();
                dirty = true;
            }
            return existing;
        }

        var go = new GameObject("EA_LoginCanvas");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        go.AddComponent<CanvasScaler>();
        go.AddComponent<GraphicRaycaster>();
        dirty = true;
        return canvas;
    }

    private static GameObject CreateStatusText(Transform parent)
    {
        var go = new GameObject("EA_StatusText");
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -24f);
        rt.sizeDelta = new Vector2(600f, 40f);

        var text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleCenter;
        text.text = "Checking server...";

        return go;
    }

    private static GameObject CreateContinueButton(Transform parent)
    {
        var go = new GameObject("EA_ContinueButton");
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -40f);
        rt.sizeDelta = new Vector2(220f, 56f);

        var image = go.AddComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.9f);

        var button = go.AddComponent<Button>();
        button.interactable = false;

        var labelGo = new GameObject("Text");
        labelGo.transform.SetParent(go.transform, false);

        var lrt = labelGo.AddComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        var label = labelGo.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 18;
        label.alignment = TextAnchor.MiddleCenter;
        label.text = "Continue";

        return go;
    }
}
#endif
