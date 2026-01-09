using System.Collections;
using EA.Scenes;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class SceneRouterSmokeTests
{
    [UnityTest]
    public IEnumerator Router_Can_Load_CharacterSelect_And_HavenHub()
    {
        // Start from a stable scene with no auto-flow.
        SceneManager.LoadScene(EAScenes.Login, LoadSceneMode.Single);
        for (int i = 0; i < 5; i++) yield return null;

        var router = EASceneRouter.Instance;

        yield return router.LoadSingle(EAScenes.CharacterSelect);
        Assert.AreEqual(EAScenes.CharacterSelect, SceneManager.GetActiveScene().name);

        yield return router.LoadSingle(EAScenes.HavenHub);
        Assert.AreEqual(EAScenes.HavenHub, SceneManager.GetActiveScene().name);
    }
}
