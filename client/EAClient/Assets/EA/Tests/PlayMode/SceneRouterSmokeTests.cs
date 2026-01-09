using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using EA.Runtime.Scenes;

public sealed class SceneRouterSmokeTests
{
    [UnityTest]
    public IEnumerator Router_Can_Load_CharacterSelect_And_HavenHub()
    {
        // Start from Login to avoid coupling to Bootstrap auto-flow behavior.
        SceneManager.LoadScene(EAScenes.Login, LoadSceneMode.Single);
        yield return null;

        Assert.AreEqual(EAScenes.Login, SceneManager.GetActiveScene().name);

        yield return EASceneRouter.LoadSingle(EAScenes.CharacterSelect);
        Assert.AreEqual(EAScenes.CharacterSelect, SceneManager.GetActiveScene().name);

        yield return EASceneRouter.LoadSingle(EAScenes.HavenHub);
        Assert.AreEqual(EAScenes.HavenHub, SceneManager.GetActiveScene().name);
    }
}
