using System;
using Game.Audio;
using Game.Player.Skills;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Gameplay notifications (PRD 8.4). Gameplay code raises them; UI, audio and save code listen,
    /// so gameplay never references UI directly. Listeners subscribe in OnEnable and unsubscribe in OnDisable.
    /// </summary>
    public static class GameEvents
    {
        public static event Action CoinCollected;
        public static event Action<string> GemCollected;
        public static event Action<string> ScrollCollected;
        public static event Action PlayerJumped;
        public static event Action PlayerHit;
        public static event Action<int> LivesChanged;
        public static event Action PlayerDied;
        public static event Action PlayerRespawned;
        public static event Action CheckpointActivated;
        public static event Action EnemyKilled;
        public static event Action ShieldBlocked;
        public static event Action<SkillId> SkillUsed;
        public static event Action LevelCompleted;
        public static event Action GameOver;
        public static event Action<string> HintShown;
        public static event Action HintHidden;
        /// <summary>One-off sounds that have no gameplay event of their own (enemy attacks, gates...).</summary>
        public static event Action<SfxId> SfxRequested;

        public static void RaiseCoinCollected() => CoinCollected?.Invoke();
        public static void RaiseGemCollected(string id) => GemCollected?.Invoke(id);
        public static void RaiseScrollCollected(string id) => ScrollCollected?.Invoke(id);
        public static void RaisePlayerJumped() => PlayerJumped?.Invoke();
        public static void RaisePlayerHit() => PlayerHit?.Invoke();
        public static void RaiseLivesChanged(int lives) => LivesChanged?.Invoke(lives);
        public static void RaisePlayerDied() => PlayerDied?.Invoke();
        public static void RaisePlayerRespawned() => PlayerRespawned?.Invoke();
        public static void RaiseCheckpointActivated() => CheckpointActivated?.Invoke();
        public static void RaiseEnemyKilled() => EnemyKilled?.Invoke();
        public static void RaiseShieldBlocked() => ShieldBlocked?.Invoke();
        public static void RaiseSkillUsed(SkillId skill) => SkillUsed?.Invoke(skill);
        public static void RaiseLevelCompleted() => LevelCompleted?.Invoke();
        public static void RaiseGameOver() => GameOver?.Invoke();
        public static void RaiseHintShown(string text) => HintShown?.Invoke(text);
        public static void RaiseHintHidden() => HintHidden?.Invoke();
        public static void RaiseSfx(SfxId sfx) => SfxRequested?.Invoke(sfx);

        // Domain reload is off (PRD 8.17), so subscribers from a previous Play session must be cleared.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetListeners()
        {
            CoinCollected = null;
            GemCollected = null;
            ScrollCollected = null;
            PlayerJumped = null;
            PlayerHit = null;
            LivesChanged = null;
            PlayerDied = null;
            PlayerRespawned = null;
            CheckpointActivated = null;
            EnemyKilled = null;
            ShieldBlocked = null;
            SkillUsed = null;
            LevelCompleted = null;
            GameOver = null;
            HintShown = null;
            HintHidden = null;
            SfxRequested = null;
        }
    }
}
