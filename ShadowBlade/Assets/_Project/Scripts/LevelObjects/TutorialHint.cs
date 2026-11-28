using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.LevelObjects
{
    /// <summary>
    /// Tutorial hint zone (PRD 6.6, 8.8): shows a short instruction on the HUD while the player is
    /// inside, worded for touch or keyboard depending on the device. Level 1 only.
    /// </summary>
    public class TutorialHint : PlayerTrigger
    {
        [SerializeField, TextArea] private string keyboardText;
        [SerializeField, TextArea] private string touchText;

        private string Text => Application.isMobilePlatform && !string.IsNullOrEmpty(touchText) ? touchText : keyboardText;

        protected override void OnPlayerEnter(PlayerController player) => GameEvents.RaiseHintShown(Text);

        protected override void OnPlayerExit(PlayerController player) => GameEvents.RaiseHintHidden();
    }
}
