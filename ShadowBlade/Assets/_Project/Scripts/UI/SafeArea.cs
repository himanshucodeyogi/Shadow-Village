using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// Fits this RectTransform to <see cref="Screen.safeArea"/> so controls stay clear of notches
    /// and punch-holes (PRD 8.10). Re-applies when the safe area or orientation changes.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class SafeArea : MonoBehaviour
    {
        private RectTransform rect;
        private Rect appliedArea;
        private Vector2Int appliedScreenSize;

        private void Awake()
        {
            rect = (RectTransform)transform;
            Apply();
        }

        private void Update()
        {
            if (Screen.safeArea != appliedArea || Screen.width != appliedScreenSize.x || Screen.height != appliedScreenSize.y)
                Apply();
        }

        private void Apply()
        {
            appliedArea = Screen.safeArea;
            appliedScreenSize = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            var screenSize = new Vector2(Screen.width, Screen.height);
            rect.anchorMin = appliedArea.position / screenSize;
            rect.anchorMax = (appliedArea.position + appliedArea.size) / screenSize;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
