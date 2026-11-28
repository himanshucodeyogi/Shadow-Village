using UnityEngine;

namespace Game.Traps
{
    /// <summary>
    /// Swinging Spiked Ball (PRD 6.4, Decision 22): a scripted pendulum so its timing is always
    /// the same and can be learned. Sits on the pivot; the ball (child) carries the Hazard.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class SwingingHazard : MonoBehaviour
    {
        [SerializeField, Range(0f, 89f)] private float amplitude = 50f;
        [SerializeField, Min(0.1f)] private float period = 2.4f;
        [Tooltip("0–1 of a period, so neighbouring balls swing out of step.")]
        [SerializeField, Range(0f, 1f)] private float phase;

        private Rigidbody2D body;
        private float time;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.SetRotation(Angle(0f));
        }

        private void FixedUpdate()
        {
            time += Time.fixedDeltaTime;
            body.MoveRotation(Angle(time));
        }

        private float Angle(float t) => amplitude * Mathf.Sin(2f * Mathf.PI * (t / period + phase));
    }
}
