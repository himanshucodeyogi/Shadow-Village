using Game.Player;
using Game.Player.Skills;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Dark radial overlay on a skill button that shrinks as the cooldown runs out (PRD 6.7 HUD
    /// "skill cooldown buttons").
    /// </summary>
    public class SkillCooldownDisplay : MonoBehaviour
    {
        [SerializeField] private SkillId skill;
        [SerializeField] private Image overlay;

        private void Update()
        {
            PlayerController player = PlayerController.Current;
            SkillBase source = player == null ? null : skill switch
            {
                SkillId.Shuriken => player.Shuriken,
                SkillId.DashSlash => player.Dash,
                _ => player.Disguise,
            };
            overlay.fillAmount = source == null ? 0f : 1f - source.CooldownProgress;
        }
    }
}
