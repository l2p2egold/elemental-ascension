using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class EALoginProbeDumpPlayRunner
{
    private static double _playStart;
    private static bool _enteredPlay;

    public static void Run()
    {
        try
        {
            Debug.Log("[EA_PROBE_PLAY] starting");

            // Open Login scene
            EditorSceneManager.OpenScene("Assets/EA/Scenes/Login.unity", OpenSceneMode.Single);

            // Hook events
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += Tick;

            // Enter play mode
            EditorApplication.EnterPlaymode();
        }
        catch (Exception e)
        {
            Debug.LogError("[EA_PROBE_PLAY] failed: " + e);
            EditorApplication.Exit(1);
        }
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            _enteredPlay = true;
            _playStart = EditorApplication.timeSinceStartup;

            Debug.Log("[EA_PROBE_PLAY] EnteredPlayMode");
            DumpProbeState();
        }
        else if (state == PlayModeStateChange.EnteredEditMode && _enteredPlay)
        {
            // In Unity, leaving play mode transitions to EnteredEditMode (not "ExitedPlayMode").
            Debug.Log("[EA_PROBE_PLAY] EnteredEditMode (after play)");
            Cleanup();
            EditorApplication.Exit(0);
        }
    }

    private static void Tick()
    {
        if (!_enteredPlay)
        {
            return;
        }

        // Let play run briefly so Awake/Start/coroutines can execute.
        var now = EditorApplication.timeSinceStartup;
        if ((now - _playStart) > 2.5)
        {
            // One more dump right before exiting play mode.
            DumpProbeState();

            EditorApplication.update -= Tick;
            EditorApplication.ExitPlaymode();
        }
    }

    private static void DumpProbeState()
    {
        try
        {
            var envUrl = Environment.GetEnvironmentVariable("EA_HEALTH_URL") ?? "<null>";
            var envTo = Environment.GetEnvironmentVariable("EA_HEALTH_TIMEOUT") ?? "<null>";
            Debug.Log($"[EA_PROBE_PLAY_DUMP] env_url={envUrl} env_timeout={envTo}");

            // Type lookup (runtime scripts live in Assembly-CSharp)
            var t = Type.GetType("EA.Runtime.Login.LoginHealthProbe, Assembly-CSharp");
            if (t == null)
            {
                Debug.Log("[EA_PROBE_PLAY_DUMP] type not found: EA.Runtime.Login.LoginHealthProbe");
                return;
            }

            var objs = Resources.FindObjectsOfTypeAll(t);
            Debug.Log($"[EA_PROBE_PLAY_DUMP] found={objs.Length} type={t.FullName}");

            foreach (var o in objs)
            {
                // Try common names, but stay name-agnostic.
                var url = GetMemberString(o, new[] { "_url", "url", "HealthUrl", "healthUrl" });
                var timeout = GetMemberString(o, new[] { "_timeoutSeconds", "timeoutSeconds", "TimeoutSeconds", "timeout" });

                Debug.Log($"[EA_PROBE_PLAY_DUMP] obj={(o != null ? o.name : "<null>")} url={url ?? "<null>"} timeout={timeout ?? "<null>"}");
            }
        }
        catch (Exception e)
        {
            Debug.Log($"[EA_PROBE_PLAY_DUMP] failed: {e.GetType().Name}: {e.Message}");
        }
    }

    private static string GetMemberString(object o, string[] names)
    {
        if (o == null) return null;

        var t = o.GetType();
        const BindingFlags bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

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
                catch
                {
                    // ignore
                }
            }
        }

        return null;
    }

    private static void Cleanup()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        EditorApplication.update -= Tick;
    }
}
