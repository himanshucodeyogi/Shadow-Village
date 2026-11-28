using System.Collections;
using Game.Collectibles;
using Game.Player;
using Game.Save;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Per-level rules (PRD 6.1, 6.8, 8.4): lives, the active checkpoint, respawn, Game Over,
    /// Level Complete and this run's pickups. Pickups are saved immediately (Decision 4).
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private string levelId = SaveManager.FirstLevelId;
        [Tooltip("Unlocked when this level is completed.")]
        [SerializeField] private string nextLevelId = "level_02";
        [SerializeField] private PlayerController player;
        [SerializeField, Min(1)] private int startingLives = 3;
        [Tooltip("Training: deaths still respawn at the checkpoint but never cost a life.")]
        [SerializeField] private bool unlimitedLives;
        [SerializeField, Min(0f)] private float respawnDelay = 1.5f;

        private Vector3 respawnPosition;

        public static LevelManager Current { get; private set; }

        public string LevelId => levelId;
        public int Lives { get; private set; }
        public int StartingLives => startingLives;
        public bool UnlimitedLives => unlimitedLives;
        public bool IsHardMode => SettingsStore.HardMode || levelId == "level_06";
        public string NextLevelId => nextLevelId;
        public int RunCoins { get; private set; }
        public int RunGems { get; private set; }
        public int RunScrolls { get; private set; }
        public int ScrollsInLevel { get; private set; }

        private void Awake()
        {
            Current = this;
            Lives = (!unlimitedLives && IsHardMode) ? Mathf.Min(startingLives, 2) : startingLives;
            respawnPosition = player.transform.position;
        }

        private void Start()
        {
            foreach (Collectible collectible in FindObjectsByType<Collectible>(FindObjectsInactive.Include))
                if (collectible.Kind == CollectibleKind.Scroll)
                    ScrollsInLevel++;

            GameManager.Instance?.SetState(GameState.Playing);
            GameEvents.RaiseLivesChanged(Lives);
        }

        private void OnDestroy()
        {
            if (Current == this)
                Current = null;
        }

        public void SetCheckpoint(Vector3 position) => respawnPosition = position;

        /// <summary>Takes a life. Returns true if the player still has lives left.</summary>
        public bool LoseLife()
        {
            if (unlimitedLives)
                return true;
            Lives = Mathf.Max(0, Lives - 1);
            GameEvents.RaiseLivesChanged(Lives);
            return Lives > 0;
        }

        /// <summary>After a death: respawn at the last checkpoint, or Game Over with no lives left.</summary>
        public void HandlePlayerDeath()
        {
            if (Lives > 0)
                StartCoroutine(Respawn());
            else
                StartCoroutine(GameOverAfterDelay());
        }

        private IEnumerator Respawn()
        {
            GameManager.Instance?.SetState(GameState.Respawning);
            yield return new WaitForSeconds(respawnDelay);
            player.RespawnAt(respawnPosition, player.Health.Config.RespawnInvincibility);
            GameManager.Instance?.SetState(GameState.Playing);
        }

        private IEnumerator GameOverAfterDelay()
        {
            yield return new WaitForSeconds(respawnDelay);
            GameManager.Instance?.SetState(GameState.GameOver);
            SaveManager.Instance?.Flush();
            GameEvents.RaiseGameOver();
        }

        public void CompleteLevel()
        {
            GameManager game = GameManager.Instance;
            if (game != null && game.State != GameState.Playing)
                return;

            player.InputEnabled = false;
            game?.SetState(GameState.LevelComplete);
            SaveManager.Instance?.CompleteLevel(levelId, nextLevelId);
            GameEvents.RaiseLevelCompleted();
        }

        public void Collect(Collectible collectible)
        {
            SaveManager save = SaveManager.Instance;
            switch (collectible.Kind)
            {
                case CollectibleKind.Coin:
                    RunCoins++;
                    save?.AddCoins(1);
                    GameEvents.RaiseCoinCollected();
                    break;
                case CollectibleKind.Gem:
                    if (save == null || save.TryCollectGem(levelId, collectible.Id))
                    {
                        RunGems++;
                        GameEvents.RaiseGemCollected(collectible.Id);
                    }
                    break;
                case CollectibleKind.Scroll:
                    if (save == null || save.TryCollectScroll(levelId, collectible.Id))
                    {
                        RunScrolls++;
                        GameEvents.RaiseScrollCollected(collectible.Id);
                    }
                    break;
            }
        }

        public void Retry() => SceneLoader.Instance.ReloadCurrent();

        public void QuitToLevelSelect()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OpenLevelSelectOnMenu = true;
                GameManager.Instance.SetState(GameState.Menu);
            }
            SceneLoader.Instance.Load(SceneNames.MainMenu);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Current = null;
    }
}
