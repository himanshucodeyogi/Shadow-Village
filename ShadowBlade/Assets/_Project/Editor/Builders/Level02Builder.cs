using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Level 2, Misty River: Level 1's mechanics without the hints, a little more of each.
    /// Stepping stones over the river, a gate, an upper route with a gunner, and a final run.
    /// 5 lives, 4 checkpoints. Jumps stay within full jump ≈ 3.3 high / 5 far, double jump
    /// ≈ 5.6 high / 8 far. Main floor top is y = 0.
    /// </summary>
    internal static class Level02Builder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Levels/Level_02.unity";

        public static void Build(Art art, Prefabs prefabs, GameObject levelUi, GameObject touchControls)
        {
            Scene scene = SceneBuilder.NewScene(ScenePath, Color.black);
            var kit = new LevelKit(art, prefabs);

            RiverBank(kit, prefabs);
            SteppingStones(kit, prefabs);
            UpperRoute(kit, prefabs);
            FinalRun(kit, prefabs);
            kit.DeathZone(-10f, 300f, -9f);

            PlayerController player = kit.Player(new Vector2(2f, 0.05f));
            SceneBuilder.GameplayRig(art, levelUi, touchControls, player, new Rect(-6f, -7f, 300f, 30f), "level_02", "level_03", lives: 5);
            SceneBuilder.Save(scene);
            Debug.Log($"[Level02Builder] Built with {kit.CoinCount} coins.");
        }

        // 1. A spearman, a first pit, spikes and a gunner tower; Scroll 1 on a high ledge.
        private static void RiverBank(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("WallLeft", -6f, -4f, -6f, 24f, grass: false);
            kit.Block("FloorA", -4f, 30f, -6f, 0f);
            kit.Enemy(prefabs.Spearman, 22f, 0f);

            kit.Block("FloorB", 34f, 70f, -6f, 0f);
            kit.Spikes(42f, 44f, 0f);
            kit.Block("ScrollLedge", 48f, 51f, 4.4f, 4.8f);
            kit.Scroll("l02_scroll_1", 49.5f, 5.5f);
            kit.Block("Tower", 58f, 60f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 59f, 2.5f);
            kit.Checkpoint(66f, 0f);

            kit.CoinLine(1f, 18f, 0.6f);
            kit.CoinArc(29.5f, 34.5f, 0.6f, 2f, 5);
            kit.CoinLine(35f, 40f, 0.6f);
            kit.CoinArc(41f, 45f, 0.6f, 2f, 4);
            kit.CoinLine(52f, 56f, 0.6f);
        }

        // 2. Three stepping stones over the river under one slow ball, then a swordsman,
        //    Gem 1 in a hidden alcove and a pair of spear traps; Checkpoint 2.
        private static void SteppingStones(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("Stone1", 73f, 77f, -1f, 0.5f);
            kit.Block("Stone2", 80f, 84f, -0.5f, 1.2f);
            kit.Block("Stone3", 87f, 90f, -1f, 0.5f);
            kit.SwingingBall(78.5f, 7.5f, 0f, amplitude: 45f, period: 3f);

            kit.Block("FloorC", 93f, 230f, -6f, 0f);
            kit.Enemy(prefabs.Swordsman, 105f, 0f);
            kit.Block("Overhang", 112f, 118f, 2.6f, 4.2f);
            kit.SecretArea(112f, 118f, 0f, 2.6f);
            kit.Gem("l02_gem_1", 115f, 0.7f);
            kit.SpearTrap(125f, 0f, 0f);
            kit.SpearTrap(129f, 0f, 0.8f);
            kit.Enemy(prefabs.Spearman, 140f, 0f);
            kit.Checkpoint(150f, 0f);

            kit.CoinLine(73.5f, 76.5f, 1.1f);
            kit.CoinLine(80.5f, 83.5f, 1.8f);
            kit.CoinLine(87.5f, 89.5f, 1.1f);
            kit.CoinLine(94f, 100f, 0.6f);
            kit.CoinLine(120f, 123f, 0.6f);
            kit.CoinLine(132f, 136f, 0.6f);
        }

        // 3. Switch-gate, then an upper route of two ledges with Scroll 2 and a gunner on top,
        //    a gunner tower and a swordsman below; Gem 2 on a ledge; Checkpoint 3.
        private static void UpperRoute(LevelKit kit, Prefabs prefabs)
        {
            kit.SwitchAndGate(156f, 162f, 0f);
            kit.Block("GateRock", 160.5f, 166f, 4.1f, 24f, grass: false);

            kit.Block("LowLedge", 170f, 176f, 2.1f, 2.5f);
            kit.Block("HighLedge", 179f, 186f, 4.6f, 5f);
            kit.Scroll("l02_scroll_2", 181f, 5.7f);
            kit.Enemy(prefabs.Gunner, 185f, 5f);

            kit.Block("Tower2", 195f, 197f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 196f, 2.5f);
            kit.Block("GemLedge", 203f, 207f, 4.2f, 4.6f);
            kit.Gem("l02_gem_2", 205f, 5.3f);
            kit.Enemy(prefabs.Swordsman, 212f, 0f);
            kit.Checkpoint(222f, 0f);

            kit.CoinLine(167f, 169f, 0.6f);
            kit.CoinLine(170.5f, 175.5f, 3.1f);
            kit.CoinLine(186f, 193f, 0.6f);
            kit.CoinLine(199f, 209f, 0.6f);
        }

        // 4. A last pit, spikes, a spearman, Scroll 3 over a spike strip, Gem 3, the shrine.
        private static void FinalRun(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("FloorD", 234f, 290f, -6f, 0f);
            kit.Spikes(240f, 242f, 0f);
            kit.Enemy(prefabs.Spearman, 250f, 0f);
            kit.Spikes(261f, 264f, 0f);
            kit.Scroll("l02_scroll_3", 262.5f, 3.2f);
            kit.Block("GemLedge3", 270f, 274f, 4f, 4.4f);
            kit.Gem("l02_gem_3", 272f, 5.1f);
            kit.ExitShrine(284f, 0f);
            kit.Block("WallRight", 290f, 292f, -6f, 24f, grass: false);

            kit.CoinArc(229.5f, 234.5f, 0.6f, 2f, 5);
            kit.CoinArc(239f, 243f, 0.6f, 2f, 4);
            kit.CoinLine(244f, 248f, 0.6f);
            kit.CoinLine(254f, 259f, 0.6f);
            kit.CoinLine(266f, 280f, 0.6f);
        }
    }
}
