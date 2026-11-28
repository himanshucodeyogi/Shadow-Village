using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.LevelObjects
{
    /// <summary>
    /// Blue flame torch (PRD 6.6, 8.8): lights once when the player passes and becomes the
    /// respawn point. Lives are not refilled (Decision 15).
    /// </summary>
    public class Checkpoint : PlayerTrigger
    {
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private GameObject flame;

        public bool IsActive { get; private set; }

        private void Awake()
        {
            if (flame != null)
                flame.SetActive(false);
        }

        protected override void OnPlayerEnter(PlayerController player)
        {
            if (IsActive)
                return;

            IsActive = true;
            if (flame != null)
                flame.SetActive(true);
            if (LevelManager.Current != null)
                LevelManager.Current.SetCheckpoint(respawnPoint != null ? respawnPoint.position : transform.position);
            GameEvents.RaiseCheckpointActivated();
        }
    }
}
