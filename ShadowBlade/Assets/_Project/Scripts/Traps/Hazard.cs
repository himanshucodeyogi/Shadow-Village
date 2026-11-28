using Game.Combat;
using UnityEngine;

namespace Game.Traps
{
    /// <summary>
    /// Anything that kills on contact (PRD 6.4): static spikes, death pits, the spiked ball,
    /// extended spears. Needs a trigger collider on the Hazard layer, which only meets the player.
    /// Trap hits ignore i-frames and send the player back to the last checkpoint.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other) => Hit(other);

        // Stay as well, so a hazard that appears around a standing player (spear) still hits.
        private void OnTriggerStay2D(Collider2D other) => Hit(other);

        private void Hit(Collider2D other)
        {
            var target = other.GetComponentInParent<IDamageable>();
            if (target == null)
                return;
            Vector2 direction = (other.transform.position - transform.position).normalized;
            target.TakeHit(new HitInfo(gameObject, direction, HitType.Trap));
        }
    }
}
