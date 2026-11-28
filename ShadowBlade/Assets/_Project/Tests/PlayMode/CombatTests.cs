using System.Collections;
using Game.Collectibles;
using Game.Combat;
using Game.Core;
using Game.Enemies;
using Game.Player;
using Game.Player.States;
using Game.Save;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    /// <summary>Skills, enemies and the hybrid hit system in real time (PRD Sec. 13 acceptance criteria).</summary>
    public class CombatTests : PlayModeTestBase
    {
        private EnemyBase SpawnEnemy(string type, float x, int facing)
        {
            GameObject enemy = Spawn($"Enemies/{type}", new Vector2(x, 0f),
                go => SetField(go.GetComponent<EnemyBase>(), "startFacing", facing));
            return enemy.GetComponent<EnemyBase>();
        }

        [UnityTest]
        public IEnumerator Shuriken_KillsSpearman()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            EnemyBase spearman = SpawnEnemy("Spearman", 6f, -1);
            yield return WaitSeconds(0.3f);

            Assert.That(player.TryThrowShuriken(), Is.True);
            yield return WaitUntil(() => spearman == null || spearman.State == EnemyState.Dead, 1.5f);

            Assert.That(spearman == null || spearman.State == EnemyState.Dead, "spearman should die");
        }

        [UnityTest]
        public IEnumerator Shuriken_IsBlockedBySwordsmanFromTheFront()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            EnemyBase swordsman = SpawnEnemy("Swordsman", 6f, -1);
            yield return WaitSeconds(0.3f);

            player.TryThrowShuriken();
            yield return WaitSeconds(1f);

            Assert.That(swordsman.State, Is.Not.EqualTo(EnemyState.Dead));
        }

        [UnityTest]
        public IEnumerator Shuriken_KillsSwordsmanFromBehind()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            EnemyBase swordsman = SpawnEnemy("Swordsman", 6f, 1);
            yield return WaitSeconds(0.3f);

            player.TryThrowShuriken();
            yield return WaitUntil(() => swordsman == null || swordsman.State == EnemyState.Dead, 1.5f);

            Assert.That(swordsman == null || swordsman.State == EnemyState.Dead);
        }

        [UnityTest]
        public IEnumerator Dash_CutsThroughTheShield_AndMovesAboutFourUnits()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            EnemyBase swordsman = SpawnEnemy("Swordsman", 2.5f, -1);
            yield return WaitSeconds(0.3f);
            float startX = player.transform.position.x;

            Assert.That(player.TryDash(), Is.True);
            yield return WaitUntil(() => player.StateMachine.CurrentId != PlayerStateId.Dash, 1f);

            Assert.That(swordsman == null || swordsman.State == EnemyState.Dead, "dash should kill through the shield");
            Assert.That(player.transform.position.x - startX, Is.InRange(3.4f, 4.8f));
        }

        [UnityTest]
        public IEnumerator EnemyHit_CostsALife_GivesIFrames_AndKeepsThePlayerInPlace()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            LevelManager level = SpawnLevelManager(player);
            yield return WaitSeconds(0.3f);

            var melee = new HitInfo(null, Vector2.left, HitType.EnemyMelee);
            Assert.That(player.Health.TakeHit(melee), Is.EqualTo(HitResult.Applied));
            Assert.That(player.Health.TakeHit(melee), Is.EqualTo(HitResult.Ignored), "second hit during i-frames");

            Assert.That(level.Lives, Is.EqualTo(2));
            Assert.That(player.StateMachine.CurrentId, Is.EqualTo(PlayerStateId.Hurt));
            yield return WaitSeconds(0.5f);
            Assert.That(player.IsAlive);
        }

        [UnityTest]
        public IEnumerator TrapHit_IgnoresIFrames_AndRespawnsAtCheckpoint()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            LevelManager level = SpawnLevelManager(player);
            yield return WaitSeconds(0.3f);
            level.SetCheckpoint(new Vector3(5f, 0.05f, 0f));
            player.Health.GrantInvincibility(5f, blink: true);

            player.Health.TakeHit(new HitInfo(null, Vector2.zero, HitType.Trap));
            Assert.That(player.IsAlive, Is.False);
            Assert.That(level.Lives, Is.EqualTo(2));

            yield return WaitUntil(() => player.IsAlive, 3f);
            Assert.That(player.IsAlive, "respawned");
            Assert.That(player.transform.position.x, Is.EqualTo(5f).Within(0.3f));
        }

        [UnityTest]
        public IEnumerator LosingTheLastLife_IsGameOver()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            LevelManager level = SpawnLevelManager(player, lives: 1);
            yield return WaitSeconds(0.3f);
            bool gameOver = false;
            void OnGameOver() => gameOver = true;
            GameEvents.GameOver += OnGameOver;

            player.Health.TakeHit(new HitInfo(null, Vector2.left, HitType.EnemyMelee));
            yield return WaitUntil(() => gameOver, 3f);
            GameEvents.GameOver -= OnGameOver;

            Assert.That(gameOver);
            Assert.That(GameManager.Instance.State, Is.EqualTo(GameState.GameOver));
            Assert.That(level.Lives, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Disguise_MakesAnAlertEnemyGiveUp()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            yield return WaitSeconds(0.3f);
            EnemyBase spearman = SpawnEnemy("Spearman", 3.5f, -1);
            yield return WaitUntil(() => spearman.State == EnemyState.Alert, 2f);
            Assert.That(spearman.State, Is.EqualTo(EnemyState.Alert), "spearman should notice the player");

            Assert.That(player.ToggleDisguise(), Is.True);
            yield return WaitSeconds(0.1f);

            Assert.That(spearman.State, Is.EqualTo(EnemyState.Patrol));
        }

        [UnityTest]
        public IEnumerator CoinPickup_IsSavedImmediately()
        {
            Ground(-10f, 20f);
            PlayerController player = SpawnPlayer(new Vector2(0f, 0.05f));
            SpawnLevelManager(player);
            yield return WaitSeconds(0.2f);

            Spawn("Collectibles/Coin", new Vector2(0f, 0.8f));
            yield return WaitSeconds(0.3f);
            SaveManager.Instance.Flush();

            Assert.That(SaveManager.Instance.Data.coins, Is.EqualTo(1));
            Assert.That(new SaveSystem(SaveDirectory, SaveManager.FirstLevelId).Load().coins, Is.EqualTo(1), "written to disk");
        }
    }
}
