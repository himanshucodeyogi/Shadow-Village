using System;
using Game.Core;
using Game.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// In-level HUD (PRD 6.7): lives as hearts, coin and gem totals, this level's scrolls (x/3),
    /// the pause button and tutorial hints. Updated from GameEvents only.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        private const float HintFadeSpeed = 5f;
        private static readonly Color LostHeartColor = new(1f, 1f, 1f, 0.2f);

        [SerializeField] private Image[] hearts = Array.Empty<Image>();
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text gemsText;
        [SerializeField] private TMP_Text scrollsText;
        [SerializeField] private Button pauseButton;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField] private CanvasGroup hintGroup;
        [SerializeField] private TMP_Text hintText;

        private float hintTarget;
        private int currentLives = 3;

        private void Awake()
        {
            pauseButton.onClick.AddListener(pauseMenu.Open);
            hintGroup.alpha = 0f;
        }

        private void OnEnable()
        {
            GameEvents.LivesChanged += ShowLives;
            GameEvents.CoinCollected += RefreshCounters;
            GameEvents.GemCollected += OnPickup;
            GameEvents.ScrollCollected += OnPickup;
            GameEvents.HintShown += ShowHint;
            GameEvents.HintHidden += HideHint;
        }

        private void OnDisable()
        {
            GameEvents.LivesChanged -= ShowLives;
            GameEvents.CoinCollected -= RefreshCounters;
            GameEvents.GemCollected -= OnPickup;
            GameEvents.ScrollCollected -= OnPickup;
            GameEvents.HintShown -= ShowHint;
            GameEvents.HintHidden -= HideHint;
        }

        private void Start()
        {
            RefreshCounters();
            LevelManager level = LevelManager.Current;
            if (level != null)
            {
                // One heart per starting life; none in Training, where lives are unlimited.
                int heartCount = level.UnlimitedLives ? 0 : Mathf.Min(level.StartingLives, hearts.Length);
                for (int i = 0; i < hearts.Length; i++)
                    hearts[i].gameObject.SetActive(i < heartCount);
                ShowLives(level.Lives);
            }
        }

        private void Update()
        {
            hintGroup.alpha = Mathf.MoveTowards(hintGroup.alpha, hintTarget, HintFadeSpeed * Time.unscaledDeltaTime);

            // Heart pulse when at 1 life remaining for intense atmosphere
            if (currentLives == 1 && hearts.Length > 0 && hearts[0] != null)
            {
                float pulse = 1f + 0.18f * Mathf.Sin(Time.unscaledTime * 9f);
                hearts[0].transform.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private void ShowLives(int lives)
        {
            currentLives = lives;
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] == null)
                    continue;
                hearts[i].color = i < lives ? Color.white : LostHeartColor;
                if (i != 0 || lives != 1)
                    hearts[i].transform.localScale = Vector3.one;
            }
        }

        private void OnPickup(string _) => RefreshCounters();

        private void RefreshCounters()
        {
            SaveManager save = SaveManager.Instance;
            LevelManager level = LevelManager.Current;
            coinsText.text = save != null ? save.Data.coins.ToString() : "0";
            gemsText.text = save != null ? save.Data.gems.ToString() : "0";

            int scrolls = 0;
            int scrollsInLevel = 3;
            if (level != null)
            {
                scrollsInLevel = Mathf.Max(level.ScrollsInLevel, 1);
                LevelProgress progress = save != null ? save.GetLevel(level.LevelId) : null;
                scrolls = progress?.scrollsCollected.Count ?? level.RunScrolls;
            }
            scrollsText.text = $"{scrolls}/{scrollsInLevel}";
        }

        private void ShowHint(string text)
        {
            hintText.text = text;
            hintTarget = 1f;
        }

        private void HideHint() => hintTarget = 0f;
    }
}
