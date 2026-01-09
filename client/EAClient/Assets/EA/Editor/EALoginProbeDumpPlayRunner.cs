using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class EALoginProbeDumpPlayRunner
{
    private static double _start;
    private static bool _entered;

    public static void Run()
    {
        try
        {
            EditorSceneManager.OpenScene("Assets/EA/Scenes/Login.unity", OpenSceneMode.Single);

            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.update += Tick;

            _start = EditorApplication.timeSinceStartup;

            // Enter play mode (Unity 2019+)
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
            _entered = true;
            Debug.Log("[EA_PROBE_PLAY] EnteredPlayMode");
        }
        else if (state == PlayModeStateChange.ExitedPlayMode)
        {
            Debug.Log("[EA_PROBE_PLAY] ExitedPlayMode");
            EditorApplication.Exit(0);
        }
    }

    private static void Tick()
    {
        // After ~2 seconds in play mode, exit.
        var now = EditorApplication.timeSinceStartup;
        if (_entered && (now - _start) > 2.0)
        {
            EditorApplication.update -= Tick;
            EditorApplication.ExitPlaymode();
        }
    }
}
