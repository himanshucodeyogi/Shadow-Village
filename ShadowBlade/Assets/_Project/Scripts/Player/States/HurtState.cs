using UnityEngine;

namespace Game.Player.States
{
    /// <summary>
    /// Knocked back by an enemy hit (PRD 6.1): no control for a short moment, then back to normal
    /// movement in place. The knockback velocity is set by <see cref="PlayerController.Knockback"/>.
    /// </summary>
    public class HurtState : PlayerState
    {
        private readonly PlayerStateMachine machine;
        private readonly PlayerController player;
        private float elapsed;

        public HurtState(PlayerStateMachine machine, PlayerController player) : base(PlayerStateId.Hurt)
        {
            this.machine = machine;
            this.player = player;
        }

        public override void Enter()
        {
            elapsed = 0f;
            player.Motor.ControlEnabled = false;
        }

        public override void FixedTick()
        {
            elapsed += Time.fixedDeltaTime;
            if (elapsed >= player.Health.Config.ControlLockAfterHit)
                machine.ReturnToLocomotion();
        }

        public override void Exit()
        {
            player.Motor.ControlEnabled = true;
        }
    }
}
