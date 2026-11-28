using System.Collections;
using System.IO;
using Game.Core;
using Game.Save;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests
{
    public class BootFlowTests
    {
        private const float TimeoutSeconds = 5f;

        private string saveDirectory;

        [SetUp]
        public void UseTempSave()
        {
            saveDirectory = Path.Combine(Path.GetTempPath(), "ShadowBladeBootTests", Path.GetRandomFileName());
            SaveManager.Instance.UseDirectory(saveDirectory);
        }

        [UnityTearDown]
        public IEnumerator LeaveTheMenu_AndDeleteTempSave()
        {
            // Training has ground blocks around the origin that would get in later tests' way.
            if (SceneManager.GetActiveScene().name != SceneNames.MainMenu)
                yield return SceneManager.LoadSceneAsync(SceneNames.MainMenu);
            if (Directory.Exists(saveDirectory))
                Directory.Delete(saveDirectory, recursive: true);
        }

        [UnityTest]
        public IEnumerator Boot_OnFirstLaunch_StartsTraining()
        {
            yield return BootAndWaitFor(SceneNames.Training);

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(SceneNames.Training));
        }

        [UnityTest]
        public IEnumerator Boot_AfterTraining_LoadsMainMenu_WithManagers()
        {
            SaveManager.Instance.CompleteLevel(SaveManager.TrainingLevelId, SaveManager.FirstLevelId);

            yield return BootAndWaitFor(SceneNames.MainMenu);

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(SceneNames.MainMenu));
            Assert.That(GameManager.Instance, Is.Not.Null);
            Assert.That(SceneLoader.Instance, Is.Not.Null);
        }

        private static IEnumerator BootAndWaitFor(string sceneName)
        {
            SceneManager.LoadScene(SceneNames.Boot);

            // The scene loader fades out, loads asynchronously and fades in, so wait in real time.
            float deadline = Time.realtimeSinceStartup + TimeoutSeconds;
            while (SceneManager.GetActiveScene().name != sceneName && Time.realtimeSinceStartup < deadline)
                yield return null;

            // Let the fade-in finish so the next test's load isn't ignored.
            float settled = Time.realtimeSinceStartup + 0.5f;
            while (Time.realtimeSinceStartup < settled)
                yield return null;
        }
    }
}
