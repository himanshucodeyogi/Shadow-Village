using UnityEngine;

namespace Game.Data
{
    /// <summary>Shuriken, Katana Dash Slash and Disguise tuning (PRD 6.1, Sec. 10).</summary>
    [CreateAssetMenu(fileName = "SkillsConfig", menuName = "Game/Skills Config")]
    public class SkillsConfig : ScriptableObject
    {
        [Header("Shuriken")]
        [SerializeField, Min(0f)] private float shurikenSpeed = 18f;
        [SerializeField, Min(0f)] private float shurikenRange = 10f;
        [SerializeField, Min(0f)] private float shurikenCooldown = 1f;

        [Header("Katana Dash Slash")]
        [SerializeField, Min(0f)] private float dashDistance = 4f;
        [SerializeField, Min(0.01f)] private float dashDuration = 0.18f;
        [SerializeField, Min(0f)] private float dashInvincibility = 0.3f;
        [SerializeField, Min(0f)] private float dashCooldown = 2f;
        [Tooltip("Hit area around the player while dashing (width, height).")]
        [SerializeField] private Vector2 dashHitSize = new(1.4f, 1.6f);

        [Header("Disguise")]
        [SerializeField, Min(0f)] private float disguiseDuration = 3f;
        [Tooltip("Starts when the disguise ends.")]
        [SerializeField, Min(0f)] private float disguiseCooldown = 5f;

        public float ShurikenSpeed => shurikenSpeed;
        public float ShurikenRange => shurikenRange;
        public float ShurikenCooldown => shurikenCooldown;
        public float DashDistance => dashDistance;
        public float DashDuration => dashDuration;
        public float DashSpeed => dashDistance / dashDuration;
        public float DashInvincibility => dashInvincibility;
        public float DashCooldown => dashCooldown;
        public Vector2 DashHitSize => dashHitSize;
        public float DisguiseDuration => disguiseDuration;
        public float DisguiseCooldown => disguiseCooldown;
    }
}
