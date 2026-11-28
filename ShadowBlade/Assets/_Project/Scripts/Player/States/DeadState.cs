using Game.Core;

namespace Game.Player.States
{
    /// <summary>
    /// Dead (PRD 6.1): out of the physics simulation and hidden until
    /// <see cref="PlayerController.RespawnAt"/> brings the player back.
    /// </summary>
    public class DeadState : PlayerState
    {
        private readonly PlayerController player;

        public DeadState(PlayerController player) : base(PlayerStateId.Dead)
        {
            this.player = player;
        }

        public override void Enter()
        {
            player.Motor.ControlEnabled = false;
            player.Motor.SetSimulated(false);
            GameEvents.RaisePlayerDied();
        }

        public override void Exit()
        {
            player.Motor.SetSimulated(true);
            player.Motor.ControlEnabled = true;
        }
    }
}
