using System.Collections;
using Game.Core;
using Game.Input;
using Game.Player.Skills;
using Game.Player.States;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Root of the player (PRD 8.5): reads input, applies the skill usage rules (PRD 6.1), then
    /// steps the motor and the state machine in a fixed order so the state always reflects the
    /// motor's latest physics step.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMotor), typeof(PlayerHealth), typeof(PlayerAnimator))]
    [RequireComponent(typeof(ShurikenSkill), typeof(DashSlashSkill), typeof(DisguiseSkill))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private InputReader input;
        [Tooltip("Layers the dash slash can cut.")]
        [SerializeField] private LayerMask enemyMask;

        private Coroutine respawn;

        /// <summary>The player in the current scene, for enemies and HUD.</summary>
        public static PlayerController Current { get; private set; }

        public PlayerMotor Motor { get; private set; }
        public PlayerHealth Health { get; private set; }
        public PlayerAnimator Animator { get; private set; }
        public ShurikenSkill Shuriken { get; private set; }
        public DashSlashSkill Dash { get; private set; }
        public DisguiseSkill Disguise { get; private set; }
        public PlayerStateMachine StateMachine { get; private set; }

        public LayerMask EnemyMask => enemyMask;
        public bool IsAlive => StateMachine.CurrentId != PlayerStateId.Dead;
        public bool IsDisguised => StateMachine.CurrentId == PlayerStateId.Disguise;
        public Vector3 SpawnPosition { get; private set; }

        /// <summary>Off once the level is complete; the player stands still from then on.</summary>
        public bool InputEnabled { get; set; } = true;

        private void Awake()
        {
            Motor = GetComponent<PlayerMotor>();
            Health = GetComponent<PlayerHealth>();
            Animator = GetComponent<PlayerAnimator>();
            Shuriken = GetComponent<ShurikenSkill>();
            Dash = GetComponent<DashSlashSkill>();
            Disguise = GetComponent<DisguiseSkill>();
            StateMachine = new PlayerStateMachine(this);

            Motor.Jumped += GameEvents.RaisePlayerJumped;
            Motor.DoubleJumped += GameEvents.RaisePlayerJumped;

            SpawnPosition = transform.position;
            Current = this;

            if (!TryGetComponent<PlayerCharacterFX>(out _))
                gameObject.AddComponent<PlayerCharacterFX>();
        }

        private void OnEnable() => input.EnableGameplay();

        private void OnDisable() => input.DisableGameplay();

        private void OnDestroy()
        {
            if (Current == this)
                Current = null;
        }

        private void Update()
        {
            if (AcceptsInput())
                ReadInput();
            else
            {
                Motor.SetMoveInput(0f);
                Motor.SetJumpHeld(false);
            }
            StateMachine.Tick();
        }

        private void FixedUpdate()
        {
            Motor.Step(Time.fixedDeltaTime);
            StateMachine.FixedTick();
        }

        private bool AcceptsInput()
        {
            GameManager game = GameManager.Instance;
            bool paused = game != null && game.State == GameState.Paused;
            return InputEnabled && !paused && IsAlive;
        }

        private void ReadInput()
        {
            Motor.SetMoveInput(StateMachine.IsInLocomotion ? input.MoveX : 0f);
            Motor.SetJumpHeld(input.JumpHeld);

            if (input.JumpPressedThisFrame)
            {
                // Jump cancels a disguise (Decision 16), then jumps as soon as control is back.
                if (IsDisguised)
                    StateMachine.ReturnToLocomotion();
                Motor.QueueJump();
            }
            if (input.DisguisePressedThisFrame)
                ToggleDisguise();
            if (input.DashPressedThisFrame)
                TryDash();
            if (input.ShurikenPressedThisFrame)
                TryThrowShuriken();
        }

        // ---------- Skills (PRD 6.1 "Skill Usage Rules") ----------

        /// <summary>Allowed on the ground and in the air; not while dashing, disguised, hurt or dead.</summary>
        public bool TryThrowShuriken()
        {
            if (!StateMachine.IsInLocomotion || !Shuriken.TryThrow())
                return false;
            Animator.PlayThrow();
            return true;
        }

        /// <summary>Allowed on the ground and in the air; not while disguised, hurt or dead.</summary>
        public bool TryDash()
        {
            if (!StateMachine.IsInLocomotion || !Dash.TryBegin())
                return false;
            StateMachine.ChangeState(PlayerStateId.Dash);
            return true;
        }

        /// <summary>Starts a disguise on the ground, or cancels the current one.</summary>
        public bool ToggleDisguise()
        {
            if (IsDisguised)
            {
                StateMachine.ReturnToLocomotion();
                return true;
            }

            PlayerStateId state = StateMachine.CurrentId;
            bool standing = state == PlayerStateId.Idle || state == PlayerStateId.Run;
            if (!standing || !Motor.IsGrounded || !Disguise.CanBegin)
                return false;
            StateMachine.ChangeState(PlayerStateId.Disguise);
            return true;
        }

        // ---------- Hits, death and respawn ----------

        /// <summary>Pushes the player away from the hit and takes control away briefly.</summary>
        public void Knockback(Vector2 hitDirection, GameObject source)
        {
            float side = Mathf.Sign(hitDirection.x);
            if (Mathf.Approximately(hitDirection.x, 0f))
                side = source != null && source.transform.position.x > transform.position.x ? -1f : 1f;

            Vector2 knockback = Health.Config.KnockbackVelocity;
            StateMachine.ChangeState(PlayerStateId.Hurt);
            Motor.SetVelocity(new Vector2(side * knockback.x, knockback.y));
        }

        public void Die()
        {
            if (respawn != null)
            {
                StopCoroutine(respawn);
                respawn = null;
            }
            StateMachine.ChangeState(PlayerStateId.Dead);
        }

        /// <summary>Brings the player back at <paramref name="position"/> with a moment of protection.</summary>
        public void RespawnAt(Vector3 position, float invincibility, float delay = 0f)
        {
            if (respawn != null)
                StopCoroutine(respawn);
            respawn = StartCoroutine(RespawnRoutine(position, invincibility, delay));
        }

        private IEnumerator RespawnRoutine(Vector3 position, float invincibility, float delay)
        {
            if (delay > 0f)
                yield return new WaitForSeconds(delay);

            StateMachine.ChangeState(PlayerStateId.Idle);
            Motor.Teleport(position);
            Health.ClearInvincibility();
            Health.GrantInvincibility(invincibility, blink: true);
            respawn = null;
            GameEvents.RaisePlayerRespawned();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Current = null;
    }
}
