using UnityEngine;

namespace Game.Save
{
    /// <summary>
    /// Persistent owner of the progress save (PRD 8.13, Decisions 4, 5, 13). Pickups change the
    /// in-memory data at once; disk writes are debounced to at most once per 2 s and forced on
    /// level complete and when the app is paused (Android may kill it without a quit callback).
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public const string FirstLevelId = "level_01";
        /// <summary>The Training dojo that runs on first launch; it has no pickups to count.</summary>
        public const string TrainingLevelId = "training";
        private const float FlushInterval = 2f;

        private SaveSystem system;
        private bool dirty;
        private float nextFlushTime;

        public static SaveManager Instance { get; private set; }

        public SaveData Data { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            UseDirectory(Application.persistentDataPath);
        }

        /// <summary>Points the save at another folder and reloads (tests use a temp folder).</summary>
        public void UseDirectory(string directory)
        {
            system = new SaveSystem(directory, FirstLevelId);
            Data = system.Load();
            dirty = false;
        }

        private void Update()
        {
            if (dirty && Time.unscaledTime >= nextFlushTime)
                Flush();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                Flush();
        }

        private void OnApplicationQuit() => Flush();

        public void Flush()
        {
            if (!dirty)
                return;
            system.Save(Data);
            dirty = false;
            nextFlushTime = Time.unscaledTime + FlushInterval;
        }

        private void MarkDirty() => dirty = true;

        // ---------- Queries ----------

        public LevelProgress GetLevel(string levelId) => Data.FindLevel(levelId);

        public bool IsUnlocked(string levelId) => Data.FindLevel(levelId)?.unlocked ?? false;

        public bool IsGemCollected(string levelId, string gemId) => Data.FindLevel(levelId)?.gemsCollected.Contains(gemId) ?? false;

        public bool IsScrollCollected(string levelId, string scrollId) => Data.FindLevel(levelId)?.scrollsCollected.Contains(scrollId) ?? false;

        public int TotalScrolls()
        {
            int total = 0;
            foreach (LevelProgress level in Data.levels)
                total += level.scrollsCollected.Count;
            return total;
        }

        // ---------- Changes ----------

        public void AddCoins(int amount)
        {
            Data.coins += amount;
            MarkDirty();
        }

        /// <summary>Returns false if this gem was already collected in an earlier run.</summary>
        public bool TryCollectGem(string levelId, string gemId)
        {
            LevelProgress level = Data.GetOrCreateLevel(levelId);
            if (level.gemsCollected.Contains(gemId))
                return false;
            level.gemsCollected.Add(gemId);
            Data.gems++;
            MarkDirty();
            return true;
        }

        /// <summary>Returns false if this scroll was already collected in an earlier run.</summary>
        public bool TryCollectScroll(string levelId, string scrollId)
        {
            LevelProgress level = Data.GetOrCreateLevel(levelId);
            if (level.scrollsCollected.Contains(scrollId))
                return false;
            level.scrollsCollected.Add(scrollId);
            MarkDirty();
            return true;
        }

        public void CompleteLevel(string levelId, string nextLevelId)
        {
            Data.GetOrCreateLevel(levelId).completed = true;
            if (!string.IsNullOrEmpty(nextLevelId))
                Data.GetOrCreateLevel(nextLevelId).unlocked = true;
            MarkDirty();
            Flush();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;
    }
}
