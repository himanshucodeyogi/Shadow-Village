using UnityEngine;

namespace Game.Player.States
{
    /// <summary>
    /// Shared implementation of Idle, Run, Jump, Fall and DoubleJump. Which of them is active
    /// follows directly from the motor, so all their transitions live in one place.
    /// Jump and DoubleJump are entered from the motor's jump events (see <see cref="PlayerStateMachine"/>).
    /// </summary>
    public class LocomotionState : PlayerState
    {
        private const float RunSpeedThreshold = 0.1f;
        private const float RunInputThreshold = 0.01f;

        private readonly PlayerStateMachine machine;
        private readonly PlayerMotor motor;

        public LocomotionState(PlayerStateId id, PlayerStateMachine machine, PlayerMotor motor) : base(id)
        {
            this.machine = machine;
            this.motor = motor;
        }

        public override void FixedTick()
        {
            machine.ChangeState(Resolve(motor, Id));
        }

        /// <summary>The locomotion state the motor is in, given the state the player is coming from.</summary>
        public static PlayerStateId Resolve(PlayerMotor motor, PlayerStateId current)
        {
            if (motor.IsGrounded)
            {
                bool running = Mathf.Abs(motor.Velocity.x) > RunSpeedThreshold || Mathf.Abs(motor.MoveInput) > RunInputThreshold;
                return running ? PlayerStateId.Run : PlayerStateId.Idle;
            }

            // A jump lasts while rising; after the peak the player is falling.
            bool rising = motor.Velocity.y > 0f;
            if (rising && (current == PlayerStateId.Jump || current == PlayerStateId.DoubleJump))
                return current;

            return PlayerStateId.Fall;
        }
    }
}
