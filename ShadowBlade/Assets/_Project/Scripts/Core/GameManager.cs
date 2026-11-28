using System;
using System.Collections;
using UnityEngine;

namespace Game.Core
{
    public enum GameState
    {
        Boot,
        Menu,
        Playing,
        Paused,
        Respawning,
        GameOver,
        LevelComplete,
    }

    /// <summary>
    /// Persistent game state (PRD 8.3, 8.4): pause / resume through Time.timeScale, hit-stop,
    /// and pausing when the app goes to the background.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private const int TargetFrameRate = 60;
        private const float HitStopTimeScale = 0.05f;

        private Coroutine hitStop;

        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Boot;

        /// <summary>Set before returning to the main menu so it opens on Level Select.</summary>
        public bool OpenLevelSelectOnMenu { get; set; }

        public event Action<GameState> StateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            // Android caps rendering at 30 FPS unless a target is set (PRD 8.15).
            Application.targetFrameRate = TargetFrameRate;
        }

        public void SetState(GameState state)
        {
            if (hitStop != null)
            {
                StopCoroutine(hitStop);
                hitStop = null;
            }

            State = state;
            Time.timeScale = state == GameState.Paused ? 0f : 1f;
            StateChanged?.Invoke(state);
        }

        public void Pause()
        {
            if (State == GameState.Playing)
                SetState(GameState.Paused);
        }

        public void Resume()
        {
            if (State == GameState.Paused)
                SetState(GameState.Playing);
        }

        /// <summary>Freezes the action for a moment on a kill (PRD 6.11). Ignored while paused.</summary>
        public void HitStop(float duration)
        {
            if (State != GameState.Playing || duration <= 0f)
                return;

            if (hitStop != null)
                StopCoroutine(hitStop);
            hitStop = StartCoroutine(HitStopRoutine(duration));
        }

        private IEnumerator HitStopRoutine(float duration)
        {
            Time.timeScale = HitStopTimeScale;
            yield return new WaitForSecondsRealtime(duration);
            if (State != GameState.Paused)
                Time.timeScale = 1f;
            hitStop = null;
        }

        // Home button, phone call, notification shade (PRD Sec. 13, Android lifecycle).
        private void OnApplicationPause(bool paused)
        {
            if (paused)
                Pause();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;
    }
}
