using System;
using Game.Data;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Physics movement for the player (PRD 6.1, 8.5): acceleration, friction, ground check,
    /// coyote time, jump buffer, variable-height jump and double jump.
    /// Stepped explicitly by <see cref="PlayerController"/> once per physics step.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public class PlayerMotor : MonoBehaviour
    {
        private const float GroundProbeDepth = 0.08f;
        private const float GroundProbeWidthFactor = 0.9f;
        private const float MoveDeadZone = 0.01f;
        private const float GroundedMaxRiseSpeed = 0.01f;

        [SerializeField] private PlayerMovementConfig config;
        [SerializeField] private LayerMask groundMask;

        private Rigidbody2D body;
        private CapsuleCollider2D capsule;

        private float moveInput;
        private bool jumpHeld;

        // The motor's own clock: it only advances in Step(), so timing windows behave the same
        // regardless of frame rate, and tests can step it deterministically.
        private float time;
        private float lastGroundedTime = float.NegativeInfinity;
        private float jumpQueuedTime = float.NegativeInfinity;
        private int airJumpsUsed;
        private bool isJumpRising;
        private Vector2? velocityOverride;

        public event Action Jumped;
        public event Action DoubleJumped;
        public event Action Landed;

        public bool IsGrounded { get; private set; }
        public int Facing { get; private set; } = 1;
        public float MoveInput => moveInput;
        public Vector2 Velocity => body.linearVelocity;
        public PlayerMovementConfig Config => config;

        /// <summary>
        /// When off (hurt, disguised, dead) move input and jumps are ignored; on the ground the
        /// player brakes to a stop, in the air momentum (e.g. knockback) is kept.
        /// </summary>
        public bool ControlEnabled { get; set; } = true;

        public bool GravityEnabled { get; set; } = true;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            capsule = GetComponent<CapsuleCollider2D>();
            // Gravity is applied in Step() so rising and falling can use different strengths.
            body.gravityScale = 0f;
        }

        public void SetMoveInput(float x)
        {
            moveInput = Mathf.Clamp(x, -1f, 1f);
            if (Mathf.Abs(moveInput) > MoveDeadZone)
                Facing = moveInput > 0f ? 1 : -1;
        }

        public void SetJumpHeld(bool held) => jumpHeld = held;

        /// <summary>Requests a jump; it fires on this or a later step while the buffer window lasts.</summary>
        public void QueueJump() => jumpQueuedTime = time;

        public void SetVelocity(Vector2 velocity) => body.linearVelocity = velocity;

        /// <summary>Holds the velocity fixed every step (dash) until <see cref="ClearVelocityOverride"/>.</summary>
        public void OverrideVelocity(Vector2 velocity)
        {
            velocityOverride = velocity;
            body.linearVelocity = velocity;
        }

        public void ClearVelocityOverride() => velocityOverride = null;

        /// <summary>Moves the player instantly (respawn) and resets all jump state.</summary>
        public void Teleport(Vector2 position)
        {
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            velocityOverride = null;
            IsGrounded = false;
            isJumpRising = false;
            airJumpsUsed = 0;
            jumpQueuedTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;
        }

        /// <summary>Takes the body out of the physics simulation (dead) or puts it back.</summary>
        public void SetSimulated(bool simulated)
        {
            body.linearVelocity = Vector2.zero;
            body.simulated = simulated;
        }

        public void Step(float deltaTime)
        {
            time += deltaTime;

            if (velocityOverride.HasValue)
            {
                body.linearVelocity = velocityOverride.Value;
                return;
            }

            Vector2 velocity = body.linearVelocity;

            UpdateGrounded(velocity);
            if (ControlEnabled)
            {
                TryJump(ref velocity);
                CutJumpIfReleased(ref velocity);
                ApplyHorizontal(ref velocity, deltaTime);
            }
            else
            {
                ApplyBrake(ref velocity, deltaTime);
            }
            if (GravityEnabled)
                ApplyGravity(ref velocity, deltaTime);

            body.linearVelocity = velocity;
        }

        private void UpdateGrounded(Vector2 velocity)
        {
            bool wasGrounded = IsGrounded;
            // While moving up a jump has just started, so touching ground isn't a landing.
            IsGrounded = velocity.y <= GroundedMaxRiseSpeed && ProbeGround();
            if (!IsGrounded)
                return;

            lastGroundedTime = time;
            airJumpsUsed = 0;
            isJumpRising = false;
            if (!wasGrounded)
                Landed?.Invoke();
        }

        private bool ProbeGround()
        {
            // A box just under the feet, narrower than the body so walls never count as ground.
            Bounds bounds = capsule.bounds;
            var center = new Vector2(bounds.center.x, bounds.min.y - GroundProbeDepth * 0.5f);
            var size = new Vector2(bounds.size.x * GroundProbeWidthFactor, GroundProbeDepth);
            return Physics2D.OverlapBox(center, size, 0f, groundMask) != null;
        }

        private void TryJump(ref Vector2 velocity)
        {
            if (time - jumpQueuedTime > config.JumpBufferTime)
                return;

            bool canGroundJump = IsGrounded || time - lastGroundedTime <= config.CoyoteTime;
            if (canGroundJump)
            {
                velocity.y = config.JumpVelocity;
                ConsumeJump();
                Jumped?.Invoke();
            }
            else if (airJumpsUsed < config.MaxAirJumps)
            {
                airJumpsUsed++;
                velocity.y = config.DoubleJumpVelocity;
                ConsumeJump();
                DoubleJumped?.Invoke();
            }
            // Otherwise the request stays buffered and fires on landing if still within the window.
        }

        private void ConsumeJump()
        {
            jumpQueuedTime = float.NegativeInfinity;
            // Spend the coyote window so a second press can't become another ground jump.
            lastGroundedTime = float.NegativeInfinity;
            IsGrounded = false;
            isJumpRising = true;
        }

        private void CutJumpIfReleased(ref Vector2 velocity)
        {
            if (!isJumpRising)
                return;

            if (velocity.y <= 0f)
                isJumpRising = false;
            else if (!jumpHeld && velocity.y > config.ShortJumpVelocity)
                velocity.y = config.ShortJumpVelocity;
        }

        private void ApplyHorizontal(ref Vector2 velocity, float deltaTime)
        {
            float target = moveInput * config.MaxRunSpeed;
            float rate;
            if (!IsGrounded)
                rate = config.AirAcceleration;
            else if (Mathf.Abs(target) < MoveDeadZone || IsTurning(velocity.x, target))
                rate = config.GroundDeceleration;
            else
                rate = config.GroundAcceleration;

            velocity.x = Mathf.MoveTowards(velocity.x, target, rate * deltaTime);
        }

        private void ApplyBrake(ref Vector2 velocity, float deltaTime)
        {
            if (IsGrounded)
                velocity.x = Mathf.MoveTowards(velocity.x, 0f, config.GroundDeceleration * deltaTime);
        }

        private static bool IsTurning(float currentX, float targetX)
        {
            return Mathf.Abs(currentX) > MoveDeadZone && Mathf.Sign(currentX) != Mathf.Sign(targetX);
        }

        private void ApplyGravity(ref Vector2 velocity, float deltaTime)
        {
            float gravity = config.Gravity * (velocity.y < 0f ? config.FallGravityMultiplier : 1f);
            velocity.y = Mathf.Max(velocity.y - gravity * deltaTime, -config.TerminalFallSpeed);
        }
    }
}
