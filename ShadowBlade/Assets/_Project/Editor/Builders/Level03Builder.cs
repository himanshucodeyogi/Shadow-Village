using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Level 3, Cliffside: climbing. Stepped cliffs with a gunner on top, a ridge under swinging
    /// balls, pillar hops over a gorge, a busy valley, and a zig-zag shaft up to the shrine.
    /// 4 lives, 4 checkpoints. Jumps stay within full jump ≈ 3.3 high / 5 far, double jump
    /// ≈ 5.6 high / 8 far. Main floor top is y = 0.
    /// </summary>
    internal static class Level03Builder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Levels/Level_03.unity";

        public static void Build(Art art, Prefabs prefabs, GameObject levelUi, GameObject touchControls)
        {
            Scene scene = SceneBuilder.NewScene(ScenePath, Color.black);
            var kit = new LevelKit(art, prefabs);

            Cliffs(kit, prefabs);
            Ridge(kit);
            Gorge(kit);
            Valley(kit, prefabs);
            Shaft(kit, prefabs);
            kit.DeathZone(-10f, 280f, -9f);

            PlayerController player = kit.Player(new Vector2(2f, 0.05f));
            SceneBuilder.GameplayRig(art, levelUi, touchControls, player, new Rect(-6f, -7f, 282f, 40f), "level_03", "level_04", lives: 4);
            SceneBuilder.Save(scene);
            Debug.Log($"[Level03Builder] Built with {kit.CoinCount} coins.");
        }

        // 1. A spearman, then two cliff steps up (2.5 each) with spikes and a gunner on top.
        private static void Cliffs(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("WallLeft", -6f, -4f, -6f, 33f, grass: false);
            kit.Block("FloorA", -4f, 40f, -6f, 0f);
            kit.Enemy(prefabs.Spearman, 25f, 0f);

            kit.Block("Cliff1", 40f, 60f, -6f, 2.5f);
            kit.Checkpoint(44f, 2.5f);
            kit.Block("Cliff2", 63f, 85f, -6f, 5f);
            kit.Spikes(70f, 72f, 5f);
            kit.Enemy(prefabs.Gunner, 82f, 5f);

            kit.CoinLine(1f, 20f, 0.6f);
            kit.CoinLine(46f, 58f, 3.1f);
            kit.CoinArc(69f, 73f, 5.6f, 2f, 4);
            kit.CoinLine(74f, 79f, 5.6f);
        }

        // 2. A ridge with two balls swinging across the path; Scroll 1 on a ledge above; Checkpoint 2.
        private static void Ridge(LevelKit kit)
        {
            kit.Block("Ridge", 88f, 122f, -6f, 3f);
            kit.SwingingBall(97f, 8.7f, 0f, amplitude: 45f, period: 3f);
            kit.SwingingBall(105f, 8.7f, 0.5f, amplitude: 45f, period: 3f);
            kit.Block("ScrollLedge", 110f, 114f, 5.4f, 5.8f);
            kit.Scroll("l03_scroll_1", 112f, 6.5f);
            kit.Checkpoint(118f, 3f);

            kit.CoinLine(89f, 93f, 3.6f);
            kit.CoinLine(100f, 102f, 3.6f);
            kit.CoinLine(108f, 116f, 3.6f);
        }

        // 3. Pillar hops over the gorge (4-unit gaps, 1.5 up or down); Gem 1 above the tallest.
        private static void Gorge(LevelKit kit)
        {
            kit.Block("Pillar1", 125f, 128f, -6f, 4f);
            kit.Block("Pillar2", 132f, 135f, -6f, 5.5f);
            kit.Gem("l03_gem_1", 133.5f, 8.2f);
            kit.Block("Pillar3", 139f, 142f, -6f, 4f);
            kit.Block("Pillar4", 146f, 149f, -6f, 2.5f);

            kit.CoinLine(125.5f, 127.5f, 4.6f);
            kit.CoinLine(132.5f, 134.5f, 6.1f);
            kit.CoinLine(139.5f, 141.5f, 4.6f);
            kit.CoinLine(146.5f, 148.5f, 3.1f);
        }

        // 4. A swordsman, Scroll 2 on a ledge, a spearman, two spear traps; Gem 2 in a hidden alcove;
        //    a gunner tower; Checkpoint 3.
        private static void Valley(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("FloorB", 152f, 272f, -6f, 0f);
            kit.Enemy(prefabs.Swordsman, 165f, 0f);
            kit.Block("ScrollLedge2", 172f, 175f, 4.2f, 4.6f);
            kit.Scroll("l03_scroll_2", 173.5f, 5.3f);
            kit.Enemy(prefabs.Spearman, 180f, 0f);
            kit.SpearTrap(190f, 0f, 0f);
            kit.SpearTrap(193f, 0f, 0.6f);
            kit.Checkpoint(200f, 0f);
            kit.Block("Overhang", 205f, 211f, 2.6f, 4.2f);
            kit.SecretArea(205f, 211f, 0f, 2.6f);
            kit.Gem("l03_gem_2", 208f, 0.7f);
            kit.Block("Tower", 218f, 220f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 219f, 2.5f);

            kit.CoinLine(153f, 160f, 0.6f);
            kit.CoinLine(170f, 176f, 0.6f);
            kit.CoinLine(196f, 203f, 0.6f);
            kit.CoinLine(213f, 216f, 0.6f);
            kit.CoinLine(222f, 228f, 0.6f);
        }

        // 5. Zig-zag climb: 2.6–2.8 rises through 1-unit gaps; Scroll 3 behind spikes, Gem 3, the shrine.
        private static void Shaft(LevelKit kit, Prefabs prefabs)
        {
            kit.Checkpoint(226f, 0f);
            kit.Block("ShaftWallLeft", 230f, 232f, 3.2f, 33f, grass: false);
            kit.Block("ShaftWallRight", 270f, 272f, -6f, 33f, grass: false);

            kit.Block("Ascent1", 232f, 250f, 2.2f, 2.6f);
            kit.Block("Ascent2", 251f, 270f, 5f, 5.4f);
            kit.Block("Ascent3", 232f, 250f, 7.8f, 8.2f);
            kit.Enemy(prefabs.Spearman, 243f, 8.2f);
            kit.Spikes(234.4f, 236.4f, 8.2f);
            kit.Scroll("l03_scroll_3", 233.2f, 8.9f);
            kit.Block("Ascent4", 251f, 270f, 10.6f, 11f);
            kit.Gem("l03_gem_3", 268f, 11.7f);
            kit.Block("Summit", 232f, 250f, 13.4f, 13.8f);
            kit.ExitShrine(240f, 13.8f);

            kit.CoinLine(234f, 248f, 0.6f, 2f);
            kit.CoinLine(235f, 247f, 3.2f, 2f);
            kit.CoinLine(254f, 266f, 6f, 3f);
            kit.CoinLine(239f, 247f, 8.8f, 2f);
            kit.CoinLine(254f, 266f, 11.6f, 3f);
        }
    }
}
