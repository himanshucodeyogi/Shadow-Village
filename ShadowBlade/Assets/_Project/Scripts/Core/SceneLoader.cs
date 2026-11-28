using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Core
{
    /// <summary>
    /// Persistent scene loading with a fade to black and back (PRD 6.11, 8.4).
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private CanvasGroup fader;
        [SerializeField, Min(0f)] private float fadeDuration = 0.25f;

        private bool loading;

        public static SceneLoader Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            fader.alpha = 0f;
            fader.blocksRaycasts = false;
        }

        public void Load(string sceneName)
        {
            if (!loading)
                StartCoroutine(LoadRoutine(sceneName));
        }

        public void ReloadCurrent() => Load(SceneManager.GetActiveScene().name);

        private IEnumerator LoadRoutine(string sceneName)
        {
            loading = true;
            fader.blocksRaycasts = true;
            yield return Fade(0f, 1f);

            Time.timeScale = 1f;
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            while (!operation.isDone)
                yield return null;

            yield return Fade(1f, 0f);
            fader.blocksRaycasts = false;
            loading = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                fader.alpha = Mathf.Lerp(from, to, t / fadeDuration);
                yield return null;
            }
            fader.alpha = to;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;
    }
}
