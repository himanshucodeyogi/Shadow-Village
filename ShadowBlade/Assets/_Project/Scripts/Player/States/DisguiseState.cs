using Game.Enemies;
using Game.Player.Skills;
using UnityEngine;

namespace Game.Player.States
{
    /// <summary>
    /// Disguise (PRD 6.1, Decision 3): a log that can't move; enemies stop seeing the player.
    /// Ends after its duration or when cancelled with Disguise or Jump.
    /// Higher skill tiers release a blinding smoke stun wave on exit.
    /// </summary>
    public class DisguiseState : PlayerState
    {
        private readonly PlayerStateMachine machine;
        private readonly PlayerController player;
        private float elapsed;

        public DisguiseState(PlayerStateMachine machine, PlayerController player) : base(PlayerStateId.Disguise)
        {
            this.machine = machine;
            this.player = player;
        }

        public override void Enter()
        {
            elapsed = 0f;
            player.Motor.ControlEnabled = false;
            player.Disguise.Begin();
        }

        public override void FixedTick()
        {
            elapsed += Time.fixedDeltaTime;
            if (elapsed >= player.Disguise.Duration)
                machine.ReturnToLocomotion();
        }

        public override void Exit()
        {
            player.Motor.ControlEnabled = true;
            player.Disguise.End();

            if (SkillProgressionSystem.HasSmokeStun)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(player.transform.position, SkillProgressionSystem.SmokeStunRadius, player.EnemyMask);
                foreach (Collider2D hit in hits)
                {
                    if (hit.TryGetComponent(out EnemyBase enemy))
                        enemy.Stagger();
                }
            }
        }
    }
}
