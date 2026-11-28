using System.Collections;
using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// A screen or popup that fades and pops in, and fades out. The GameObject stays active;
    /// hidden means transparent and not clickable. Uses unscaled time so it works while paused.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class UiPanel : MonoBehaviour
    {
        private const float FadeTime = 0.18f;
        private const float PopScale = 0.92f;

        [SerializeField] private bool visibleOnStart;

        private CanvasGroup group;
        private Coroutine transition;

        public bool IsVisible { get; private set; }

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            SetImmediate(visibleOnStart);
        }

        public void Show() => Animate(true);

        public void Hide() => Animate(false);

        public void SetImmediate(bool visible)
        {
            if (transition != null)
            {
                StopCoroutine(transition);
                transition = null;
            }
            IsVisible = visible;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
            transform.localScale = Vector3.one;
        }

        private void Animate(bool show)
        {
            if (IsVisible == show)
                return;
            IsVisible = show;
            if (transition != null)
                StopCoroutine(transition);
            transition = StartCoroutine(Transition(show));
        }

        private IEnumerator Transition(bool show)
        {
            group.interactable = show;
            group.blocksRaycasts = show;
            float from = group.alpha;
            float to = show ? 1f : 0f;
            for (float t = 0f; t < FadeTime; t += Time.unscaledDeltaTime)
            {
                float k = t / FadeTime;
                group.alpha = Mathf.Lerp(from, to, k);
                float scale = show ? Mathf.Lerp(PopScale, 1f, k) : 1f;
                transform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
            group.alpha = to;
            transform.localScale = Vector3.one;
            transition = null;
        }
    }
}
