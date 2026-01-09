#if UNITY_INCLUDE_TESTS
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class SceneFlowSmokeTests
{
    [UnityTest]
    public IEnumerator Bootstrap_AutoFlows_To_Login()
    {
        // Start from Bootstrap (buildIndex 0)
        SceneManager.LoadScene(0);

        // Wait until we reach Login (buildIndex 1) or timeout
        var timeoutAt = Time.realtimeSinceStartup + 8f;
        while (Time.realtimeSinceStartup < timeoutAt && SceneManager.GetActiveScene().buildIndex != 1)
            yield return null;

        Assert.AreEqual(
            1,
            SceneManager.GetActiveScene().buildIndex,
            "Expected to auto-flow from Bootstrap (0) to Login (1). Check build settings order and BootstrapAutoFlowInstaller."
        );
    }
}
#endif
