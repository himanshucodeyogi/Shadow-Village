using System;
using System.IO;
using UnityEngine;

namespace Game.Save
{
    /// <summary>
    /// Reading and writing the progress file (PRD 8.13), separate from Unity lifecycle so it can
    /// be unit tested. Writes go to a temp file first, the current file becomes the backup, then
    /// the temp file takes its place; loading falls back main → backup → fresh and never throws.
    /// </summary>
    public class SaveSystem
    {
        public const string FileName = "save.json";
        public const string BackupFileName = "save.bak.json";
        private const string TempFileName = "save.tmp";

        private readonly string directory;
        private readonly string firstLevelId;

        public SaveSystem(string directory, string firstLevelId)
        {
            this.directory = directory;
            this.firstLevelId = firstLevelId;
        }

        public string MainPath => Path.Combine(directory, FileName);
        public string BackupPath => Path.Combine(directory, BackupFileName);
        private string TempPath => Path.Combine(directory, TempFileName);

        public SaveData Load()
        {
            return TryRead(MainPath) ?? TryRead(BackupPath) ?? SaveData.CreateNew(firstLevelId);
        }

        public void Save(SaveData data)
        {
            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(TempPath, JsonUtility.ToJson(data));

                if (File.Exists(MainPath))
                    File.Copy(MainPath, BackupPath, overwrite: true);
                if (File.Exists(MainPath))
                    File.Delete(MainPath);
                File.Move(TempPath, MainPath);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[SaveSystem] Could not save: {exception.Message}");
            }
        }

        private SaveData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                return data == null ? null : Migrate(data);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[SaveSystem] Ignoring unreadable save {Path.GetFileName(path)}: {exception.Message}");
                return null;
            }
        }

        /// <summary>Upgrades older schemas step by step (v1 → v2 → …). v1 is the first schema.</summary>
        private SaveData Migrate(SaveData data)
        {
            if (data.version > SaveData.CurrentVersion)
            {
                Debug.LogWarning($"[SaveSystem] Save version {data.version} is newer than this build; ignoring it.");
                return null;
            }

            data.levels ??= new System.Collections.Generic.List<LevelProgress>();
            data.GetOrCreateLevel(firstLevelId).unlocked = true;
            data.version = SaveData.CurrentVersion;
            return data;
        }
    }
}
