using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace Game.UI
{
    /// <summary>
    /// Floating movement joystick (owner request, replaces the Left/Right buttons). Sits on a large
    /// invisible zone on the left of the screen: the ring jumps to wherever the thumb lands, the
    /// knob follows the drag, and the offset is sent to a virtual gamepad stick, so it drives the
    /// same Move action as the keyboard. Released, it fades back to its resting spot.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class FloatingJoystick : OnScreenControl, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [InputControl(layout = "Vector2")]
        [SerializeField] private string controlPath = "<Gamepad>/leftStick";
        [SerializeField] private RectTransform ring;
        [SerializeField] private RectTransform knob;
        [Tooltip("How far the knob can move from the ring's centre, in canvas units.")]
        [SerializeField, Min(1f)] private float radius = 110f;
        [SerializeField] private CanvasGroup visuals;
        [SerializeField, Range(0f, 1f)] private float restingAlpha = 0.5f;

        private RectTransform zone;
        private Vector2 restingPosition;
        private int activePointer = NoPointer;

        private const int NoPointer = int.MinValue;

        protected override string controlPathInternal
        {
            get => controlPath;
            set => controlPath = value;
        }

        private void Awake()
        {
            zone = (RectTransform)transform;
            restingPosition = ring.anchoredPosition;
            Release();
        }

        protected override void OnDisable()
        {
            Release();
            base.OnDisable();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointer != NoPointer)
                return;

            activePointer = eventData.pointerId;
            ring.anchoredPosition = ToZone(eventData);
            knob.anchoredPosition = Vector2.zero;
            visuals.alpha = 1f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointer)
                return;

            Vector2 offset = Vector2.ClampMagnitude(ToZone(eventData) - ring.anchoredPosition, radius);
            knob.anchoredPosition = offset;
            SendValueToControl(offset / radius);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == activePointer)
                Release();
        }

        private void Release()
        {
            activePointer = NoPointer;
            ring.anchoredPosition = restingPosition;
            knob.anchoredPosition = Vector2.zero;
            visuals.alpha = restingAlpha;
            SendValueToControl(Vector2.zero);
        }

        // Position in the zone's space; the ring is anchored at the zone's centre.
        private Vector2 ToZone(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(zone, eventData.position, eventData.pressEventCamera, out Vector2 local);
            return local;
        }
    }
}
