using System.Collections;
using Game.Combat;
using Game.Enemies;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests
{
    /// <summary>The Level 5 boss takes several hits: shurikens cost 1 health, the dash slash 2.</summary>
    public class BossTests : PlayModeTestBase
    {
        private BossAI SpawnBoss(float x)
        {
            Ground(-10f, 30f);
            return Spawn("Enemies/Boss", new Vector2(x, 0f)).GetComponent<BossAI>();
        }

        [UnityTest]
        public IEnumerator Shuriken_TakesOneHealth_AndDoesNotKill()
        {
            BossAI boss = SpawnBoss(10f);
            yield return WaitSeconds(0.2f);

            HitResult result = boss.TakeHit(new HitInfo(null, Vector2.left, HitType.Shuriken));

            Assert.That(result, Is.EqualTo(HitResult.Applied));
            Assert.That(boss.Health, Is.EqualTo(boss.MaxHealth - 1));
            Assert.That(boss.State, Is.Not.EqualTo(EnemyState.Dead));
        }

        [UnityTest]
        public IEnumerator HitsDuringInvulnerability_AreIgnored_DashTakesTwo()
        {
            BossAI boss = SpawnBoss(10f);
            yield return WaitSeconds(0.2f);

            boss.TakeHit(new HitInfo(null, Vector2.left, HitType.DashSlash));
            boss.TakeHit(new HitInfo(null, Vector2.left, HitType.DashSlash));

            Assert.That(boss.Health, Is.EqualTo(boss.MaxHealth - 2), "second hit lands inside the invulnerability window");
        }

        [UnityTest]
        public IEnumerator LosingAllHealth_KillsTheBoss()
        {
            BossAI boss = SpawnBoss(10f);
            yield return WaitSeconds(0.2f);

            for (int i = 0; i < boss.MaxHealth && boss.State != EnemyState.Dead; i++)
            {
                boss.TakeHit(new HitInfo(null, Vector2.left, HitType.Shuriken));
                yield return WaitSeconds(0.5f);
            }

            Assert.That(boss == null || boss.State == EnemyState.Dead);
        }
    }
}
