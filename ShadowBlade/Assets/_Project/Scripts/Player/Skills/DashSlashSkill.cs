using Game.Core;
using Game.Data;

namespace Game.Player.Skills
{
    /// <summary>
    /// Katana Dash Slash (PRD 6.1): a fast horizontal dash with brief invincibility that kills
    /// every enemy in its path, shield or not. The movement itself lives in DashState.
    /// </summary>
    public class DashSlashSkill : SkillBase
    {
        public override SkillId Id => SkillId.DashSlash;

        protected override float CooldownDuration => SkillProgressionSystem.GetDashCooldown(config);

        public SkillsConfig Config => config;

        /// <summary>Starts the cooldown; returns false when still cooling down.</summary>
        public bool TryBegin()
        {
            if (!IsReady)
                return false;

            StartCooldown();
            GameEvents.RaiseSkillUsed(Id);
            return true;
        }
    }
}
