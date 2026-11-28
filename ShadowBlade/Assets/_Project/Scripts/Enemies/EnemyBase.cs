using System.Collections;
using System.Collections.Generic;
using Game.CameraFX;
using Game.Combat;
using Game.Core;
using Game.Data;
using Game.Player;
using Game.Utils;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Shared enemy behaviour (PRD 6.3, 8.6): the PATROL → ALERT → ATTACK state machine, vision,
    /// patrolling edge to edge, the shield block and death. Types override Alert and Attack.
    /// Regular enemies die in one hit (Decision 2); the boss absorbs hits with its health bar.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(VisionCone))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        private const float DeathFadeTime = 0.6f;
        private const float AlertIconTime = 0.6f;
        private const float WallCheckDistance = 0.6f;
        private const float LedgeCheckDistance = 0.8f;
        private static readonly Color TelegraphColor = new(1f, 0.45f, 0.45f);

        [SerializeField] protected EnemyConfig config;
        [SerializeField] private EnemyShield shield;
        [Tooltip("-1 = starts facing left, 1 = right.")]
        [SerializeField] private int startFacing = -1;
        [SerializeField] protected LayerMask groundMask;
        [SerializeField] protected LayerMask playerMask;

        [Header("Visuals")]
        [Tooltip("Flipped to face left/right and nudged for wind-ups and lunges.")]
        [SerializeField] protected Transform visualRoot;
        [SerializeField] protected SpriteRenderer bodySprite;
        [Tooltip("Resting tint of the body sprite (the boss is darker red).")]
        [SerializeField] private Color bodyColor = Color.white;
        [SerializeField] private GameObject alertIcon;
        [SerializeField] private GameObject deathVfx;
        [SerializeField, Min(0f)] private float killHitStop = 0.06f;
        [SerializeField, Min(0f)] private float killShake = 0.5f;

        private float lastSeenTime = float.NegativeInfinity;

        protected Rigidbody2D Body { get; private set; }
        protected VisionCone Vision { get; private set; }
        protected Vector2 StartPosition { get; private set; }
        protected float StateTime { get; private set; }
        protected static PlayerController Target => PlayerController.Current;

        public EnemyConfig Config => config;
        public EnemyState State { get; private set; } = EnemyState.Patrol;
        public int Facing { get; protected set; }

        /// <summary>Which attack pose to show; idle/walk otherwise (see <see cref="EnemyAnimator"/>).</summary>
        public EnemyPose Pose { get; private set; }

        public bool IsMoving => Body.bodyType == RigidbodyType2D.Dynamic && Mathf.Abs(Body.linearVelocity.x) > 0.1f;
        protected bool IsHardMode => LevelManager.Current != null && LevelManager.Current.IsHardMode;
        protected float EffectiveReactionDelay => IsHardMode ? config.ReactionDelay * 0.65f : config.ReactionDelay;
        protected float EffectivePatrolSpeed => IsHardMode ? config.PatrolSpeed * 1.2f : config.PatrolSpeed;
        protected float EffectiveAlertSpeed => IsHardMode ? config.AlertSpeed * 1.25f : config.AlertSpeed;

        protected virtual void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            if (IsHardMode)
                bodyColor = new Color(1f, 0.55f, 0.55f, 1f);
            if (bodySprite != null)
                bodySprite.color = bodyColor;
            Vision = GetComponent<VisionCone>();
            Facing = startFacing >= 0 ? 1 : -1;
            StartPosition = transform.position;
            if (alertIcon != null)
                alertIcon.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (State == EnemyState.Dead)
                return;

            StateTime += Time.fixedDeltaTime;
            bool seesPlayer = Vision.CanSee(Target, Facing, config.VisionRange, config.VisionAngle);
            if (seesPlayer)
                lastSeenTime = Time.time;

            switch (State)
            {
                case EnemyState.Patrol:
                    Patrol();
                    if (seesPlayer)
                        Enter(EnemyState.Alert);
                    break;
                case EnemyState.Alert:
                    if (HasLostTarget())
                    {
                        Enter(EnemyState.Patrol);
                        break;
                    }
                    FaceTarget();
                    if (StateTime >= EffectiveReactionDelay)
                        TickAlert();
                    else
                        StopMoving();
                    break;
                case EnemyState.Attack:
                    TickAttack();
                    break;
                case EnemyState.Hurt:
                    StopMoving();
                    if (StateTime >= config.StaggerTime)
                        Enter(EnemyState.Alert);
                    break;
            }
        }

        private void LateUpdate()
        {
            if (visualRoot != null)
            {
                Vector3 scale = visualRoot.localScale;
                visualRoot.localScale = new Vector3(Mathf.Abs(scale.x) * Facing, scale.y, scale.z);
            }
            if (alertIcon != null)
                alertIcon.SetActive(State == EnemyState.Alert && StateTime < AlertIconTime);
        }

        // ---------- State plumbing ----------

        protected void Enter(EnemyState state)
        {
            State = state;
            StateTime = 0f;
            ResetPose();
            OnEnterState(state);
        }

        protected virtual void OnEnterState(EnemyState state) { }

        /// <summary>Alert behaviour once the reaction delay is over: close in, aim, decide to attack.</summary>
        protected abstract void TickAlert();

        protected abstract void TickAttack();

        // PRD 6.3 + Decision 3: disguise makes alert enemies give up immediately.
        private bool HasLostTarget()
        {
            return Target == null || !Target.IsAlive || Target.IsDisguised
                   || Time.time - lastSeenTime > config.LoseSightTimeout;
        }

        // ---------- Movement helpers ----------

        protected virtual void Patrol()
        {
            if (ShouldTurnOnPatrol())
                Facing = -Facing;
            SetVelocityX(Facing * EffectivePatrolSpeed);
        }

        private bool ShouldTurnOnPatrol()
        {
            float fromStart = (transform.position.x - StartPosition.x) * Facing;
            bool reachedEnd = config.PatrolDistance > 0f && fromStart >= config.PatrolDistance;
            return reachedEnd || IsBlockedAhead();
        }

        /// <summary>A wall in front, or no ground in front (never walks off a ledge).</summary>
        protected bool IsBlockedAhead()
        {
            Vector2 position = transform.position;
            bool wall = Physics2D.Raycast(position + new Vector2(0f, 0.5f), new Vector2(Facing, 0f), WallCheckDistance, groundMask);
            bool ground = Physics2D.Raycast(position + new Vector2(Facing * 0.55f, 0.2f), Vector2.down, LedgeCheckDistance, groundMask);
            return wall || !ground;
        }

        protected void FaceTarget()
        {
            if (Target == null)
                return;
            float dx = Target.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.05f)
                Facing = dx > 0f ? 1 : -1;
        }

        protected void SetVelocityX(float x)
        {
            if (Body.bodyType == RigidbodyType2D.Dynamic)
                Body.linearVelocity = new Vector2(x, Body.linearVelocity.y);
        }

        protected void StopMoving() => SetVelocityX(0f);

        // ---------- Attack helpers ----------

        /// <summary>Wind-up telegraph: leans back and reddens over <paramref name="progress"/> 0..1.</summary>
        protected void ShowWindUp(float progress)
        {
            Pose = EnemyPose.WindUp;
            if (visualRoot != null)
                visualRoot.localPosition = new Vector3(-0.15f * progress * Facing, 0f, 0f);
            if (bodySprite != null)
                bodySprite.color = Color.Lerp(bodyColor, TelegraphColor, progress);
        }

        protected void ShowStrike()
        {
            Pose = EnemyPose.Strike;
            if (visualRoot != null)
                visualRoot.localPosition = new Vector3(0.25f * Facing, 0f, 0f);
            if (bodySprite != null)
                bodySprite.color = bodyColor;
        }

        protected void ResetPose()
        {
            Pose = EnemyPose.Neutral;
            if (visualRoot != null)
                visualRoot.localPosition = Vector3.zero;
            if (bodySprite != null)
                bodySprite.color = bodyColor;
        }

        // ---------- Damage ----------

        public HitResult TakeHit(in HitInfo hit)
        {
            if (State == EnemyState.Dead)
                return HitResult.Ignored;

            if (shield != null && DamageRules.IsBlockedByShield(hit.Type, Facing, hit.Direction))
            {
                shield.PlayBlock((Vector2)transform.position + new Vector2(Facing * 0.5f, 1f));
                GameEvents.RaiseShieldBlocked();
                lastSeenTime = Time.time;
                Enter(EnemyState.Hurt);
                return HitResult.Blocked;
            }

            if (AbsorbHit(hit))
                return HitResult.Applied;

            Die();
            return HitResult.Applied;
        }

        /// <summary>An unblocked hit landed. Return true to survive it (enemies with health).</summary>
        protected virtual bool AbsorbHit(in HitInfo hit) => false;

        /// <summary>Called once, right after the enemy dies.</summary>
        protected virtual void OnDied() { }

        public void Stagger()
        {
            if (State == EnemyState.Dead)
                return;
            Enter(EnemyState.Hurt);
        }

        private void Die()
        {
            Enter(EnemyState.Dead);
            foreach (Collider2D collider in GetComponentsInChildren<Collider2D>())
                collider.enabled = false;
            Body.simulated = false;

            VfxPool.Spawn(deathVfx, (Vector2)transform.position + new Vector2(0f, 0.9f));
            if (GameManager.Instance != null)
                GameManager.Instance.HitStop(killHitStop);
            CameraShake.Shake(killShake);
            GameEvents.RaiseEnemyKilled();
            OnDied();
            StartCoroutine(FadeOutAndDestroy());
        }

        private IEnumerator FadeOutAndDestroy()
        {
            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
            for (float t = 0f; t < DeathFadeTime; t += Time.deltaTime)
            {
                float alpha = 1f - t / DeathFadeTime;
                foreach (SpriteRenderer renderer in renderers)
                {
                    Color color = renderer.color;
                    color.a = alpha;
                    renderer.color = color;
                }
                yield return null;
            }
            Destroy(gameObject);
        }

        protected int HitPlayerInBox(Vector2 center, Vector2 size, HashSet<IDamageable> alreadyHit)
        {
            var hit = new HitInfo(gameObject, new Vector2(Facing, 0f), HitType.EnemyMelee);
            return HitQuery.HitBox(center, size, playerMask, hit, alreadyHit);
        }
    }
}
