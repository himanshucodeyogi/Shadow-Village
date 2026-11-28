using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// The decision steps of the damage resolution order (PRD 8.7), kept free of game objects
    /// so they can be unit tested.
    /// </summary>
    public static class DamageRules
    {
        /// <summary>Step 2: hit and dash i-frames stop enemy attacks, never traps or death pits.</summary>
        public static bool IsIgnoredByInvincibility(HitType type, bool invincible)
        {
            return invincible && type != HitType.Trap;
        }

        /// <summary>
        /// Step 3: a shield only stops shurikens that come at the enemy's front, i.e. travel
        /// against the way it faces. Dash slashes and hits from behind go through.
        /// </summary>
        public static bool IsBlockedByShield(HitType type, int facing, Vector2 hitDirection)
        {
            return type == HitType.Shuriken && hitDirection.x * facing < 0f;
        }

        /// <summary>Hybrid hit system (Decision 1): traps send the player back to the last checkpoint.</summary>
        public static bool RespawnsAtCheckpoint(HitType type) => type == HitType.Trap;
    }
}
