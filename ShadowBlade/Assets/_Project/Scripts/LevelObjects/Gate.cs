using System.Collections;
using Game.Audio;
using Game.Core;
using UnityEngine;

namespace Game.LevelObjects
{
    /// <summary>
    /// A gate that slides up out of the way when its switch is hit (PRD 6.6, 8.8) and then stays
    /// open, also after the player respawns.
    /// </summary>
    public class Gate : MonoBehaviour
    {
        [SerializeField] private Collider2D blocker;
        [SerializeField, Min(0f)] private float openHeight = 4f;
        [SerializeField, Min(0.01f)] private float openDuration = 0.8f;

        public bool IsOpen { get; private set; }

        public void Open()
        {
            if (IsOpen)
                return;
            IsOpen = true;
            GameEvents.RaiseSfx(SfxId.GateOpen);
            StartCoroutine(Slide());
        }

        private IEnumerator Slide()
        {
            Vector3 closed = transform.position;
            Vector3 open = closed + Vector3.up * openHeight;
            for (float t = 0f; t < openDuration; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(closed, open, Mathf.SmoothStep(0f, 1f, t / openDuration));
                yield return null;
            }
            transform.position = open;
            blocker.enabled = false;
        }
    }
}
