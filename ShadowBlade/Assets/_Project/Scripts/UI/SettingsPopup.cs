using Game.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Settings popup (PRD 6.7): Rate Us, Music On/Off, Sound On/Off, Privacy Policy, Back.
    /// Shared by the main menu and the pause overlay.
    /// </summary>
    [RequireComponent(typeof(UiPanel))]
    public class SettingsPopup : MonoBehaviour
    {
        [SerializeField] private Button rateUsButton;
        [SerializeField] private Button musicButton;
        [SerializeField] private TMP_Text musicLabel;
        [SerializeField] private Button soundButton;
        [SerializeField] private TMP_Text soundLabel;
        [SerializeField] private Button privacyButton;
        [SerializeField] private Button backButton;

        private UiPanel panel;

        public bool IsOpen => panel.IsVisible;

        private void Awake()
        {
            panel = GetComponent<UiPanel>();
            rateUsButton.onClick.AddListener(ExternalLinks.OpenStorePage);
            musicButton.onClick.AddListener(() =>
            {
                SettingsStore.MusicOn = !SettingsStore.MusicOn;
                Refresh();
            });
            soundButton.onClick.AddListener(() =>
            {
                SettingsStore.SoundOn = !SettingsStore.SoundOn;
                Refresh();
            });
            privacyButton.onClick.AddListener(ExternalLinks.OpenPrivacyPolicy);
            backButton.onClick.AddListener(Close);
            Refresh();
        }

        public void Open()
        {
            Refresh();
            panel.Show();
        }

        public void Close() => panel.Hide();

        private void Refresh()
        {
            musicLabel.text = $"Music : {(SettingsStore.MusicOn ? "On" : "Off")}";
            soundLabel.text = $"Sound : {(SettingsStore.SoundOn ? "On" : "Off")}";
        }
    }
}
