namespace Game.Player.States
{
    /// <summary>
    /// Base for player states (PRD 8.5): Enter / Tick / FixedTick / Exit.
    /// Tick runs every frame, FixedTick every physics step after the motor has moved.
    /// </summary>
    public abstract class PlayerState
    {
        protected PlayerState(PlayerStateId id)
        {
            Id = id;
        }

        public PlayerStateId Id { get; }

        public virtual void Enter() { }

        public virtual void Exit() { }

        public virtual void Tick() { }

        public virtual void FixedTick() { }
    }
}
