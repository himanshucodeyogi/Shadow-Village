using Game.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    /// <summary>PRD 8.7 damage resolution and Decisions 1, 2, 17.</summary>
    public class DamageRulesTests
    {
        [TestCase(HitType.EnemyMelee, true)]
        [TestCase(HitType.EnemyProjectile, true)]
        [TestCase(HitType.Trap, false)]
        public void Invincibility_StopsEnemyAttacks_NotTraps(HitType type, bool ignored)
        {
            Assert.That(DamageRules.IsIgnoredByInvincibility(type, invincible: true), Is.EqualTo(ignored));
        }

        [Test]
        public void NoInvincibility_NothingIsIgnored()
        {
            Assert.That(DamageRules.IsIgnoredByInvincibility(HitType.EnemyMelee, invincible: false), Is.False);
        }

        [Test]
        public void Shield_BlocksShurikenFromTheFront()
        {
            // Facing left, its front is on the left: a shuriken arriving from there flies rightwards.
            Assert.That(DamageRules.IsBlockedByShield(HitType.Shuriken, facing: -1, hitDirection: Vector2.right), Is.True);
            Assert.That(DamageRules.IsBlockedByShield(HitType.Shuriken, facing: 1, hitDirection: Vector2.left), Is.True);
        }

        [Test]
        public void Shield_DoesNotBlockShurikenFromBehind()
        {
            Assert.That(DamageRules.IsBlockedByShield(HitType.Shuriken, facing: -1, hitDirection: Vector2.left), Is.False);
        }

        [Test]
        public void Shield_NeverBlocksTheDash()
        {
            Assert.That(DamageRules.IsBlockedByShield(HitType.DashSlash, facing: -1, hitDirection: Vector2.right), Is.False);
        }

        [TestCase(HitType.Trap, true)]
        [TestCase(HitType.EnemyMelee, false)]
        [TestCase(HitType.EnemyProjectile, false)]
        public void OnlyTraps_SendToCheckpoint(HitType type, bool respawns)
        {
            Assert.That(DamageRules.RespawnsAtCheckpoint(type), Is.EqualTo(respawns));
        }
    }
}
