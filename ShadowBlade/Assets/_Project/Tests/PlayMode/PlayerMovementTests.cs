using System.Collections.Generic;
using Game.Player;
using Game.Player.States;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Game.Tests
{
    /// <summary>
    /// Drives the real Player prefab with scripted input and manually stepped physics, so every run
    /// is deterministic (PRD Sec. 13, Movement acceptance criteria).
    /// </summary>
    public class PlayerMovementTests
    {
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const float StepTime = 0.02f;
        private const int MaxSteps = 400;

        private readonly List<GameObject> spawned = new();
        private SimulationMode2D previousSimulationMode;

        [SetUp]
        public void SetUp()
        {
            previousSimulationMode = Physics2D.simulationMode;
            Physics2D.simulationMode = SimulationMode2D.Script;
        }

        [TearDown]
        public void TearDown()
        {
            DestroySpawned();
            Physics2D.simulationMode = previousSimulationMode;
        }

        [Test]
        public void HoldingJump_ReachesFullJumpHeight()
        {
            PlayerController player = SpawnPlayerOnGround();
            float startY = Height(player);

            player.Motor.SetJumpHeld(true);
            player.Motor.QueueJump();
            float peak = StepUntilFalling(player);

            // Discrete physics steps land slightly under the analytic height.
            Assert.That(peak - startY, Is.EqualTo(player.Motor.Config.FullJumpHeight).Within(0.25f));
        }

        [Test]
        public void TappingJump_IsMuchLowerThanHolding()
        {
            PlayerController player = SpawnPlayerOnGround();
            float startY = Height(player);

            player.Motor.SetJumpHeld(true);
            player.Motor.QueueJump();
            Tick(player);
            player.Motor.SetJumpHeld(false);
            float peak = StepUntilFalling(player);

            Assert.That(peak - startY, Is.InRange(1.2f, 2.0f));
        }

        [Test]
        public void DoubleJump_WorksOncePerAirtime_AndResetsOnLanding()
        {
            PlayerController player = SpawnPlayerOnGround();
            int jumps = 0, doubleJumps = 0;
            player.Motor.Jumped += () => jumps++;
            player.Motor.DoubleJumped += () => doubleJumps++;

            player.Motor.SetJumpHeld(true);
            player.Motor.QueueJump();
            Tick(player, 10);
            player.Motor.QueueJump();
            Tick(player, 5);
            player.Motor.QueueJump();
            Tick(player, 5);
            Assert.That(doubleJumps, Is.EqualTo(1));

            StepUntilLanded(player);
            player.Motor.QueueJump();
            Tick(player);
            Assert.That(jumps, Is.EqualTo(2));
        }

        [Test]
        public void JumpShortlyAfterLeavingLedge_IsAGroundJump()
        {
            // Pressed 1 step after leaving = 40 ms after the last grounded step: inside the 50 ms coyote time.
            (PlayerController player, int jumps, int doubleJumps) = WalkOffLedgeAndJump(stepsAfterLeaving: 1);

            Assert.That(jumps, Is.EqualTo(1), "coyote jump");
            Assert.That(doubleJumps, Is.EqualTo(0));
            Assert.That(player.Motor.Velocity.y, Is.GreaterThan(0f));
        }

        [Test]
        public void JumpLongAfterLeavingLedge_UsesTheDoubleJump()
        {
            (_, int jumps, int doubleJumps) = WalkOffLedgeAndJump(stepsAfterLeaving: 5);

            Assert.That(jumps, Is.EqualTo(0));
            Assert.That(doubleJumps, Is.EqualTo(1));
        }

        [Test]
        public void JumpPressedJustBeforeLanding_FiresOnLanding()
        {
            int landingStep = RunBufferedJumpScenario(pressStep: -1).landingStep;
            DestroySpawned();

            // 3 steps early = 80 ms before the landing step: inside the 100 ms buffer.
            Assert.That(RunBufferedJumpScenario(landingStep - 3).groundJumps, Is.EqualTo(2));
        }

        [Test]
        public void JumpPressedTooEarlyBeforeLanding_IsDropped()
        {
            int landingStep = RunBufferedJumpScenario(pressStep: -1).landingStep;
            DestroySpawned();

            // 8 steps early = 180 ms before the landing step: outside the buffer.
            Assert.That(RunBufferedJumpScenario(landingStep - 8).groundJumps, Is.EqualTo(1));
        }

        [Test]
        public void Running_ReachesMaxSpeedQuickly()
        {
            PlayerController player = SpawnPlayerOnGround();

            player.Motor.SetMoveInput(1f);
            Tick(player, 8);

            Assert.That(player.Motor.Velocity.x, Is.EqualTo(player.Motor.Config.MaxRunSpeed).Within(0.05f));
        }

        [Test]
        public void States_FollowJumpFallLand()
        {
            PlayerController player = SpawnPlayerOnGround();
            var visited = new List<PlayerStateId>();
            player.StateMachine.StateChanged += (_, to) => visited.Add(to);

            player.Motor.SetJumpHeld(true);
            player.Motor.QueueJump();
            StepUntilLanded(player);
            Tick(player);

            Assert.That(visited, Is.EqualTo(new[] { PlayerStateId.Jump, PlayerStateId.Fall, PlayerStateId.Idle }));
        }

        // Ground jump at step 0, double jump at step 3, then an optional press at pressStep while falling.
        private (int landingStep, int groundJumps) RunBufferedJumpScenario(int pressStep)
        {
            PlayerController player = SpawnPlayerOnGround();
            int groundJumps = 0, landingStep = -1, step = 0;
            player.Motor.Jumped += () => groundJumps++;
            player.Motor.Landed += () => landingStep = step;

            player.Motor.SetJumpHeld(true);
            player.Motor.QueueJump();
            for (; step < MaxSteps && landingStep < 0; step++)
            {
                if (step == 3 || step == pressStep)
                    player.Motor.QueueJump();
                Tick(player);
            }

            return (landingStep, groundJumps);
        }

        private (PlayerController player, int jumps, int doubleJumps) WalkOffLedgeAndJump(int stepsAfterLeaving)
        {
            SpawnGround(-20f, 0f, 0f);
            PlayerController player = SpawnPlayer(new Vector2(-1.5f, 0.05f));
            Tick(player, 15);

            int jumps = 0, doubleJumps = 0;
            player.Motor.Jumped += () => jumps++;
            player.Motor.DoubleJumped += () => doubleJumps++;

            player.Motor.SetMoveInput(1f);
            for (int step = 0; step < MaxSteps && player.Motor.IsGrounded; step++)
                Tick(player);
            Assert.That(player.Motor.IsGrounded, Is.False, "player should have walked off the ledge");

            Tick(player, stepsAfterLeaving - 1);
            player.Motor.QueueJump();
            Tick(player);
            return (player, jumps, doubleJumps);
        }

        private PlayerController SpawnPlayerOnGround()
        {
            SpawnGround(-20f, 20f, 0f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            Tick(player, 15);
            Assert.That(player.Motor.IsGrounded, "player should start on the ground");
            return player;
        }

        private PlayerController SpawnPlayer(Vector2 position)
        {
#if UNITY_EDITOR
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
#else
            GameObject prefab = null;
#endif
            Assert.That(prefab, Is.Not.Null, $"missing {PlayerPrefabPath}");
            GameObject instance = Object.Instantiate(prefab, position, Quaternion.identity);
            spawned.Add(instance);

            var player = instance.GetComponent<PlayerController>();
            // The test feeds input and steps the motor itself.
            player.enabled = false;
            Physics2D.SyncTransforms();
            return player;
        }

        private void SpawnGround(float xMin, float xMax, float top)
        {
            var ground = new GameObject("TestGround") { layer = LayerMask.NameToLayer("Ground") };
            ground.transform.position = new Vector3((xMin + xMax) / 2f, top - 0.5f, 0f);
            ground.AddComponent<BoxCollider2D>().size = new Vector2(xMax - xMin, 1f);
            spawned.Add(ground);
        }

        private void DestroySpawned()
        {
            foreach (GameObject go in spawned)
                Object.DestroyImmediate(go);
            spawned.Clear();
        }

        private static void Tick(PlayerController player, int steps = 1)
        {
            for (int i = 0; i < steps; i++)
            {
                player.Motor.Step(StepTime);
                player.StateMachine.FixedTick();
                Physics2D.Simulate(StepTime);
            }
        }

        private static float StepUntilFalling(PlayerController player)
        {
            float peak = Height(player);
            for (int step = 0; step < MaxSteps; step++)
            {
                Tick(player);
                peak = Mathf.Max(peak, Height(player));
                if (player.Motor.Velocity.y < 0f)
                    break;
            }
            return peak;
        }

        private static void StepUntilLanded(PlayerController player)
        {
            Tick(player);
            for (int step = 0; step < MaxSteps && !player.Motor.IsGrounded; step++)
                Tick(player);
        }

        private static float Height(PlayerController player) => player.GetComponent<Rigidbody2D>().position.y;
    }
}
