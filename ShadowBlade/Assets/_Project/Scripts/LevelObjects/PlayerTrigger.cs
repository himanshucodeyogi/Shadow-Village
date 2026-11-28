using Game.Player;
using UnityEngine;

namespace Game.LevelObjects
{
    /// <summary>
    /// Base for trigger zones that react to the player (checkpoints, exit, hints, secret areas).
    /// Lives on the Trigger layer, which only meets the Player layer.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public abstract class PlayerTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null && player.IsAlive)
                OnPlayerEnter(player);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null)
                OnPlayerExit(player);
        }

        protected abstract void OnPlayerEnter(PlayerController player);

        protected virtual void OnPlayerExit(PlayerController player) { }
    }
}
