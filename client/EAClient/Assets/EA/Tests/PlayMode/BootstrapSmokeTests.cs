using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class BootstrapSmokeTests
{
    [UnityTest]
    public IEnumerator BootstrapScene_Loads_Index0_AndHasBootstrapper()
    {
        // Build Settings order is enforced by tools/verify.sh: Bootstrap is index 0.
        SceneManager.LoadScene(0, LoadSceneMode.Single);
        yield return null;

        var scene = SceneManager.GetActiveScene();
        Assert.IsTrue(
            scene.name == "Bootstrap" || (scene.path != null && scene.path.EndsWith("Bootstrap.unity")),
            $"Expected Bootstrap scene active; got name='{scene.name}' path='{scene.path}'"
        );

        var go = GameObject.Find("EA_Bootstrap");
        Assert.NotNull(go, "Expected GameObject named 'EA_Bootstrap' in the Bootstrap scene.");

        // Validate by component type name to avoid compile-time coupling to runtime assemblies/namespaces.
        var monos = go.GetComponents<MonoBehaviour>();
        bool found = false;
        for (int i = 0; i < monos.Length; i++)
        {
            var mb = monos[i];
            if (mb != null && mb.GetType().Name == "Bootstrapper")
            {
                found = true;
                break;
            }
        }

        Assert.IsTrue(found, "Expected a component named 'Bootstrapper' on 'EA_Bootstrap'.");
    }
}
