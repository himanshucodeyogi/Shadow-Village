using Game.Core;
using Game.Input;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Pause overlay (PRD 6.7): Resume, Restart, Settings, Quit to Level Select. Opens from the
    /// pause button, Esc / Android Back, and when the app comes back from the background.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private UiPanel panel;
        [SerializeField] private SettingsPopup settings;
        [SerializeField] private InputReader input;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            resumeButton.onClick.AddListener(Resume);
            restartButton.onClick.AddListener(() => LevelManager.Current.Retry());
            settingsButton.onClick.AddListener(settings.Open);
            quitButton.onClick.AddListener(() => LevelManager.Current.QuitToLevelSelect());
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.StateChanged -= OnStateChanged;
        }

        private void Update()
        {
            if (!input.PausePressedThisFrame)
                return;

            if (settings.IsOpen)
                settings.Close();
            else if (panel.IsVisible)
                Resume();
            else
                Open();
        }

        public void Open()
        {
            GameManager game = GameManager.Instance;
            if (game == null || game.State != GameState.Playing)
                return;
            game.Pause();
        }

        private void Resume()
        {
            settings.Close();
            if (GameManager.Instance != null)
                GameManager.Instance.Resume();
        }

        // The panel follows the game state, so pausing from the background also shows it.
        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Paused)
                panel.Show();
            else
            {
                panel.Hide();
                settings.Close();
            }
        }
    }
}
