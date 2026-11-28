using UnityEngine;

namespace Game.Data
{
    /// <summary>How the player reacts to being hit (PRD 6.1, Sec. 10).</summary>
    [CreateAssetMenu(fileName = "PlayerCombatConfig", menuName = "Game/Player Combat Config")]
    public class PlayerCombatConfig : ScriptableObject
    {
        [SerializeField, Min(0f)] private float hitInvincibility = 1f;
        [Tooltip("Horizontal speed away from the hit, and upward speed.")]
        [SerializeField] private Vector2 knockbackVelocity = new(6f, 4f);
        [SerializeField, Min(0f)] private float controlLockAfterHit = 0.25f;
        [Tooltip("Protection from enemy attacks right after respawning at a checkpoint.")]
        [SerializeField, Min(0f)] private float respawnInvincibility = 1f;
        [SerializeField, Min(0f)] private float killHitStop = 0.06f;
        [SerializeField, Min(0f)] private float hitShakeForce = 0.4f;
        [SerializeField, Min(0f)] private float deathShakeForce = 0.8f;

        public float HitInvincibility => hitInvincibility;
        public Vector2 KnockbackVelocity => knockbackVelocity;
        public float ControlLockAfterHit => controlLockAfterHit;
        public float RespawnInvincibility => respawnInvincibility;
        public float KillHitStop => killHitStop;
        public float HitShakeForce => hitShakeForce;
        public float DeathShakeForce => deathShakeForce;
    }
}
