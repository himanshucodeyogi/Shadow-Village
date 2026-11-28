using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Player movement tuning (PRD Sec. 10). Jump physics are derived from heights and time to apex,
    /// so tuning happens in "how high" terms instead of raw gravity and velocity numbers.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "Game/Player Movement Config")]
    public class PlayerMovementConfig : ScriptableObject
    {
        [Header("Run (units/s, units/s²)")]
        [SerializeField, Min(0f)] private float maxRunSpeed = 7f;
        [SerializeField, Min(0f)] private float groundAcceleration = 70f;
        [SerializeField, Min(0f)] private float groundDeceleration = 90f;
        [SerializeField, Min(0f)] private float airAcceleration = 50f;

        [Header("Jump (units, seconds)")]
        [SerializeField, Min(0.1f)] private float fullJumpHeight = 3.5f;
        [Tooltip("Height reached when the jump button is tapped instead of held.")]
        [SerializeField, Min(0.1f)] private float shortJumpHeight = 1.5f;
        [SerializeField, Min(0.1f)] private float doubleJumpHeight = 2.5f;
        [Tooltip("Time a held full jump takes to reach its peak. Lower = snappier, heavier jump.")]
        [SerializeField, Min(0.05f)] private float timeToJumpApex = 0.4f;
        [Tooltip("Extra jumps allowed in the air. 1 = double jump.")]
        [SerializeField, Min(0)] private int maxAirJumps = 1;

        [Header("Fall")]
        [SerializeField, Min(1f)] private float fallGravityMultiplier = 1.6f;
        [SerializeField, Min(0f)] private float terminalFallSpeed = 20f;

        [Header("Forgiveness (seconds)")]
        [Tooltip("A jump still works this long after walking off a ledge.")]
        [SerializeField, Min(0f)] private float coyoteTime = 0.05f;
        [Tooltip("A jump pressed this long before landing fires on landing.")]
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;

        public float MaxRunSpeed => maxRunSpeed;
        public float GroundAcceleration => groundAcceleration;
        public float GroundDeceleration => groundDeceleration;
        public float AirAcceleration => airAcceleration;
        public float FullJumpHeight => fullJumpHeight;
        public float ShortJumpHeight => shortJumpHeight;
        public float DoubleJumpHeight => doubleJumpHeight;
        public float TimeToJumpApex => timeToJumpApex;
        public int MaxAirJumps => maxAirJumps;
        public float FallGravityMultiplier => fallGravityMultiplier;
        public float TerminalFallSpeed => terminalFallSpeed;
        public float CoyoteTime => coyoteTime;
        public float JumpBufferTime => jumpBufferTime;

        /// <summary>Gravity (units/s², positive) that makes a full jump peak after <see cref="TimeToJumpApex"/>.</summary>
        public float Gravity => 2f * fullJumpHeight / (timeToJumpApex * timeToJumpApex);

        public float JumpVelocity => Gravity * timeToJumpApex;

        /// <summary>Upward speed a jump is cut to when the button is released early.</summary>
        public float ShortJumpVelocity => VelocityForHeight(shortJumpHeight);

        public float DoubleJumpVelocity => VelocityForHeight(doubleJumpHeight);

        private float VelocityForHeight(float height) => Mathf.Sqrt(2f * Gravity * height);

        private void OnValidate()
        {
            shortJumpHeight = Mathf.Min(shortJumpHeight, fullJumpHeight);
        }
    }
}
