using UnityEngine;

namespace Game.Traps
{
    /// <summary>
    /// Retracting Spear Trap (PRD 6.4, 8.8): a spear that waits, shoots out, holds and pulls back
    /// on a fixed cycle. Its Hazard collider is only active while it is out far enough to hurt.
    /// </summary>
    public class SpearTrap : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D spear;
        [SerializeField] private Collider2D spearHazard;
        [SerializeField, Min(0f)] private float travel = 1.6f;
        [SerializeField, Min(0f)] private float waitTime = 1.2f;
        [SerializeField, Min(0.01f)] private float extendTime = 0.12f;
        [SerializeField, Min(0f)] private float holdTime = 0.8f;
        [SerializeField, Min(0.01f)] private float retractTime = 0.4f;
        [Tooltip("Seconds to shift this trap's cycle, so a row of traps fires in sequence.")]
        [SerializeField, Min(0f)] private float timeOffset;
        [SerializeField, Range(0f, 1f)] private float dangerousFrom = 0.4f;

        private Vector2 retractedPosition;
        private float time;

        private float CycleLength => waitTime + extendTime + holdTime + retractTime;

        private void Awake()
        {
            spear.bodyType = RigidbodyType2D.Kinematic;
            retractedPosition = spear.position;
            time = timeOffset;
        }

        private void FixedUpdate()
        {
            time += Time.fixedDeltaTime;
            float extension = Extension(Mathf.Repeat(time, CycleLength));
            spear.MovePosition(retractedPosition + (Vector2)transform.up * (extension * travel));
            spearHazard.enabled = extension >= dangerousFrom;
        }

        /// <summary>0 = hidden, 1 = fully out.</summary>
        private float Extension(float t)
        {
            if (t < waitTime)
                return 0f;
            t -= waitTime;
            if (t < extendTime)
                return t / extendTime;
            t -= extendTime;
            if (t < holdTime)
                return 1f;
            t -= holdTime;
            return 1f - Mathf.Clamp01(t / retractTime);
        }
    }
}
