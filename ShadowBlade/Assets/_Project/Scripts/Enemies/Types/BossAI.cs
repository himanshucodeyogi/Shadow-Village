using System.Collections.Generic;
using Game.Audio;
using Game.Combat;
using Game.Core;
using Game.LevelObjects;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// The Shadow Shogun, Level 5's boss. A big shieldless samurai with a health bar: it chases the
    /// player and cuts with a wide, telegraphed slash, and from range it throws a fan of darts.
    /// Below half health it gets faster and throws more darts. Shurikens take 1 health, the dash
    /// slash takes 2. While it stands (not attacking) a hit staggers it briefly. When it falls,
    /// the arena's exit gate opens.
    /// </summary>
    public class BossAI : EnemyBase
    {
        private enum Move
        {
            Slash,
            Volley,
        }

        private const int PoolPrewarm = 6;
        private const float RecoilTime = 0.4f;
        private const float MaxHeightDifference = 2.5f;
        private const float MinVolleyDistance = 3.5f;
        private const float HitFlashTime = 0.12f;
        private static readonly Vector2 PlayerChestOffset = new(0f, 1f);
        private static readonly Color HitFlashColor = Color.white;

        [Header("Health")]
        [SerializeField, Min(1)] private int maxHealth = 12;
        [SerializeField, Min(1)] private int dashDamage = 2;
        [Tooltip("After a hit, further hits are ignored for this long (one dash = one hit).")]
        [SerializeField, Min(0f)] private float hitInvulnerability = 0.4f;
        [Tooltip("Scaled along x as health drops; its parent should not flip with the boss.")]
        [SerializeField] private Transform healthFill;
        [SerializeField] private GameObject healthBar;

        [Header("Slash")]
        [SerializeField] private Vector2 slashSize = new(2.6f, 2.6f);

        [Header("Dart volley")]
        [SerializeField] private Projectile dartPrefab;
        [SerializeField] private Vector2 muzzleOffset = new(0.9f, 1.9f);
        [SerializeField, Min(0f)] private float volleyCooldown = 4.5f;
        [SerializeField, Min(1)] private int volleyDarts = 3;
        [SerializeField, Min(1)] private int enragedVolleyDarts = 5;
        [Tooltip("Degrees between neighbouring darts in a volley.")]
        [SerializeField, Min(0f)] private float volleySpread = 10f;

        [Header("Enraged (below half health)")]
        [SerializeField, Min(1f)] private float enragedSpeedMultiplier = 1.4f;
        [Tooltip("Wind-ups and cooldowns are multiplied by this when enraged.")]
        [SerializeField, Range(0.3f, 1f)] private float enragedTimeMultiplier = 0.75f;

        [Tooltip("How far the boss follows the player from where it started, so it stays in its arena.")]
        [SerializeField, Min(0f)] private float leashDistance = 26f;

        [Tooltip("Opened when the boss dies.")]
        [SerializeField] private Gate exitGate;

        private readonly HashSet<IDamageable> hitThisAttack = new();
        private ProjectilePool pool;
        private Move move;
        private bool struck;
        private float nextVolleyTime;
        private float invulnerableUntil;
        private float flashUntil;
        private bool flashing;
        private float fullFillWidth;
        private Vector3 fillStart;

        public int Health { get; private set; }
        public int MaxHealth => maxHealth;
        public bool IsEnraged => Health * 2 <= maxHealth;

        private float TimeScale => IsEnraged ? enragedTimeMultiplier : 1f;

        protected override void Awake()
        {
            base.Awake();
            Health = maxHealth;
            pool = new ProjectilePool(dartPrefab, PoolPrewarm);
            if (healthFill != null)
            {
                fullFillWidth = healthFill.localScale.x;
                fillStart = healthFill.localPosition;
            }
            // Gives the player a moment in the arena before the first volley.
            nextVolleyTime = Time.time + volleyCooldown * 0.5f;
        }

        private void OnDestroy() => pool?.Clear();

        private void Update()
        {
            if (bodySprite == null || State == EnemyState.Dead)
                return;

            bool flash = Time.time < flashUntil;
            if (flash)
                bodySprite.color = HitFlashColor;
            else if (flashing && Pose == EnemyPose.Strike)
                ShowStrike();
            else if (flashing && Pose == EnemyPose.Neutral)
                ResetPose();
            flashing = flash;
        }

        protected override void OnEnterState(EnemyState state)
        {
            if (state == EnemyState.Attack)
            {
                hitThisAttack.Clear();
                struck = false;
            }
        }

        // ---------- Behaviour ----------

        protected override void TickAlert()
        {
            Vector2 toPlayer = Target.transform.position - transform.position;
            float distance = Mathf.Abs(toPlayer.x);

            if (distance <= slashSize.x && Mathf.Abs(toPlayer.y) < MaxHeightDifference)
            {
                Begin(Move.Slash);
                return;
            }
            if (Time.time >= nextVolleyTime && distance >= MinVolleyDistance)
            {
                Begin(Move.Volley);
                return;
            }

            float speed = config.AlertSpeed * (IsEnraged ? enragedSpeedMultiplier : 1f);
            bool leashed = (transform.position.x - StartPosition.x) * Facing >= leashDistance;
            if (speed <= 0f || leashed || IsBlockedAhead())
                StopMoving();
            else
                SetVelocityX(Facing * speed);
        }

        private void Begin(Move next)
        {
            move = next;
            StopMoving();
            Enter(EnemyState.Attack);
        }

        protected override void TickAttack()
        {
            StopMoving();
            if (move == Move.Slash)
                TickSlash();
            else
                TickVolley();
        }

        private void TickSlash()
        {
            float windUp = config.AttackWindUp * TimeScale;
            float strikeEnd = windUp + config.AttackActiveTime;

            if (StateTime < windUp)
            {
                ShowWindUp(windUp > 0f ? StateTime / windUp : 1f);
            }
            else if (StateTime < strikeEnd)
            {
                if (!struck)
                {
                    struck = true;
                    ShowStrike();
                    GameEvents.RaiseSfx(SfxId.EnemySwing);
                }
                Vector2 center = (Vector2)transform.position + new Vector2(Facing * slashSize.x * 0.5f, slashSize.y * 0.5f);
                HitPlayerInBox(center, slashSize, hitThisAttack);
            }
            else
            {
                ResetPose();
                if (StateTime >= strikeEnd + config.AttackCooldown * TimeScale)
                    Enter(EnemyState.Alert);
            }
        }

        private void TickVolley()
        {
            float windUp = config.AttackWindUp * TimeScale;
            if (StateTime < windUp)
            {
                ShowWindUp(windUp > 0f ? StateTime / windUp : 1f);
                return;
            }

            if (!struck)
            {
                struck = true;
                FireVolley(IsEnraged ? enragedVolleyDarts : volleyDarts);
                ShowStrike();
            }
            if (StateTime >= windUp + RecoilTime)
                Enter(EnemyState.Alert);
        }

        private void FireVolley(int darts)
        {
            nextVolleyTime = Time.time + volleyCooldown * TimeScale;
            if (Target == null)
                return;

            Vector2 muzzle = (Vector2)transform.position + new Vector2(muzzleOffset.x * Facing, muzzleOffset.y);
            Vector2 aim = ((Vector2)Target.transform.position + PlayerChestOffset - muzzle).normalized;
            for (int i = 0; i < darts; i++)
            {
                float angle = (i - (darts - 1) * 0.5f) * volleySpread;
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * aim;
                pool.Fire(muzzle, direction * config.ProjectileSpeed, config.ProjectileRange, gameObject);
            }
            GameEvents.RaiseSfx(SfxId.DartThrow);
        }

        // ---------- Damage ----------

        protected override bool AbsorbHit(in HitInfo hit)
        {
            if (Time.time < invulnerableUntil)
                return true;

            Health = Mathf.Max(0, Health - (hit.Type == HitType.DashSlash ? dashDamage : 1));
            UpdateHealthBar();
            if (Health <= 0)
                return false;

            invulnerableUntil = Time.time + hitInvulnerability;
            flashUntil = Time.time + HitFlashTime;
            GameEvents.RaiseSfx(SfxId.HitImpact);
            // Super armour mid-attack, so a stagger can't cancel a slash already coming.
            if (State != EnemyState.Attack)
                Enter(EnemyState.Hurt);
            return true;
        }

        private void UpdateHealthBar()
        {
            if (healthFill == null)
                return;
            float fraction = (float)Health / maxHealth;
            Vector3 scale = healthFill.localScale;
            healthFill.localScale = new Vector3(fullFillWidth * fraction, scale.y, scale.z);
            // Keep the bar's left edge fixed while it shrinks.
            healthFill.localPosition = fillStart - new Vector3(fullFillWidth * (1f - fraction) * 0.5f, 0f, 0f);
        }

        protected override void OnDied()
        {
            if (healthBar != null)
                healthBar.SetActive(false);
            if (exitGate != null)
                exitGate.Open();
        }
    }
}
