using Game.Enemies;
using Game.LevelObjects;
using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Game.Editor.Builders.BuildUtil;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Level 5, Shogun's Keep: a short gauntlet, then the boss arena. The Shadow Shogun guards a
    /// gate that only opens when he falls; Scroll 3, Gem 3 and the shrine wait behind it. The
    /// checkpoint before the arena keeps the boss's health if the player dies, so every hit
    /// counts. 5 lives. Main floor top is y = 0.
    /// </summary>
    internal static class Level05Builder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Levels/Level_05.unity";

        public static void Build(Art art, Prefabs prefabs, GameObject levelUi, GameObject touchControls)
        {
            Scene scene = SceneBuilder.NewScene(ScenePath, Color.black);
            var kit = new LevelKit(art, prefabs);

            Gauntlet(kit, prefabs);
            BossArena(kit, prefabs);
            kit.DeathZone(-10f, 175f, -9f);

            PlayerController player = kit.Player(new Vector2(2f, 0.05f));
            SceneBuilder.GameplayRig(art, levelUi, touchControls, player, new Rect(-6f, -7f, 178f, 30f), "level_05", "", lives: 5);
            SceneBuilder.Save(scene);
            Debug.Log($"[Level05Builder] Built with {kit.CoinCount} coins.");
        }

        // 1. One of each enemy, spikes and two spear traps; Scroll 1 and Gem 1 on ledges.
        private static void Gauntlet(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("WallLeft", -6f, -4f, -6f, 24f, grass: false);
            kit.Block("Floor", -4f, 170f, -6f, 0f);
            kit.Enemy(prefabs.Spearman, 20f, 0f);
            kit.Block("ScrollLedge", 27f, 31f, 4.2f, 4.6f);
            kit.Scroll("l05_scroll_1", 29f, 5.3f);
            kit.Block("Tower", 34f, 36f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 35f, 2.5f);
            kit.Enemy(prefabs.Swordsman, 50f, 0f);
            kit.Spikes(60f, 62f, 0f);
            kit.Checkpoint(66f, 0f);
            kit.Block("GemLedge", 72f, 76f, 4.2f, 4.6f);
            kit.Gem("l05_gem_1", 74f, 5.3f);
            kit.SpearTrap(80f, 0f, 0f);
            kit.SpearTrap(83f, 0f, 0.6f);

            kit.CoinLine(1f, 14f, 0.6f);
            kit.CoinLine(24f, 31f, 0.6f);
            kit.CoinLine(40f, 46f, 0.6f);
            kit.CoinArc(59f, 63f, 0.6f, 2f, 4);
            kit.CoinLine(68f, 77f, 0.6f);
        }

        // 2. The arena (x 98–134) with two raised platforms to dodge on, the boss, and the
        //    locked exit gate; Scroll 2 above the arena; Scroll 3, Gem 2/3 and the shrine past the gate.
        private static void BossArena(LevelKit kit, Prefabs prefabs)
        {
            kit.Checkpoint(90f, 0f);
            kit.Hint(91.5f, 97f, "The Shadow Shogun! Shurikens and dash slashes wear down his health",
                "The Shadow Shogun! Shurikens and dash slashes wear down his health");

            kit.Block("ArenaPlatformLeft", 104f, 108f, 2.6f, 3f);
            kit.Block("ArenaPlatformRight", 120f, 124f, 2.6f, 3f);
            kit.Scroll("l05_scroll_2", 114f, 5.4f);

            Gate exit = kit.ScriptedGate(135f, 0f);
            kit.Block("GateRock", 133.5f, 139f, 4.1f, 24f, grass: false);
            GameObject boss = kit.Enemy(prefabs.Boss, 126f, 0f);
            Set(boss.GetComponent<BossAI>(), ("exitGate", exit));

            kit.Hint(141f, 148f, "Victory! The Shogun has fallen. Reach the shrine", "Victory! The Shogun has fallen. Reach the shrine");
            kit.Gem("l05_gem_2", 145f, 0.8f);
            kit.Block("RewardLedge", 150f, 154f, 2.6f, 3f);
            kit.Scroll("l05_scroll_3", 152f, 3.7f);
            kit.Gem("l05_gem_3", 156f, 0.8f);
            kit.ExitShrine(163f, 0f);
            kit.Block("WallRight", 170f, 172f, -6f, 24f, grass: false);

            kit.CoinLine(86f, 96f, 0.6f);
            kit.CoinLine(104.5f, 107.5f, 3.6f);
            kit.CoinLine(120.5f, 123.5f, 3.6f);
            kit.CoinLine(141f, 160f, 0.6f);
        }
    }
}
