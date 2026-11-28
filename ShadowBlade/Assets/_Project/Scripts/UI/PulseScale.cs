using UnityEngine;

namespace Game.UI
{
    /// <summary>Gentle breathing scale, used for the animated PLAY button (PRD 6.7).</summary>
    public class PulseScale : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float amount = 0.06f;
        [SerializeField, Min(0f)] private float speed = 2.5f;

        private void Update()
        {
            float scale = 1f + Mathf.Sin(Time.unscaledTime * speed) * amount;
            transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
