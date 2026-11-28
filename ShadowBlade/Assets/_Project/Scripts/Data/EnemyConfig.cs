using UnityEngine;

namespace Game.Data
{
    /// <summary>Per enemy type tuning (PRD 6.3, Sec. 10). One asset per type.</summary>
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "Game/Enemy Config")]
    public class EnemyConfig : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float patrolSpeed = 2f;
        [Tooltip("Speed while alert. Swordsman chases at 1.5x patrol speed; 0 = stays put.")]
        [SerializeField, Min(0f)] private float alertSpeed = 2f;
        [Tooltip("How far from its start point the enemy patrols before turning.")]
        [SerializeField, Min(0f)] private float patrolDistance = 4f;

        [Header("Vision")]
        [SerializeField, Min(0f)] private float visionRange = 5f;
        [SerializeField, Range(0f, 180f)] private float visionAngle = 60f;
        [Tooltip("\"!\" time before an alerted enemy acts.")]
        [SerializeField, Min(0f)] private float reactionDelay = 0.4f;
        [SerializeField, Min(0f)] private float loseSightTimeout = 2f;

        [Header("Attack")]
        [SerializeField, Min(0f)] private float attackRange = 1.5f;
        [Tooltip("Telegraph before the hit lands.")]
        [SerializeField, Min(0f)] private float attackWindUp = 0.4f;
        [SerializeField, Min(0f)] private float attackActiveTime = 0.12f;
        [Tooltip("Pause after an attack (melee), or time between shots (ranged).")]
        [SerializeField, Min(0f)] private float attackCooldown = 1.2f;
        [SerializeField, Min(0f)] private float projectileSpeed = 8f;
        [SerializeField, Min(0f)] private float projectileRange = 12f;
        [SerializeField, Min(0f)] private float staggerTime = 0.3f;

        public float PatrolSpeed => patrolSpeed;
        public float AlertSpeed => alertSpeed;
        public float PatrolDistance => patrolDistance;
        public float VisionRange => visionRange;
        public float VisionAngle => visionAngle;
        public float ReactionDelay => reactionDelay;
        public float LoseSightTimeout => loseSightTimeout;
        public float AttackRange => attackRange;
        public float AttackWindUp => attackWindUp;
        public float AttackActiveTime => attackActiveTime;
        public float AttackCooldown => attackCooldown;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileRange => projectileRange;
        public float StaggerTime => staggerTime;
    }
}
