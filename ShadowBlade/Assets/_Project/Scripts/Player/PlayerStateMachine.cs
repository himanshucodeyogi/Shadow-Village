using System;
using System.Collections.Generic;
using Game.Player.States;

namespace Game.Player
{
    /// <summary>
    /// Owns the player states (PRD 6.1, 8.5) and switches between them.
    /// Plain C# object created and driven by <see cref="PlayerController"/>.
    /// </summary>
    public class PlayerStateMachine
    {
        private static readonly PlayerStateId[] LocomotionIds =
        {
            PlayerStateId.Idle, PlayerStateId.Run, PlayerStateId.Jump, PlayerStateId.Fall, PlayerStateId.DoubleJump,
        };

        private readonly Dictionary<PlayerStateId, PlayerState> states = new();
        private readonly PlayerMotor motor;

        public PlayerStateMachine(PlayerController player)
        {
            motor = player.Motor;
            foreach (PlayerStateId id in LocomotionIds)
                states[id] = new LocomotionState(id, this, motor);
            states[PlayerStateId.Dash] = new DashState(this, player);
            states[PlayerStateId.Disguise] = new DisguiseState(this, player);
            states[PlayerStateId.Hurt] = new HurtState(this, player);
            states[PlayerStateId.Dead] = new DeadState(player);

            motor.Jumped += () => EnterFromLocomotion(PlayerStateId.Jump);
            motor.DoubleJumped += () => EnterFromLocomotion(PlayerStateId.DoubleJump);

            Current = states[PlayerStateId.Idle];
            Current.Enter();
        }

        /// <summary>Raised with (previous, next) after every state change.</summary>
        public event Action<PlayerStateId, PlayerStateId> StateChanged;

        public PlayerState Current { get; private set; }

        public PlayerStateId CurrentId => Current.Id;

        /// <summary>True in Idle, Run, Jump, Fall and DoubleJump — the states with normal control.</summary>
        public bool IsInLocomotion => Current is LocomotionState;

        public void ChangeState(PlayerStateId id)
        {
            if (Current.Id == id)
                return;

            PlayerState previous = Current;
            previous.Exit();
            Current = states[id];
            Current.Enter();
            StateChanged?.Invoke(previous.Id, id);
        }

        /// <summary>Leaves a special state (dash, disguise, hurt, dead) for whatever the motor is doing now.</summary>
        public void ReturnToLocomotion() => ChangeState(LocomotionState.Resolve(motor, PlayerStateId.Fall));

        public void Tick() => Current.Tick();

        public void FixedTick() => Current.FixedTick();

        private void EnterFromLocomotion(PlayerStateId id)
        {
            if (IsInLocomotion)
                ChangeState(id);
        }
    }
}
