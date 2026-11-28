using System.Collections.Generic;
using Game.Combat;
using Game.Data;
using Game.Player.Skills;
using UnityEngine;

namespace Game.Player.States
{
    /// <summary>
    /// Katana Dash Slash (PRD 6.1): a fixed-speed horizontal dash with gravity off and i-frames;
    /// every enemy in the hit box is cut once. Leaves at run speed so it flows into running.
    /// </summary>
    public class DashState : PlayerState
    {
        private const float AfterimageInterval = 0.035f;

        private readonly HashSet<IDamageable> hitThisDash = new();
        private readonly PlayerStateMachine machine;
        private readonly PlayerController player;

        private float elapsed;
        private float nextAfterimage;
        private int direction;

        public DashState(PlayerStateMachine machine, PlayerController player) : base(PlayerStateId.Dash)
        {
            this.machine = machine;
            this.player = player;
        }

        private SkillsConfig Config => player.Dash.Config;
        private float DashDistance => SkillProgressionSystem.GetDashDistance(Config);
        private float DashDuration => Config.DashDuration;
        private float DashSpeed => DashDistance / DashDuration;
        private Vector2 DashHitSize => SkillProgressionSystem.GetDashHitSize(Config);

        public override void Enter()
        {
            elapsed = 0f;
            nextAfterimage = 0f;
            direction = player.Motor.Facing;
            hitThisDash.Clear();

            player.Health.GrantInvincibility(Config.DashInvincibility, blink: false);
            player.Motor.OverrideVelocity(new Vector2(direction * DashSpeed, 0f));
        }

        public override void Tick()
        {
            if (Time.time >= nextAfterimage)
            {
                player.Animator.SpawnAfterimage();
                nextAfterimage = Time.time + AfterimageInterval;
            }
        }

        public override void FixedTick()
        {
            elapsed += Time.fixedDeltaTime;

            Vector2 center = (Vector2)player.transform.position + new Vector2(direction * 0.3f, 0.9f);
            var hit = new HitInfo(player.gameObject, new Vector2(direction, 0f), HitType.DashSlash);
            int previousHitCount = hitThisDash.Count;
            HitQuery.HitBox(center, DashHitSize, player.EnemyMask, hit, hitThisDash);

            if (hitThisDash.Count > previousHitCount)
            {
                player.GetComponent<PlayerCharacterFX>()?.OnEnemyCut(center);
                if (SkillProgressionSystem.HasDashResetOnKill)
                {
                    player.Dash.ResetCooldown();
                }
            }

            if (elapsed >= DashDuration)
                machine.ReturnToLocomotion();
        }

        public override void Exit()
        {
            player.Motor.ClearVelocityOverride();
            player.Motor.SetVelocity(new Vector2(direction * player.Motor.Config.MaxRunSpeed, 0f));
        }
    }
}
