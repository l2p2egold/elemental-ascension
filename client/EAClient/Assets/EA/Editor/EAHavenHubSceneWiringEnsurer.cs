#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using EA.Runtime.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class EAHavenHubSceneWiringEnsurer
{
    private const string ScenePath = "Assets/EA/Scenes/HavenHub.unity";

    public static void Ensure()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        bool dirty = false;

        EnsureEventSystem(ref dirty);
        var canvas = EnsureCanvas("EA_HavenHubCanvas", ref dirty);

        var root = EnsureChild(canvas.transform, "EA_HavenHubRoot", ref dirty);
        var nav = EnsureComponent<EASceneNav>(root, ref dirty);

        EnsureTitle(root.transform, "HAVEN HUB (stub)", ref dirty);

        var backBtn = EnsureButton(root.transform, "EA_BackToCharacterSelectButton", "Back to Character Select", new Vector2(0.5f, 0.30f), ref dirty);
        WireButton(backBtn, nav, nameof(EASceneNav.GoCharacterSelect), ref dirty);

        if (dirty)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[EA] EAHavenHubSceneWiringEnsurer: updated HavenHub scene and saved");
        }
        else
        {
            Debug.Log("[EA] EAHavenHubSceneWiringEnsurer: verified HavenHub wiring (no changes)");
        }
    }

    private static void EnsureEventSystem(ref bool dirty)
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
            return;

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
        es.AddComponent<InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
        dirty = true;
    }

    private static Canvas EnsureCanvas(string name, ref bool dirty)
    {
        var existing = GameObject.Find(name);
        if (existing != null)
        {
            var c = existing.GetComponent<Canvas>();
            if (c != null) return c;
        }

        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        go.AddComponent<CanvasScaler>();
        go.AddComponent<GraphicRaycaster>();
        dirty = true;
        return canvas;
    }

    private static GameObject EnsureChild(Transform parent, string name, ref bool dirty)
    {
        var t = parent.Find(name);
        if (t != null) return t.gameObject;

        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        dirty = true;
        return go;
    }

    private static void EnsureTitle(Transform parent, string text, ref bool dirty)
    {
        var t = parent.Find("EA_TitleText");
        GameObject go;

        if (t == null)
        {
            go = new GameObject("EA_TitleText");
            go.transform.SetParent(parent, false);
            dirty = true;
        }
        else go = t.gameObject;

        var rt = EnsureComponent<RectTransform>(go, ref dirty);
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -60f);
        rt.sizeDelta = new Vector2(900f, 80f);

        var uiText = EnsureComponent<Text>(go, ref dirty);
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.fontSize = 32;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.text = text;
    }

    private static Button EnsureButton(Transform parent, string name, string label, Vector2 anchorCenter, ref bool dirty)
    {
        var t = parent.Find(name);
        GameObject go;

        if (t == null)
        {
            go = new GameObject(name);
            go.transform.SetParent(parent, false);
            dirty = true;
        }
        else go = t.gameObject;

        var rt = EnsureComponent<RectTransform>(go, ref dirty);
        rt.anchorMin = anchorCenter;
        rt.anchorMax = anchorCenter;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(520f, 64f);

        var img = EnsureComponent<Image>(go, ref dirty);

        var btn = EnsureComponent<Button>(go, ref dirty);
        btn.targetGraphic = img;

        var labelT = go.transform.Find("Text");
        GameObject labelGo;

        if (labelT == null)
        {
            labelGo = new GameObject("Text");
            labelGo.transform.SetParent(go.transform, false);
            dirty = true;
        }
        else labelGo = labelT.gameObject;

        var lrt = EnsureComponent<RectTransform>(labelGo, ref dirty);
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        var labelText = EnsureComponent<Text>(labelGo, ref dirty);
        labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        labelText.fontSize = 20;
        labelText.alignment = TextAnchor.MiddleCenter;
        labelText.text = label;

        return btn;
    }

    private static void WireButton(Button btn, EASceneNav nav, string methodName, ref bool dirty)
    {
        var onClick = btn.onClick;

        for (int i = 0; i < onClick.GetPersistentEventCount(); i++)
        {
            var target = onClick.GetPersistentTarget(i);
            var m = onClick.GetPersistentMethodName(i);
            if (target == nav && m == methodName)
                return;
        }

        for (int i = onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(onClick, i);

        onClick.RemoveAllListeners();

        if (methodName == nameof(EASceneNav.GoCharacterSelect))
            UnityEventTools.AddPersistentListener(onClick, nav.GoCharacterSelect);

        dirty = true;
    }

    private static T EnsureComponent<T>(GameObject go, ref bool dirty) where T : Component
    {
        var c = go.GetComponent<T>();
        if (c != null) return c;
        dirty = true;
        return go.AddComponent<T>();
    }
}
#endif
