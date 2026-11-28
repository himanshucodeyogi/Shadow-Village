using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Main menu flow (PRD 6.7): Title (PLAY, Training, Settings, Credits, version) → Level Select, plus the
    /// Settings popup and Credits. Android Back closes the popup or returns to the title.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private UiPanel titlePanel;
        [SerializeField] private UiPanel levelSelectPanel;
        [SerializeField] private UiPanel creditsPanel;
        [SerializeField] private LevelSelectScreen levelSelect;
        [SerializeField] private SettingsPopup settings;
        [SerializeField] private Button playButton;
        [SerializeField] private Button trainingButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button creditsBackButton;
        [Tooltip("Development builds only.")]
        [SerializeField] private Button testRoomButton;
        [SerializeField] private TMP_Text versionText;

        private void Awake()
        {
            playButton.onClick.AddListener(ShowLevelSelect);
            trainingButton.onClick.AddListener(() => SceneLoader.Instance.Load(SceneNames.Training));
            settingsButton.onClick.AddListener(settings.Open);
            creditsButton.onClick.AddListener(ShowCredits);
            creditsBackButton.onClick.AddListener(ShowTitle);
            levelSelect.BackButton.onClick.AddListener(ShowTitle);
            levelSelect.SettingsButton.onClick.AddListener(settings.Open);

            testRoomButton.gameObject.SetActive(Debug.isDebugBuild);
            testRoomButton.onClick.AddListener(() => SceneLoader.Instance.Load(SceneNames.MovementTestRoom));
        }

        private void Start()
        {
            versionText.text = $"v{Application.version}";

            GameManager game = GameManager.Instance;
            bool openLevelSelect = false;
            if (game != null)
            {
                game.SetState(GameState.Menu);
                openLevelSelect = game.OpenLevelSelectOnMenu;
                game.OpenLevelSelectOnMenu = false;
            }

            if (openLevelSelect)
                ShowLevelSelect();
        }

        private void Update()
        {
            bool back = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            if (!back)
                return;

            if (settings.IsOpen)
                settings.Close();
            else if (!titlePanel.IsVisible)
                ShowTitle();
        }

        private void ShowTitle()
        {
            levelSelectPanel.Hide();
            creditsPanel.Hide();
            titlePanel.Show();
        }

        private void ShowLevelSelect()
        {
            levelSelect.Refresh();
            titlePanel.Hide();
            creditsPanel.Hide();
            levelSelectPanel.Show();
        }

        private void ShowCredits()
        {
            titlePanel.Hide();
            creditsPanel.Show();
        }
    }
}
