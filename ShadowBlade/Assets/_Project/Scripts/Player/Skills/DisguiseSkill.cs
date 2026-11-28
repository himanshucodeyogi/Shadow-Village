using Game.Core;

namespace Game.Player.Skills
{
    /// <summary>
    /// Disguise / Camouflage (PRD 6.1, Decisions 3 and 16): the player turns into a log and can't
    /// move, enemies stop seeing them, and the cooldown starts only when the disguise ends.
    /// The state itself lives in DisguiseState.
    /// </summary>
    public class DisguiseSkill : SkillBase
    {
        private bool active;

        public override SkillId Id => SkillId.Disguise;

        protected override float CooldownDuration => SkillProgressionSystem.GetDisguiseCooldown(config);

        public float Duration => SkillProgressionSystem.GetDisguiseDuration(config);

        public bool CanBegin => IsReady && !active;

        public void Begin()
        {
            active = true;
            GameEvents.RaiseSkillUsed(Id);
        }

        public void End()
        {
            if (!active)
                return;
            active = false;
            StartCooldown();
        }
    }
}
