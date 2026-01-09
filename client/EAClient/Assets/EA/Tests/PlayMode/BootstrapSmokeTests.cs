using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class BootstrapSmokeTests
{
    [UnityTest]
    public IEnumerator Bootstrap_Loads_And_Reaches_Expected_State()
    {
        // Day0004 introduced Bootstrap auto-flow, so the correct outcome is:
        // - Immediately Bootstrap, then often (quickly) Login.
        SceneManager.LoadScene("Bootstrap", LoadSceneMode.Single);

        // Give a few frames for Awake/Start and potential auto-flow.
        for (int i = 0; i < 10; i++)
            yield return null;

        var active = SceneManager.GetActiveScene().name;

        Assert.IsTrue(
            active == "Bootstrap" || active == "Login",
            $"Expected active scene Bootstrap or Login after bootstrap init; got '{active}'."
        );
    }
}
