using System;
using Game.Core;
using Game.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Level Select lobby (PRD 6.7, Decision 6): coin / gem / scroll counters, a stage card with
    /// the selected level's stars, and level buttons 1–5 (5 is the boss). Completing a level
    /// unlocks the next; locked levels show a lock and "Coming Soon".
    /// </summary>
    public class LevelSelectScreen : MonoBehaviour
    {
        [Serializable]
        private struct LevelSlot
        {
            public string levelId;
            [Tooltip("Empty while the level isn't built yet (Coming Soon).")]
            public string sceneName;
            public Button button;
            public GameObject lockIcon;
        }

        private static readonly Color SelectedColor = new(1f, 0.85f, 0.55f);
        private static readonly Color UnselectedColor = Color.white;
        private static readonly Color StarOffColor = new(1f, 1f, 1f, 0.2f);

        [SerializeField] private LevelSlot[] slots = Array.Empty<LevelSlot>();
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text gemsText;
        [SerializeField] private TMP_Text scrollsText;
        [SerializeField] private TMP_Text stageTitle;
        [SerializeField] private TMP_Text comingSoonText;
        [SerializeField] private Image[] stars = Array.Empty<Image>();
        [SerializeField] private Button playButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button difficultyButton;
        [SerializeField] private TMP_Text difficultyText;

        private int selected;

        public Button BackButton => backButton;
        public Button SettingsButton => settingsButton;

        private void Awake()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                int index = i;
                slots[i].button.onClick.AddListener(() => Select(index));
            }
            playButton.onClick.AddListener(Play);
            if (difficultyButton != null)
                difficultyButton.onClick.AddListener(ToggleDifficulty);
        }

        public void ToggleDifficulty()
        {
            SettingsStore.HardMode = !SettingsStore.HardMode;
            Refresh();
        }

        public void Refresh()
        {
            SaveManager save = SaveManager.Instance;
            SaveData data = save != null ? save.Data : SaveData.CreateNew(SaveManager.FirstLevelId);
            int scrolls = save != null ? save.TotalScrolls() : 0;

            coinsText.text = data.coins.ToString();
            gemsText.text = data.gems.ToString();
            // Every level hides 3 scrolls (PRD 6.7: "x/3" per level).
            scrollsText.text = $"{scrolls}/{PlayableLevelCount() * 3}";

            if (difficultyText != null)
            {
                difficultyText.text = SettingsStore.HardMode ? "MODE: HARD (DEMON)" : "MODE: NORMAL";
                difficultyText.color = SettingsStore.HardMode ? new Color(1f, 0.35f, 0.35f) : Color.white;
            }

            for (int i = 0; i < slots.Length; i++)
                slots[i].lockIcon.SetActive(!IsPlayable(i));

            Select(Mathf.Clamp(selected, 0, slots.Length - 1));
        }

        private void Select(int index)
        {
            selected = index;
            for (int i = 0; i < slots.Length; i++)
                slots[i].button.image.color = i == index ? SelectedColor : UnselectedColor;

            bool playable = IsPlayable(index);
            bool isBoss = index == slots.Length - 1;
            bool isHardLevel = slots[index].levelId == "level_06";
            string modeSuffix = SettingsStore.HardMode ? " [HARD]" : "";

            if (isHardLevel)
                stageTitle.text = "Stage EX: Demon Fortress [HARD LEVEL]";
            else if (isBoss)
                stageTitle.text = $"Stage {index + 1}: Boss{modeSuffix}";
            else
                stageTitle.text = $"Stage {index + 1}{modeSuffix}";

            comingSoonText.gameObject.SetActive(!playable);
            playButton.gameObject.SetActive(playable);

            LevelProgress progress = SaveManager.Instance != null ? SaveManager.Instance.GetLevel(slots[index].levelId) : null;
            int earned = progress?.Stars ?? 0;
            for (int i = 0; i < stars.Length; i++)
                stars[i].color = i < earned ? Color.white : StarOffColor;
        }

        private bool IsPlayable(int index)
        {
            LevelSlot slot = slots[index];
            bool unlocked = SaveManager.Instance == null ? index == 0 : SaveManager.Instance.IsUnlocked(slot.levelId);
            return unlocked && !string.IsNullOrEmpty(slot.sceneName);
        }

        private int PlayableLevelCount()
        {
            int count = 0;
            foreach (LevelSlot slot in slots)
                if (!string.IsNullOrEmpty(slot.sceneName))
                    count++;
            return Mathf.Max(1, count);
        }

        private void Play()
        {
            if (IsPlayable(selected))
                SceneLoader.Instance.Load(slots[selected].sceneName);
        }
    }
}
