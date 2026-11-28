using Game.Player;
using Game.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Editor.Builders
{
    /// <summary>
    /// The Training dojo: runs on the first launch after install (see BootLoader) and from the
    /// Training button on the title screen. One station per control, each with a hint; lives are
    /// unlimited and checkpoints are close together, so nothing here can end the run. Finishing
    /// it leads straight into Level 1. Main floor top is y = 0.
    /// </summary>
    internal static class TrainingBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Training.unity";

        public static void Build(Art art, Prefabs prefabs, GameObject levelUi, GameObject touchControls)
        {
            Scene scene = SceneBuilder.NewScene(ScenePath, Color.black);
            var kit = new LevelKit(art, prefabs);

            Movement(kit);
            Combat(kit, prefabs);
            Traps(kit);
            kit.DeathZone(-10f, 220f, -9f);

            PlayerController player = kit.Player(new Vector2(2f, 0.05f));
            SceneBuilder.GameplayRig(art, levelUi, touchControls, player, new Rect(-6f, -7f, 220f, 25f),
                SaveManager.TrainingLevelId, SaveManager.FirstLevelId, lives: 1, unlimitedLives: true);
            SceneBuilder.Save(scene);
            Debug.Log($"[TrainingBuilder] Built with {kit.CoinCount} coins.");
        }

        // Run, jump, hold for height, double jump, a pit.
        private static void Movement(LevelKit kit)
        {
            kit.Block("WallLeft", -6f, -4f, -6f, 18f, grass: false);
            kit.Block("FloorA", -4f, 48f, -6f, 0f);
            kit.Block("Step", 16f, 19f, 0f, 1.2f);
            kit.Block("HighStep", 27f, 30f, 0f, 2.6f);
            kit.Block("TallWall", 39f, 41f, 0f, 4.6f);

            kit.Hint(-4f, 9f, "Training: run with A / D or the arrow keys", "Training: drag the joystick to run");
            kit.Hint(10.5f, 15.5f, "Press Space to jump onto the step", "Tap the jump button to jump onto the step");
            kit.Hint(20f, 26f, "Hold Space for a higher jump", "Hold the jump button for a higher jump");
            kit.Hint(31.5f, 38f, "Jump, then press jump again in the air: double jump!", "Jump, then tap jump again in the air: double jump!");
            kit.Hint(42.5f, 47.5f, "Jump over the pit. In training you have unlimited lives", "Jump over the pit. In training you have unlimited lives");
            kit.Checkpoint(44f, 0f);

            kit.CoinLine(2f, 14f, 0.6f);
            kit.CoinLine(16.5f, 18.5f, 1.8f);
            kit.CoinLine(27.5f, 29.5f, 3.2f);
            kit.CoinLine(39.5f, 40.5f, 5.2f);
            kit.CoinArc(47.5f, 52.5f, 0.6f, 1.8f, 5);
        }

        // Shuriken, switch + gate, dash through a shield, gunner and disguise.
        private static void Combat(LevelKit kit, Prefabs prefabs)
        {
            kit.Block("FloorB", 52f, 214f, -6f, 0f);
            kit.Hint(53f, 62f, "Press K to throw a shuriken at the enemy", "Tap the shuriken button to throw at the enemy");
            kit.Enemy(prefabs.Spearman, 70f, 0f);

            kit.Checkpoint(76f, 0f);
            kit.Hint(78f, 84f, "Hit the switch with a shuriken to open the gate", "Hit the switch with a shuriken to open the gate");
            kit.SwitchAndGate(86f, 92f, 0f);
            kit.Block("GateRock", 90.5f, 96f, 4.1f, 18f, grass: false);

            kit.Checkpoint(99f, 0f);
            kit.Hint(100f, 106f, "Shields block shurikens. Press J to dash-slash through them", "Shields block shurikens. Use the katana dash to cut through");
            kit.Enemy(prefabs.Swordsman, 114f, 0f);

            kit.Checkpoint(121f, 0f);
            kit.Hint(122f, 127f, "Press L to hide as a log: enemies lose sight of you", "Disguise as a log: enemies lose sight of you");
            kit.Hint(129f, 134f, "Jump and throw a shuriken to beat the gunner", "Jump and throw a shuriken to beat the gunner");
            kit.Block("Tower", 138f, 140f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 139f, 2.5f);

            kit.CoinLine(54f, 62f, 0.6f);
            kit.CoinLine(78f, 84f, 0.6f);
            kit.CoinLine(100f, 106f, 0.6f);
            kit.CoinLine(122f, 132f, 0.6f);
        }

        // Spikes, a spear trap, a swinging ball, then the shrine.
        private static void Traps(LevelKit kit)
        {
            kit.Checkpoint(146f, 0f);
            kit.Hint(147f, 152f, "Spikes are deadly: jump over them", "Spikes are deadly: jump over them");
            kit.Spikes(155f, 157f, 0f);
            kit.Hint(159f, 163f, "Wait until the spear drops back down", "Wait until the spear drops back down");
            kit.SpearTrap(166f, 0f, 0f);
            kit.Checkpoint(170f, 0f);
            kit.Hint(171f, 176f, "Time your run under the swinging ball", "Time your run under the swinging ball");
            kit.SwingingBall(181f, 5.6f, 0f, amplitude: 45f, period: 3.2f);

            kit.Hint(190f, 198f, "Well done! Reach the shrine to finish training", "Well done! Reach the shrine to finish training");
            kit.ExitShrine(204f, 0f);
            kit.Block("WallRight", 214f, 216f, -6f, 18f, grass: false);

            kit.CoinArc(154f, 158f, 0.6f, 2f, 5);
            kit.CoinLine(186f, 198f, 0.6f);
        }
    }
}
