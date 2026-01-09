#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class EAEnsureScenesInBuildRunner
{
    // Unity will call this via: -executeMethod EAEnsureScenesInBuildRunner.Run
    public static void Run()
    {
        Debug.Log("[EA] EAEnsureScenesInBuildRunner: starting");

        // Ensure config + scene wiring are present (idempotent)
        EAClientConfigEnsurer.Ensure();
        EALoginSceneWiringEnsurer.Ensure();
        EACharacterSelectSceneWiringEnsurer.Ensure();
        EAHavenHubSceneWiringEnsurer.Ensure();
        // We avoid hard-coding namespaces by using reflection.
        var t = AppDomain.CurrentDomain
            .GetAssemblies()
            .Select(a => a.GetType("EAEnsureScenesInBuild", throwOnError: false))
            .FirstOrDefault(x => x != null);

        if (t == null)
        {
            // fallback: search by short name in case it has a namespace
            t = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a =>
                {
                    try { return a.GetTypes(); }
                    catch { return Array.Empty<Type>(); }
                })
                .FirstOrDefault(x => x != null && x.Name == "EAEnsureScenesInBuild");
        }

        if (t == null)
            throw new Exception("EAEnsureScenesInBuild type not found. Check file/class name.");

        var m = t.GetMethod("Ensure", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        if (m == null)
            throw new Exception("EAEnsureScenesInBuild.Ensure() not found. Add a static Ensure() method.");

        m.Invoke(null, null);

        Debug.Log("[EA] EAEnsureScenesInBuildRunner: done");
    }
}
#endif
