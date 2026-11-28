using System;
using System.Collections.Generic;

namespace Game.Save
{
    /// <summary>
    /// Progress save, schema v1 (PRD 8.13). JsonUtility-friendly: lists, no dictionaries.
    /// Stars are derived from scrollsCollected and never stored.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public int coins;
        public int gems;
        public List<LevelProgress> levels = new();

        public LevelProgress GetOrCreateLevel(string levelId)
        {
            LevelProgress level = levels.Find(l => l.id == levelId);
            if (level == null)
            {
                level = new LevelProgress { id = levelId };
                levels.Add(level);
            }
            return level;
        }

        public LevelProgress FindLevel(string levelId) => levels.Find(l => l.id == levelId);

        public static SaveData CreateNew(string firstLevelId)
        {
            var data = new SaveData();
            data.GetOrCreateLevel(firstLevelId).unlocked = true;
            return data;
        }
    }

    [Serializable]
    public class LevelProgress
    {
        public string id;
        public bool unlocked;
        public bool completed;
        public List<string> scrollsCollected = new();
        public List<string> gemsCollected = new();

        public int Stars => scrollsCollected.Count;
    }
}
