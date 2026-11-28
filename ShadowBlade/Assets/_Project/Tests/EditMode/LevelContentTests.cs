using System.Linq;
using Game.Collectibles;
using Game.Core;
using Game.Enemies;
using Game.LevelObjects;
using Game.Traps;
using Game.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Tests
{
    /// <summary>
    /// The levels match the content plan (PRD Sec. 9, plus Training and Levels 2–5) and the menus
    /// are wired (PRD 6.7).
    /// </summary>
    public class LevelContentTests
    {
        private const string Level01 = "Assets/_Project/Scenes/Levels/Level_01.unity";
        private const string Level05 = "Assets/_Project/Scenes/Levels/Level_05.unity";
        private const string Training = "Assets/_Project/Scenes/Training.unity";
        private const string MainMenu = "Assets/_Project/Scenes/MainMenu.unity";

        private static readonly string[] Levels =
        {
            Level01,
            "Assets/_Project/Scenes/Levels/Level_02.unity",
            "Assets/_Project/Scenes/Levels/Level_03.unity",
            "Assets/_Project/Scenes/Levels/Level_04.unity",
            Level05,
        };

        private static T[] All<T>() where T : Object => Object.FindObjectsByType<T>(FindObjectsInactive.Include);

        private static void Open(string path) => EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        // ---------- Level 1 (the gentle first level) ----------

        [Test]
        public void Level01_HasFiveCheckpoints_AndAnExitShrine()
        {
            Open(Level01);
            Assert.That(All<Checkpoint>().Length, Is.EqualTo(5));
            Assert.That(All<ExitShrine>().Length, Is.EqualTo(1));
        }

        [Test]
        public void Level01_HasAboutOneHundredFiftyCoins()
        {
            Open(Level01);
            Assert.That(All<Collectible>().Count(c => c.Kind == CollectibleKind.Coin), Is.InRange(140, 220));
        }

        [Test]
        public void Level01_HasALightEnemyMix_AndFiveLives()
        {
            Open(Level01);
            MeleeEnemyAI[] melee = All<MeleeEnemyAI>();
            int swordsmen = melee.Count(e => e.GetComponent<EnemyShield>() != null);

            Assert.That(melee.Length - swordsmen, Is.EqualTo(3), "spearmen");
            Assert.That(swordsmen, Is.EqualTo(1), "shield swordsmen");
            Assert.That(All<GunnerAI>().Length, Is.EqualTo(1), "gunners");
            Assert.That(All<LevelManager>().Single().StartingLives, Is.EqualTo(5));
        }

        [Test]
        public void Level01_HasAllFourTrapTypes_AndADeathZone()
        {
            Open(Level01);
            Assert.That(All<SwingingHazard>().Length, Is.GreaterThanOrEqualTo(1), "swinging balls");
            Assert.That(All<SpearTrap>().Length, Is.GreaterThanOrEqualTo(1), "spear traps");
            Assert.That(All<Hazard>().Count(h => h.name == "Spikes"), Is.GreaterThanOrEqualTo(1), "static spikes");
            Assert.That(All<Hazard>().Count(h => h.name == "DeathZone"), Is.EqualTo(1), "death pits");
        }

        [Test]
        public void Level01_SwitchOpensAGate()
        {
            Open(Level01);
            Assert.That(All<ShurikenSwitch>().Length, Is.EqualTo(1));
            Assert.That(All<Gate>().Length, Is.EqualTo(1));
        }

        [Test]
        public void Level01_HasTutorialHints()
        {
            Open(Level01);
            Assert.That(All<TutorialHint>().Length, Is.GreaterThanOrEqualTo(8));
        }

        // ---------- Every level ----------

        [TestCaseSource(nameof(Levels))]
        public void Level_HasThreeScrollsAndGems_WithUniqueIds(string path)
        {
            Open(path);
            foreach (CollectibleKind kind in new[] { CollectibleKind.Scroll, CollectibleKind.Gem })
            {
                Collectible[] items = All<Collectible>().Where(c => c.Kind == kind).ToArray();
                Assert.That(items.Length, Is.EqualTo(3), kind.ToString());
                Assert.That(items.Select(c => c.Id).Distinct().Count(), Is.EqualTo(3), $"{kind} ids must be unique");
                Assert.That(items.All(c => !string.IsNullOrEmpty(c.Id)));
            }
        }

        [TestCaseSource(nameof(Levels))]
        public void Level_HasCheckpoints_AShrine_AndTheGameplayRig(string path)
        {
            Open(path);
            Assert.That(All<Checkpoint>().Length, Is.GreaterThanOrEqualTo(2));
            Assert.That(All<ExitShrine>().Length, Is.EqualTo(1));
            Assert.That(All<LevelManager>().Length, Is.EqualTo(1));
            Assert.That(All<HUDController>().Length, Is.EqualTo(1));
            Assert.That(All<Hazard>().Count(h => h.name == "DeathZone"), Is.EqualTo(1));
        }

        [TestCaseSource(nameof(Levels))]
        public void Level_UnlocksTheNextOne(string path)
        {
            Open(path);
            LevelManager level = All<LevelManager>().Single();
            int index = System.Array.IndexOf(Levels, path);
            string expectedNext = index + 1 < Levels.Length ? $"level_{index + 2:00}" : "";

            Assert.That(level.LevelId, Is.EqualTo($"level_{index + 1:00}"));
            Assert.That(level.NextLevelId, Is.EqualTo(expectedNext));
        }

        // ---------- Level 5 boss ----------

        [Test]
        public void Level05_HasTheBoss_GuardingTheExitGate()
        {
            Open(Level05);
            BossAI[] bosses = All<BossAI>();
            Assert.That(bosses.Length, Is.EqualTo(1));
            Assert.That(bosses[0].MaxHealth, Is.GreaterThan(1));

            ExitShrine shrine = All<ExitShrine>().Single();
            Gate gate = All<Gate>().Single();
            Assert.That(gate.transform.position.x, Is.GreaterThan(bosses[0].transform.position.x));
            Assert.That(shrine.transform.position.x, Is.GreaterThan(gate.transform.position.x), "shrine is behind the gate");
        }

        // ---------- Training ----------

        [Test]
        public void Training_HasUnlimitedLives_HintsAndAShrine_LeadingToLevel01()
        {
            Open(Training);
            LevelManager level = All<LevelManager>().Single();

            Assert.That(level.UnlimitedLives, Is.True);
            Assert.That(level.NextLevelId, Is.EqualTo("level_01"));
            Assert.That(All<TutorialHint>().Length, Is.GreaterThanOrEqualTo(10));
            Assert.That(All<ExitShrine>().Length, Is.EqualTo(1));
            Assert.That(All<Collectible>().Count(c => c.Kind != CollectibleKind.Coin), Is.Zero, "no scrolls or gems in training");
        }

        // ---------- Menus ----------

        [Test]
        public void MainMenu_HasAllScreens()
        {
            Open(MainMenu);
            Assert.That(All<MainMenuController>().Length, Is.EqualTo(1));
            Assert.That(All<LevelSelectScreen>().Length, Is.EqualTo(1));
            Assert.That(All<SettingsPopup>().Length, Is.EqualTo(1));
        }

        [Test]
        public void SceneNames_MapLevelIdsToScenes()
        {
            Assert.That(SceneNames.ForLevel("level_03"), Is.EqualTo(SceneNames.Level03));
            Assert.That(SceneNames.ForLevel("level_06"), Is.EqualTo(SceneNames.Level06));
            Assert.That(SceneNames.ForLevel("training"), Is.EqualTo(SceneNames.Training));
            Assert.That(SceneNames.ForLevel(""), Is.Null);
        }

        // ---------- Hard Level (Level 6) & Progression ----------

        [Test]
        public void Level06_IsHardLevel_WithThreeLives_ScrollsAndGems()
        {
            Open("Assets/_Project/Scenes/Levels/Level_06.unity");
            LevelManager level = All<LevelManager>().Single();

            Assert.That(level.LevelId, Is.EqualTo("level_06"));
            Assert.That(level.StartingLives, Is.EqualTo(3), "hard level starts with tight lives");
            Assert.That(All<Checkpoint>().Length, Is.GreaterThanOrEqualTo(2));
            Assert.That(All<ExitShrine>().Length, Is.EqualTo(1));
            Assert.That(All<HUDController>().Length, Is.EqualTo(1));
            Assert.That(All<Hazard>().Count(h => h.name == "DeathZone"), Is.EqualTo(1));

            foreach (CollectibleKind kind in new[] { CollectibleKind.Scroll, CollectibleKind.Gem })
            {
                Collectible[] items = All<Collectible>().Where(c => c.Kind == kind).ToArray();
                Assert.That(items.Length, Is.EqualTo(3), kind.ToString());
                Assert.That(items.Select(c => c.Id).Distinct().Count(), Is.EqualTo(3), $"{kind} ids must be unique");
                Assert.That(items.All(c => c.Id.StartsWith("l06_")));
            }
        }

        [Test]
        public void SkillProgression_ImprovesWithLevels()
        {
            // Default when no scene active: Tier 1
            Assert.That(Game.Player.Skills.SkillProgressionSystem.GetShurikenAngles(1).Length, Is.EqualTo(1));
            Assert.That(Game.Player.Skills.SkillProgressionSystem.GetShurikenAngles(3).Length, Is.EqualTo(3));
            Assert.That(Game.Player.Skills.SkillProgressionSystem.HasSmokeStun, Is.False); // Tier 1 has no smoke stun

            // Open Level 4 (Tier 4)
            Open("Assets/_Project/Scenes/Levels/Level_04.unity");
            Assert.That(Game.Player.Skills.SkillProgressionSystem.CurrentTier, Is.EqualTo(Game.Player.Skills.SkillTier.Tier4_MasterAssassin));
            Assert.That(Game.Player.Skills.SkillProgressionSystem.GetShurikenCount(null), Is.EqualTo(3));
            Assert.That(Game.Player.Skills.SkillProgressionSystem.HasSmokeStun, Is.True);
            Assert.That(Game.Player.Skills.SkillProgressionSystem.GetDashDistance(null), Is.GreaterThan(4f));
        }

        [Test]
        public void HardMode_SettingsToggle_Works()
        {
            bool initial = Game.Save.SettingsStore.HardMode;
            Game.Save.SettingsStore.HardMode = !initial;
            Assert.That(Game.Save.SettingsStore.HardMode, Is.EqualTo(!initial));
            Game.Save.SettingsStore.HardMode = initial;
        }
    }
}
