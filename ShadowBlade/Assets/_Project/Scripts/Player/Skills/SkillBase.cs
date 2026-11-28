using Game.Data;
using UnityEngine;

namespace Game.Player.Skills
{
    /// <summary>
    /// Shared skill plumbing (PRD 8.5): cooldown timer, readiness and the 0–1 progress that the
    /// HUD cooldown fill shows.
    /// </summary>
    public abstract class SkillBase : MonoBehaviour
    {
        [SerializeField] protected SkillsConfig config;

        private float readyTime;

        public abstract SkillId Id { get; }

        protected abstract float CooldownDuration { get; }

        public bool IsReady => Time.time >= readyTime;

        /// <summary>0 right after use, 1 when ready again.</summary>
        public float CooldownProgress
        {
            get
            {
                if (CooldownDuration <= 0f)
                    return 1f;
                return 1f - Mathf.Clamp01((readyTime - Time.time) / CooldownDuration);
            }
        }

        protected void StartCooldown() => readyTime = Time.time + CooldownDuration;

        public void ResetCooldown() => readyTime = 0f;
    }
}
