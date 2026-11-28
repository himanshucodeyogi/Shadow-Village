using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Level 4, Shadow Fortress: the combat test before the boss. More swordsmen and gunners,
    /// two switch-gates, a spear gauntlet and the swinging chasm. 4 lives, 4 checkpoints.
    /// Jumps stay within full jump ≈ 3.3 high / 5 far, double jump ≈ 5.6 high / 8 far.
    /// Main floor top is y = 0.
    /// </summary>
    internal static class Level04Builder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Levels/Level_04.unity";

        public static void Build(Art art, Prefabs prefabs, GameObject levelUi, GameObject touchControls)
        {
            Scene scene = SceneBuilder.NewScene(ScenePath, Color.black);
            var kit = new LevelKit(art, prefabs);

            OuterWall(kit, prefabs);
            Courtyard(kit, prefabs);
            Chasm(kit);
            InnerKeep(kit, prefabs);
            ThroneHall(kit, prefabs);
            kit.DeathZone(-10f, 310f, -9f);

            PlayerController player = kit.Player(new Vector2(2f, 0.05f));
            SceneBuilder.GameplayRig(art, levelUi, touchControls, player, new Rect(-6f, -7f, 310f, 30f), "level_04", "level_05", lives: 4);
            SceneBuilder.Save(scene);
            Debug.Log($"[Level04Builder] Built with {kit.CoinCount} coins.");
        }

        // 1. Swordsman, spearman and a gunner tower; Scroll 1 on a high ledge.
        private static void OuterWall(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("WallLeft", -6f, -4f, -6f, 24f, grass: false);
            kit.Block("FloorA", -4f, 60f, -6f, 0f);
            kit.Enemy(prefabs.Swordsman, 20f, 0f);
            kit.Enemy(prefabs.Spearman, 32f, 0f);
            kit.Block("Tower", 44f, 46f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 45f, 2.5f);
            kit.Block("ScrollLedge", 50f, 53f, 4.6f, 5f);
            kit.Scroll("l04_scroll_1", 51.5f, 5.7f);

            kit.CoinLine(1f, 14f, 0.6f);
            kit.CoinLine(25f, 29f, 0.6f);
            kit.CoinLine(36f, 42f, 0.6f);
            kit.CoinArc(59.5f, 64.5f, 0.6f, 2f, 5);
        }

        // 2. Gate 1, a row of three spear traps, two swordsmen, spikes, a gunner and Gem 1 in an alcove.
        private static void Courtyard(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("FloorB", 64f, 150f, -6f, 0f);
            kit.Checkpoint(68f, 0f);
            kit.SwitchAndGate(74f, 80f, 0f);
            kit.Block("GateRock1", 78.5f, 84f, 4.1f, 24f, grass: false);

            kit.SpearTrap(88f, 0f, 0f);
            kit.SpearTrap(91f, 0f, 0.4f);
            kit.SpearTrap(94f, 0f, 0.8f);
            kit.Enemy(prefabs.Swordsman, 104f, 0f);
            kit.Enemy(prefabs.Swordsman, 114f, 0f);
            kit.Spikes(120f, 123f, 0f);
            kit.Block("Tower2", 130f, 132f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 131f, 2.5f);
            kit.Block("Overhang", 136f, 142f, 2.6f, 4.2f);
            kit.SecretArea(136f, 142f, 0f, 2.6f);
            kit.Gem("l04_gem_1", 139f, 0.7f);
            kit.Checkpoint(146f, 0f);

            kit.CoinLine(84.5f, 86.5f, 0.6f);
            kit.CoinLine(97f, 101f, 0.6f);
            kit.CoinArc(119f, 124f, 0.6f, 2.2f, 5);
            kit.CoinLine(125f, 128f, 0.6f);
        }

        // 3. Stones with 3-unit gaps under three swinging balls.
        private static void Chasm(LevelKit kit)
        {
            kit.Block("Stone1", 153f, 156f, -1f, 0f);
            kit.Block("Stone2", 159f, 162f, -0.2f, 0.8f);
            kit.Block("Stone3", 165f, 168f, -0.6f, 0.4f);
            kit.Block("Stone4", 171f, 174f, -0.2f, 0.8f);
            kit.SwingingBall(157.5f, 7.5f, 0f, period: 2.8f);
            kit.SwingingBall(163.5f, 7.5f, 0.33f, period: 2.8f);
            kit.SwingingBall(169.5f, 7.5f, 0.66f, period: 2.8f);

            kit.CoinLine(153.5f, 155.5f, 0.6f);
            kit.CoinLine(159.5f, 161.5f, 1.4f);
            kit.CoinLine(165.5f, 167.5f, 1f);
            kit.CoinLine(171.5f, 173.5f, 1.4f);
        }

        // 4. Gate 2, Gem 2 on a ledge, a swordsman and a gunner; Scroll 2 over a spiked platform; Checkpoint 4.
        private static void InnerKeep(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("FloorC", 177f, 302f, -6f, 0f);
            kit.Checkpoint(179f, 0f);
            kit.Enemy(prefabs.Spearman, 186f, 0f);
            kit.SwitchAndGate(192f, 198f, 0f);
            kit.Block("GateRock2", 196.5f, 202f, 4.1f, 24f, grass: false);
            kit.Block("GemLedge", 205f, 208f, 4.6f, 5f);
            kit.Gem("l04_gem_2", 206.5f, 5.7f);
            kit.Enemy(prefabs.Swordsman, 215f, 0f);
            kit.Block("Tower3", 225f, 227f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 226f, 2.5f);
            kit.Checkpoint(232f, 0f);
            kit.Block("SpikedPlatform", 238f, 244f, 0f, 2.5f);
            kit.Spikes(240f, 242f, 2.5f);
            kit.Scroll("l04_scroll_2", 241f, 4.3f);

            kit.CoinLine(178f, 184f, 0.6f);
            kit.CoinLine(203f, 210f, 0.6f);
            kit.CoinLine(218f, 223f, 0.6f);
            kit.CoinLine(234f, 237f, 0.6f);
        }

        // 5. Spearman, swordsman, two spear traps; Scroll 3 in a hidden alcove; Gem 3; the shrine.
        private static void ThroneHall(LevelKit kit, Prefabs prefabs)
        {
            kit.Enemy(prefabs.Spearman, 250f, 0f);
            kit.Enemy(prefabs.Swordsman, 262f, 0f);
            kit.SpearTrap(270f, 0f, 0f);
            kit.SpearTrap(273f, 0f, 0.6f);
            kit.SecretArea(278f, 284f, 0f, 3.5f);
            kit.Scroll("l04_scroll_3", 281f, 0.8f);
            kit.Block("GemLedge3", 288f, 292f, 3.4f, 3.8f);
            kit.Gem("l04_gem_3", 290f, 4.5f);
            kit.ExitShrine(297f, 0f);
            kit.Block("WallRight", 302f, 304f, -6f, 24f, grass: false);

            kit.CoinLine(245f, 248f, 0.6f);
            kit.CoinLine(254f, 259f, 0.6f);
            kit.CoinLine(286f, 294f, 0.6f);
        }
    }
}
