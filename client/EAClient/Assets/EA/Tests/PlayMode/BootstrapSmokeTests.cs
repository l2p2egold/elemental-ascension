#if UNITY_INCLUDE_TESTS
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EA.Tests.PlayMode
{
    public class BootstrapSmokeTests
    {
        [UnityTest]
        public IEnumerator BootstrapScene_Loads_And_HasBootstrapper()
        {
            // Load Bootstrap scene by name (file: Assets/EA/Scenes/Bootstrap.unity)
            var op = SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            Assert.IsNotNull(op, "LoadSceneAsync returned null (Bootstrap scene missing from build settings?).");

            while (!op.isDone)
                yield return null;

            // Verify expected bootstrap GameObject exists
            var go = GameObject.Find("EA_Bootstrap");
            Assert.IsNotNull(go, "EA_Bootstrap GameObject not found in Bootstrap scene.");

            // Verify Bootstrapper component exists (namespace used in your runtime code)
            var bootstrapper = go.GetComponent<EA.Runtime.Bootstrap.Bootstrapper>();
            Assert.IsNotNull(bootstrapper, "Bootstrapper component missing from EA_Bootstrap.");

            yield return null;
        }
    }
}

#endif
