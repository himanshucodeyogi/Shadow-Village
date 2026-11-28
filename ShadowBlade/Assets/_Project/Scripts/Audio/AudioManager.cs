using System.Collections;
using Game.Core;
using Game.Player.Skills;
using Game.Save;
using UnityEngine;

namespace Game.Audio
{
    /// <summary>
    /// Persistent audio (PRD 6.9, 8.4): crossfades between the menu and gameplay tracks, plays
    /// sound effects from a small pool of sources, reacts to game events and honours the
    /// Music / Sound toggles.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const int SfxSourceCount = 10;
        private const float MusicFadeTime = 0.8f;
        private const float PitchVariation = 0.06f;

        [SerializeField] private SoundLibrary library;

        private readonly AudioSource[] sfxSources = new AudioSource[SfxSourceCount];
        private AudioSource[] musicSources;
        private int activeMusic;
        private int nextSfxSource;
        private MusicId currentMusic = MusicId.None;
        private float currentMusicVolume = 1f;
        private Coroutine musicFade;

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            musicSources = new[] { CreateSource("Music A", loop: true), CreateSource("Music B", loop: true) };
            for (int i = 0; i < SfxSourceCount; i++)
                sfxSources[i] = CreateSource($"SFX {i}", loop: false);
        }

        private AudioSource CreateSource(string sourceName, bool loop)
        {
            var go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void OnEnable()
        {
            SettingsStore.Changed += ApplySettings;
            GameEvents.PlayerJumped += OnJump;
            GameEvents.SkillUsed += OnSkillUsed;
            GameEvents.CoinCollected += OnCoin;
            GameEvents.GemCollected += OnGem;
            GameEvents.ScrollCollected += OnScroll;
            GameEvents.PlayerHit += OnHit;
            GameEvents.EnemyKilled += OnHit;
            GameEvents.PlayerDied += OnDeath;
            GameEvents.CheckpointActivated += OnCheckpoint;
            GameEvents.ShieldBlocked += OnShieldBlocked;
            GameEvents.SfxRequested += PlaySfx;
        }

        private void OnDisable()
        {
            SettingsStore.Changed -= ApplySettings;
            GameEvents.PlayerJumped -= OnJump;
            GameEvents.SkillUsed -= OnSkillUsed;
            GameEvents.CoinCollected -= OnCoin;
            GameEvents.GemCollected -= OnGem;
            GameEvents.ScrollCollected -= OnScroll;
            GameEvents.PlayerHit -= OnHit;
            GameEvents.EnemyKilled -= OnHit;
            GameEvents.PlayerDied -= OnDeath;
            GameEvents.CheckpointActivated -= OnCheckpoint;
            GameEvents.ShieldBlocked -= OnShieldBlocked;
            GameEvents.SfxRequested -= PlaySfx;
        }

        private void Start() => ApplySettings();

        // ---------- Music ----------

        public void PlayMusic(MusicId id)
        {
            if (id == currentMusic)
                return;
            currentMusic = id;

            AudioClip clip = null;
            currentMusicVolume = 1f;
            if (library.TryGetMusic(id, out SoundLibrary.MusicEntry entry))
            {
                clip = entry.clip;
                currentMusicVolume = entry.volume;
            }

            if (musicFade != null)
                StopCoroutine(musicFade);
            musicFade = StartCoroutine(CrossfadeTo(clip));
        }

        private IEnumerator CrossfadeTo(AudioClip clip)
        {
            AudioSource from = musicSources[activeMusic];
            activeMusic = 1 - activeMusic;
            AudioSource to = musicSources[activeMusic];

            to.clip = clip;
            to.volume = 0f;
            if (clip != null)
                to.Play();

            float fromStart = from.volume;
            for (float t = 0f; t < MusicFadeTime; t += Time.unscaledDeltaTime)
            {
                float k = t / MusicFadeTime;
                from.volume = Mathf.Lerp(fromStart, 0f, k);
                to.volume = Mathf.Lerp(0f, currentMusicVolume, k);
                yield return null;
            }
            from.Stop();
            to.volume = currentMusicVolume;
            musicFade = null;
        }

        // ---------- Sound effects ----------

        public void PlaySfx(SfxId id)
        {
            if (!SettingsStore.SoundOn || !library.TryGetSfx(id, out SoundLibrary.SfxEntry entry))
                return;

            AudioSource source = sfxSources[nextSfxSource];
            nextSfxSource = (nextSfxSource + 1) % SfxSourceCount;
            source.pitch = 1f + Random.Range(-PitchVariation, PitchVariation);
            source.PlayOneShot(entry.clip, entry.volume);
        }

        private void ApplySettings()
        {
            bool musicOn = SettingsStore.MusicOn;
            foreach (AudioSource source in musicSources)
                source.mute = !musicOn;
        }

        private void OnJump() => PlaySfx(SfxId.Jump);
        private void OnCoin() => PlaySfx(SfxId.CoinClink);
        private void OnGem(string _) => PlaySfx(SfxId.GemPickup);
        private void OnScroll(string _) => PlaySfx(SfxId.ScrollCollect);
        private void OnHit() => PlaySfx(SfxId.HitImpact);
        private void OnDeath() => PlaySfx(SfxId.Death);
        private void OnCheckpoint() => PlaySfx(SfxId.Checkpoint);
        private void OnShieldBlocked() => PlaySfx(SfxId.ShieldClank);

        private void OnSkillUsed(SkillId skill)
        {
            switch (skill)
            {
                case SkillId.Shuriken:
                    PlaySfx(SfxId.ShurikenThrow);
                    break;
                case SkillId.DashSlash:
                    PlaySfx(SfxId.SwordSwoosh);
                    break;
                case SkillId.Disguise:
                    PlaySfx(SfxId.Disguise);
                    break;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;
    }
}
