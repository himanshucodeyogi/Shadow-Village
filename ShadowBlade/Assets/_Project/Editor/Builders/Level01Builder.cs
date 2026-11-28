using Game.Core;
using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Level 1 greybox (PRD Sec. 9): six sections that each introduce a mechanic safely and then
    /// test it. Jump sizes are kept inside the measured limits: full jump ≈ 3.3 high / 5 far,
    /// with double jump ≈ 5.6 high / 8+ far. Main floor top is y = 0.
    /// Tuned as the gentle first level: 5 lives, a checkpoint before every hard part, one enemy
    /// of each kind at a time, 3-unit gaps in the chasm and slower spiked balls.
    /// </summary>
    internal static class Level01Builder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Levels/Level_01.unity";

        public static void Build(Art art, Prefabs prefabs, GameObject levelUi, GameObject touchControls)
        {
            Scene scene = SceneBuilder.NewScene(ScenePath, Color.black);
            var kit = new LevelKit(art, prefabs);

            BambooPath(kit);
            SpearGrove(kit, prefabs);
            Watchtower(kit, prefabs);
            SwingingChasm(kit, prefabs);
            ShadowPatrol(kit, prefabs);
            FinalAscent(kit, prefabs);
            kit.DeathZone(-10f, 370f, -9f);

            PlayerController player = kit.Player(new Vector2(2f, 0.05f));
            SceneBuilder.GameplayRig(art, levelUi, touchControls, player, new Rect(-6f, -7f, 370f, 37f), "level_01", "level_02", lives: 5);
            SceneBuilder.Save(scene);
            Debug.Log($"[Level01Builder] Built with {kit.CoinCount} coins.");
        }

        // 1. Move, jump, hold for height, double jump, first death pit.
        private static void BambooPath(LevelKit kit)
        {
            kit.Block("WallLeft", -6f, -4f, -6f, 32f, grass: false);
            kit.Block("FloorA", -4f, 16f, -6f, 0f);
            kit.Block("ShallowPitFloor", 16f, 18f, -6f, -3f);
            kit.Block("FloorB", 18f, 50f, -6f, 0f);
            kit.Block("Step", 24f, 28f, 0f, 2.4f);
            kit.Block("TallWall", 36f, 38f, 0f, 5f);

            kit.Hint(0f, 8f, "Run with A / D or the arrow keys", "Hold the arrow buttons to run");
            kit.Hint(10f, 16f, "Press Space to jump", "Tap the jump button to jump");
            kit.Hint(19.5f, 24f, "Hold Space to jump higher", "Hold the jump button to jump higher");
            kit.Hint(30f, 35.5f, "Press jump again in the air to double jump", "Tap jump again in the air to double jump");
            kit.Hint(44f, 50f, "Pits are deadly - falling costs a life", "Pits are deadly - falling costs a life");

            kit.CoinLine(1f, 14f, 0.6f);
            kit.CoinArc(15.5f, 18.5f, 0.6f, 1.5f, 4);
            kit.CoinLine(19f, 23f, 0.6f);
            kit.CoinLine(24.5f, 27.5f, 3f);
            kit.CoinArc(30f, 35f, 0.6f, 2.5f, 5);
            kit.CoinLine(36.5f, 37.5f, 5.6f);
            kit.CoinLine(40f, 49f, 0.6f);
            kit.CoinArc(49.5f, 53.5f, 0.6f, 1.8f, 5);
        }

        // 2. Shuriken and the first enemy; Scroll 1 above the canopy; Checkpoints 1 and 2.
        private static void SpearGrove(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("FloorC", 53f, 190f, -6f, 0f);
            kit.Checkpoint(56f, 0f);
            kit.Hint(58f, 64f, "Press K to throw a shuriken", "Tap the shuriken button to throw");
            kit.Enemy(prefabs.Spearman, 74f, 0f);
            kit.Spikes(83f, 85f, 0f);
            kit.Block("GrovePlatform", 92f, 104f, 0f, 2f);
            kit.Block("CanopyLedge", 96f, 99f, 6.4f, 6.8f);
            kit.Scroll("l01_scroll_1", 97.5f, 7.5f);

            kit.Hint(107f, 113f, "Blue flames are checkpoints: you return here after a fall", "Blue flames are checkpoints: you return here after a fall");
            kit.Checkpoint(114f, 0f);

            kit.CoinLine(58f, 68f, 0.6f);
            kit.CoinArc(80.5f, 86.5f, 0.6f, 2.2f, 7);
            kit.CoinLine(93f, 103f, 2.6f);
            kit.CoinLine(106f, 112f, 0.6f);
        }

        // 3. Switch-gate, the first Gunner, two spear traps firing together, Gem 1 in a hidden alcove; Checkpoint 3.
        private static void Watchtower(LevelKit kit, Prefabs prefabs)
        {
            kit.Hint(118f, 126f, "Hit the switch with a shuriken (K) to open the gate", "Hit the switch with a shuriken to open the gate");
            kit.SwitchAndGate(128f, 136f, 0f);
            kit.Block("GateRock", 134.5f, 140f, 4.1f, 14f, grass: false);

            kit.Block("Tower", 150f, 152f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 151f, 2.5f);
            kit.Hint(154f, 157f, "Wait for the spears to drop, then run past", "Wait for the spears to drop, then run past");
            kit.SpearTrap(160f, 0f, 0f);
            kit.SpearTrap(164f, 0f, 0f);

            kit.Block("Overhang", 175f, 181f, 2.6f, 4.2f);
            kit.SecretArea(175f, 181f, 0f, 2.6f);
            kit.Gem("l01_gem_1", 178f, 0.7f);
            kit.Checkpoint(185f, 0f);

            kit.CoinLine(118f, 126f, 0.6f);
            kit.CoinLine(140f, 148f, 0.6f);
            kit.CoinLine(158f, 166f, 0.6f);
            kit.CoinLine(168f, 173f, 0.6f);
        }

        // 4. Short hops between stones (3-unit gaps) under two slow spiked balls; Scroll 2 in a
        //    hidden passage; Checkpoint 4 right after the chasm.
        private static void SwingingChasm(LevelKit kit, Prefabs prefabs)
        {
            kit.Hint(186.5f, 190f, "Jump when the spiked ball swings away", "Jump when the spiked ball swings away");
            kit.Block("Stone1", 193f, 197f, -1f, 0f);
            kit.Block("Stone2", 200f, 204f, -0.4f, 0.6f);
            kit.Block("Stone3", 207f, 211f, -0.7f, 0.3f);
            kit.Block("Stone4", 214f, 218f, -0.4f, 0.6f);
            kit.Block("Stone5", 221f, 224f, -1f, 0f);
            kit.SwingingBall(205.5f, 7.5f, 0f, amplitude: 45f, period: 3.2f);
            kit.SwingingBall(219.5f, 7.5f, 0.5f, amplitude: 45f, period: 3.2f);

            kit.Block("FloorD", 227f, 362f, -6f, 0f);
            kit.Checkpoint(229f, 0f);
            kit.Enemy(prefabs.Spearman, 236f, 0f);
            kit.SecretArea(240f, 246f, 0f, 3.5f);
            kit.Scroll("l01_scroll_2", 243f, 0.8f);

            kit.CoinLine(193.5f, 196.5f, 0.6f);
            kit.CoinLine(200.5f, 203.5f, 1.2f);
            kit.CoinLine(207.5f, 210.5f, 0.9f);
            kit.CoinLine(214.5f, 217.5f, 1.2f);
            kit.CoinLine(221.5f, 223.5f, 0.6f);
            kit.CoinLine(231f, 238f, 0.6f);
        }

        // 5. One Shield Swordsman (dash / hit from behind) and a quiet stretch to try the disguise; Checkpoint 5.
        private static void ShadowPatrol(LevelKit kit, Prefabs prefabs)
        {
            kit.Hint(248f, 254f, "Press J to dash-slash - it cuts through shields", "Use the katana dash - it cuts through shields");
            kit.Enemy(prefabs.Swordsman, 262f, 0f);
            kit.Hint(270f, 276f, "Press L to hide as a log. Enemies can't see you, but you can't move", "Disguise as a log: enemies can't see you, but you can't move");
            kit.Block("GemLedge", 284f, 288f, 4.6f, 5f);
            kit.Gem("l01_gem_2", 286f, 5.6f);
            kit.Checkpoint(314f, 0f);

            kit.CoinLine(249f, 258f, 0.6f);
            kit.CoinLine(278f, 290f, 0.6f);
        }

        // 6. Zig-zag climb with one spearman and one slow ball; Scroll 3 behind spikes; Gem 3; the Exit Shrine on top.
        private static void FinalAscent(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("ShaftWallLeft", 318f, 320f, 3.2f, 32f, grass: false);
            kit.Block("ShaftWallRight", 362f, 364f, -6f, 32f, grass: false);
            kit.Hint(320f, 330f, "Climb to the shrine at the top", "Climb to the shrine at the top");

            kit.Block("Ascent1", 320f, 339.5f, 2.6f, 3f);
            kit.Block("Ascent2", 340.5f, 362f, 5.6f, 6f);
            kit.Block("Ascent3", 320f, 339.5f, 8.6f, 9f);
            kit.Enemy(prefabs.Spearman, 331f, 9f);
            kit.Spikes(322.4f, 324.4f, 9f);
            kit.Scroll("l01_scroll_3", 321.2f, 9.7f);
            kit.Block("Ascent4", 340.5f, 362f, 11.6f, 12f);
            kit.Block("Ascent5", 320f, 339.5f, 14.6f, 15f);
            kit.SwingingBall(330f, 20.4f, 0.2f, amplitude: 45f, period: 3.2f);
            kit.Block("Ascent6", 340.5f, 362f, 17.6f, 18f);
            kit.Gem("l01_gem_3", 360.5f, 18.7f);
            kit.Block("Summit", 320f, 339.5f, 20.6f, 21f);
            kit.ExitShrine(327f, 21f);

            kit.CoinLine(324f, 336f, 0.6f, 2f);
            kit.CoinLine(326f, 334f, 3.6f, 2f);
            kit.CoinLine(344f, 358f, 6.6f, 3.5f);
            kit.CoinLine(328f, 336f, 9.6f, 2f);
            kit.CoinLine(344f, 358f, 12.6f, 3.5f);
            kit.CoinLine(324f, 336f, 15.6f, 3f);
            kit.CoinLine(344f, 356f, 18.6f, 3f);
        }
    }
}
