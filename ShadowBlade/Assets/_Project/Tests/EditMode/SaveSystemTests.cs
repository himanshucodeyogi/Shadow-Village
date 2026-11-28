using System.IO;
using Game.Save;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    /// <summary>PRD 8.13 / Sec. 13 "Save integrity".</summary>
    public class SaveSystemTests
    {
        private string directory;
        private SaveSystem system;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "ShadowBladeSaveTests", Path.GetRandomFileName());
            system = new SaveSystem(directory, "level_01");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }

        [Test]
        public void NoFile_GivesFreshSave_WithFirstLevelUnlocked()
        {
            SaveData data = system.Load();

            Assert.That(data.coins, Is.Zero);
            Assert.That(data.FindLevel("level_01").unlocked, Is.True);
        }

        [Test]
        public void SavedData_LoadsBack()
        {
            SaveData data = system.Load();
            data.coins = 42;
            data.GetOrCreateLevel("level_01").scrollsCollected.Add("l01_scroll_1");
            system.Save(data);

            SaveData loaded = new SaveSystem(directory, "level_01").Load();

            Assert.That(loaded.coins, Is.EqualTo(42));
            Assert.That(loaded.FindLevel("level_01").Stars, Is.EqualTo(1));
        }

        [Test]
        public void CorruptMainFile_FallsBackToBackup()
        {
            SaveData data = system.Load();
            data.coins = 10;
            system.Save(data);
            data.coins = 20;
            system.Save(data);
            File.WriteAllText(system.MainPath, "{ this is not json");

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Ignoring unreadable save"));
            SaveData loaded = system.Load();

            Assert.That(loaded.coins, Is.EqualTo(10), "backup holds the previous save");
        }

        [Test]
        public void BothFilesCorrupt_GivesFreshSave_WithoutThrowing()
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(system.MainPath, "garbage");
            File.WriteAllText(system.BackupPath, "garbage");

            LogAssert.ignoreFailingMessages = true;
            SaveData loaded = system.Load();
            LogAssert.ignoreFailingMessages = false;

            Assert.That(loaded.coins, Is.Zero);
            Assert.That(loaded.FindLevel("level_01").unlocked, Is.True);
        }

        [Test]
        public void SaveFromNewerBuild_IsNotLoaded()
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(system.MainPath, JsonUtility.ToJson(new SaveData { version = SaveData.CurrentVersion + 1, coins = 99 }));

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("newer than this build"));
            SaveData loaded = system.Load();

            Assert.That(loaded.coins, Is.Zero);
        }
    }
}
