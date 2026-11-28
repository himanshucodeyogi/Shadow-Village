using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Game Over (PRD 6.7): this run's coins, gems and scrolls, then Retry or Level Select.</summary>
    public class GameOverScreen : MonoBehaviour
    {
        [SerializeField] private UiPanel panel;
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button levelSelectButton;

        private void Awake()
        {
            retryButton.onClick.AddListener(() => LevelManager.Current.Retry());
            levelSelectButton.onClick.AddListener(() => LevelManager.Current.QuitToLevelSelect());
        }

        private void OnEnable() => GameEvents.GameOver += Show;

        private void OnDisable() => GameEvents.GameOver -= Show;

        private void Show()
        {
            LevelManager level = LevelManager.Current;
            statsText.text = RunStats.Format(level);
            panel.Show();
        }
    }
}
