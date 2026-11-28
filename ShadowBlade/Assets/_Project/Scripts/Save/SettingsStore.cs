using System;
using UnityEngine;

namespace Game.Save
{
    /// <summary>Music / Sound toggles, kept in PlayerPrefs (PRD 8.13).</summary>
    public static class SettingsStore
    {
        private const string MusicKey = "music_on";
        private const string SoundKey = "sfx_on";
        private const string HardModeKey = "hard_mode";

        public static event Action Changed;

        public static bool MusicOn
        {
            get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
            set => Set(MusicKey, value);
        }

        public static bool SoundOn
        {
            get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
            set => Set(SoundKey, value);
        }

        public static bool HardMode
        {
            get => PlayerPrefs.GetInt(HardModeKey, 0) == 1;
            set => Set(HardModeKey, value);
        }

        private static void Set(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetListeners() => Changed = null;
    }
}
