using Game.Audio;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Gunner / Dart Thrower (PRD 6.3): stationary on a tower; once it sees the player it aims
    /// and fires a dart every <c>attackCooldown</c> seconds (2 s) after a short wind-up.
    /// </summary>
    public class GunnerAI : EnemyBase
    {
        private const int PoolPrewarm = 2;
        private const float RecoilTime = 0.2f;
        private static readonly Vector2 PlayerChestOffset = new(0f, 1f);

        [SerializeField] private Projectile dartPrefab;
        [Tooltip("Where darts leave the blowgun, relative to the feet when facing right.")]
        [SerializeField] private Vector2 muzzleOffset = new(0.6f, 1.0f);

        private ProjectilePool pool;
        private float nextShotTime;
        private bool fired;

        protected override void Awake()
        {
            base.Awake();
            pool = new ProjectilePool(dartPrefab, PoolPrewarm);
        }

        private void OnDestroy() => pool?.Clear();

        protected override void Patrol() => StopMoving();

        protected override void OnEnterState(EnemyState state)
        {
            if (state == EnemyState.Attack)
                fired = false;
        }

        protected override void TickAlert()
        {
            if (Time.time >= nextShotTime)
                Enter(EnemyState.Attack);
        }

        protected override void TickAttack()
        {
            float windUp = IsHardMode ? config.AttackWindUp * 0.75f : config.AttackWindUp;
            if (StateTime < windUp)
            {
                ShowWindUp(windUp > 0f ? StateTime / windUp : 1f);
                return;
            }

            if (!fired)
            {
                fired = true;
                Fire();
                ShowStrike();
            }
            if (StateTime >= windUp + RecoilTime)
                Enter(EnemyState.Alert);
        }

        private void Fire()
        {
            if (Target == null)
                return;

            Vector2 muzzle = (Vector2)transform.position + new Vector2(muzzleOffset.x * Facing, muzzleOffset.y);
            Vector2 aim = ((Vector2)Target.transform.position + PlayerChestOffset - muzzle).normalized;
            float speed = IsHardMode ? config.ProjectileSpeed * 1.3f : config.ProjectileSpeed;
            float cooldown = IsHardMode ? config.AttackCooldown * 0.7f : config.AttackCooldown;
            pool.Fire(muzzle, aim * speed, config.ProjectileRange, gameObject);
            nextShotTime = Time.time + cooldown;
            GameEvents.RaiseSfx(SfxId.DartThrow);
        }
    }
}
