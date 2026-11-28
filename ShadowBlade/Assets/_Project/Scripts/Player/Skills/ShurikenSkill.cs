using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Player.Skills
{
    /// <summary>
    /// Shuriken Throw (PRD 6.1): a spinning projectile thrown in the facing direction.
    /// Kills Spearman and Gunner, is blocked by the Swordsman's shield from the front, and
    /// activates shuriken switches.
    /// </summary>
    public class ShurikenSkill : SkillBase
    {
        private const int PoolPrewarm = 6;

        [SerializeField] private Projectile shurikenPrefab;
        [Tooltip("Where the shuriken leaves the hand, relative to the feet when facing right.")]
        [SerializeField] private Vector2 throwOffset = new(0.5f, 1.15f);

        private PlayerMotor motor;
        private ProjectilePool pool;

        public override SkillId Id => SkillId.Shuriken;

        protected override float CooldownDuration => SkillProgressionSystem.GetShurikenCooldown(config);

        private void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            pool = new ProjectilePool(shurikenPrefab, PoolPrewarm);
        }

        private void OnDestroy() => pool?.Clear();

        public bool TryThrow()
        {
            if (!IsReady)
                return false;

            int facing = motor.Facing;
            Vector2 origin = (Vector2)transform.position + new Vector2(throwOffset.x * facing, throwOffset.y);
            int count = SkillProgressionSystem.GetShurikenCount(config);
            float speed = SkillProgressionSystem.GetShurikenSpeed(config);
            float[] angles = SkillProgressionSystem.GetShurikenAngles(count);

            for (int i = 0; i < angles.Length; i++)
            {
                float angle = angles[i];
                Vector2 dir = Quaternion.Euler(0f, 0f, facing > 0 ? angle : -angle) * new Vector2(facing * speed, 0f);
                pool.Fire(origin, dir, config.ShurikenRange, gameObject);
            }

            StartCooldown();
            GameEvents.RaiseSkillUsed(Id);
            return true;
        }
    }
}
