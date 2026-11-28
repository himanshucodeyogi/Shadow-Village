using System;
using UnityEngine;

namespace Game.Audio
{
    /// <summary>Which clip plays for each sound effect and music track (PRD 6.9).</summary>
    [CreateAssetMenu(fileName = "SoundLibrary", menuName = "Game/Sound Library")]
    public class SoundLibrary : ScriptableObject
    {
        [Serializable]
        public struct SfxEntry
        {
            public SfxId id;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume;
        }

        [Serializable]
        public struct MusicEntry
        {
            public MusicId id;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume;
        }

        [SerializeField] private SfxEntry[] sfx = Array.Empty<SfxEntry>();
        [SerializeField] private MusicEntry[] music = Array.Empty<MusicEntry>();

        public bool TryGetSfx(SfxId id, out SfxEntry entry)
        {
            foreach (SfxEntry candidate in sfx)
            {
                if (candidate.id == id && candidate.clip != null)
                {
                    entry = candidate;
                    return true;
                }
            }
            entry = default;
            return false;
        }

        public bool TryGetMusic(MusicId id, out MusicEntry entry)
        {
            foreach (MusicEntry candidate in music)
            {
                if (candidate.id == id && candidate.clip != null)
                {
                    entry = candidate;
                    return true;
                }
            }
            entry = default;
            return false;
        }
    }
}
