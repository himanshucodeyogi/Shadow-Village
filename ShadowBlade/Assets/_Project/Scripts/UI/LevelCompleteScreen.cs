using System;
using Game.Core;
using Game.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Level Complete (PRD 6.7, Decision 20): stars earned (= scrolls collected in this level,
    /// max 3), this run's stats, then Next (when the next level exists), Replay or Level Select.
    /// </summary>
    public class LevelCompleteScreen : MonoBehaviour
    {
        private static readonly Color StarOffColor = new(1f, 1f, 1f, 0.2f);

        [SerializeField] private UiPanel panel;
        [SerializeField] private Image[] stars = Array.Empty<Image>();
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button levelSelectButton;

        private void Awake()
        {
            nextButton.onClick.AddListener(PlayNext);
            replayButton.onClick.AddListener(() => LevelManager.Current.Retry());
            levelSelectButton.onClick.AddListener(() => LevelManager.Current.QuitToLevelSelect());
        }

        private void OnEnable() => GameEvents.LevelCompleted += Show;

        private void OnDisable() => GameEvents.LevelCompleted -= Show;

        private void Show()
        {
            LevelManager level = LevelManager.Current;
            LevelProgress progress = SaveManager.Instance != null && level != null ? SaveManager.Instance.GetLevel(level.LevelId) : null;
            int earned = progress?.Stars ?? level?.RunScrolls ?? 0;
            for (int i = 0; i < stars.Length; i++)
                stars[i].color = i < earned ? Color.white : StarOffColor;

            statsText.text = RunStats.Format(level);
            nextButton.gameObject.SetActive(NextScene(level) != null);
            panel.Show();
        }

        private static string NextScene(LevelManager level)
        {
            string scene = level != null ? SceneNames.ForLevel(level.NextLevelId) : null;
            return scene != null && Application.CanStreamedLevelBeLoaded(scene) ? scene : null;
        }

        private void PlayNext()
        {
            string scene = NextScene(LevelManager.Current);
            if (scene != null)
                SceneLoader.Instance.Load(scene);
        }
    }
}
