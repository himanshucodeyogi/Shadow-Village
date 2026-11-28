using UnityEngine;

namespace Game.Combat
{
    /// <summary>What kind of attack a hit is (PRD 8.7).</summary>
    public enum HitType
    {
        Shuriken,
        DashSlash,
        EnemyMelee,
        EnemyProjectile,
        Trap,
    }

    public enum HitResult
    {
        /// <summary>Nothing happened (target dead or invincible).</summary>
        Ignored,
        /// <summary>A shield stopped it.</summary>
        Blocked,
        Applied,
    }

    /// <summary>One hit: who caused it, which way it travelled and what kind it is.</summary>
    public readonly struct HitInfo
    {
        public HitInfo(GameObject source, Vector2 direction, HitType type)
        {
            Source = source;
            Direction = direction;
            Type = type;
        }

        public GameObject Source { get; }

        /// <summary>Direction the attack travelled (e.g. a shuriken's flight direction).</summary>
        public Vector2 Direction { get; }

        public HitType Type { get; }
    }

    /// <summary>Anything that can be hit: player, enemies, shuriken switches (the "hurtbox" side).</summary>
    public interface IDamageable
    {
        HitResult TakeHit(in HitInfo hit);
    }
}
