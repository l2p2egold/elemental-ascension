using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class EALoginProbeDumpRunner
{
    public static void Run()
    {
        try
        {
            const string scenePath = "Assets/EA/Scenes/Login.unity";
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var probe = FindLoginHealthProbe();
            if (probe == null)
            {
                Debug.LogError("[EA_PROBE_DUMP] LoginHealthProbe not found in Login scene.");
                EditorApplication.Exit(2);
                return;
            }

            var (url, timeout) = ReadUrlTimeout(probe);
            Debug.Log($"[EA_PROBE_DUMP] type={probe.GetType().FullName} url={url ?? "<null>"} timeout={timeout ?? "<null>"}");

            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError($"[EA_PROBE_DUMP] failed: {e}");
            EditorApplication.Exit(1);
        }
    }

    private static MonoBehaviour FindLoginHealthProbe()
    {
        foreach (var mb in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            if (mb == null) continue;
            var t = mb.GetType();
            if (t.Name == "LoginHealthProbe" || (t.FullName != null && t.FullName.EndsWith(".LoginHealthProbe", StringComparison.Ordinal)))
                return mb;
        }
        return null;
    }

    private static (string url, string timeout) ReadUrlTimeout(object probe)
    {
        var t = probe.GetType();
        const BindingFlags BF = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        string url = GetMemberString(t, probe, BF,
            "_url", "url", "Url",
            "_healthUrl", "healthUrl", "HealthUrl",
            "_endpoint", "endpoint", "Endpoint",
            "_probeUrl", "probeUrl", "ProbeUrl");

        string timeout = GetMemberString(t, probe, BF,
            "_timeoutSeconds", "timeoutSeconds", "TimeoutSeconds",
            "_timeout", "timeout", "Timeout",
            "_probeTimeoutSeconds", "probeTimeoutSeconds", "ProbeTimeoutSeconds");

        return (url, timeout);
    }

    private static string GetMemberString(Type t, object o, BindingFlags bf, params string[] names)
    {
        foreach (var n in names)
        {
            var f = t.GetField(n, bf);
            if (f != null)
            {
                var v = f.GetValue(o);
                if (v != null) return v.ToString();
            }

            var p = t.GetProperty(n, bf);
            if (p != null && p.GetIndexParameters().Length == 0)
            {
                try
                {
                    var v = p.GetValue(o, null);
                    if (v != null) return v.ToString();
                }
                catch { }
            }
        }
        return null;
    }
}
