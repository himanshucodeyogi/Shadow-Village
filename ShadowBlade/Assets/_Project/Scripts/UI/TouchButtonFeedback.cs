using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Press feedback for on-screen buttons: shrinks and tints the button while a finger holds it.
    /// Sits next to the Input System's OnScreenButton, which does the actual input.
    /// </summary>
    public class TouchButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Graphic target;
        [SerializeField, Range(0.5f, 1f)] private float pressedScale = 0.9f;
        [SerializeField] private Color pressedColor = new(0.75f, 0.92f, 1f, 1f);

        private Vector3 releasedScale;
        private Color releasedColor;

        private void Awake()
        {
            releasedScale = transform.localScale;
            releasedColor = target.color;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            transform.localScale = releasedScale * pressedScale;
            target.color = pressedColor;
        }

        public void OnPointerUp(PointerEventData eventData) => Release();

        private void OnDisable() => Release();

        private void Release()
        {
            transform.localScale = releasedScale;
            target.color = releasedColor;
        }
    }
}
