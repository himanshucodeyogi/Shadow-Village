using Game.CameraFX;
using Game.Combat;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// The player's side of combat (PRD 6.1, 8.7, Decision 1 "hybrid"):
    /// enemy hit = −1 life, knockback and 1 s i-frames, continue in place;
    /// trap or death pit = −1 life, death and respawn at the last checkpoint;
    /// no lives left = death and Game Over.
    /// </summary>
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private PlayerCombatConfig config;

        private PlayerController player;
        private float invincibleUntil;
        private float blinkUntil;

        public PlayerCombatConfig Config => config;

        public bool IsInvincible => Time.time < invincibleUntil;

        /// <summary>True during hit / respawn i-frames (not dash), when the sprite blinks.</summary>
        public bool IsBlinking => Time.time < blinkUntil;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
        }

        public void GrantInvincibility(float seconds, bool blink)
        {
            invincibleUntil = Mathf.Max(invincibleUntil, Time.time + seconds);
            if (blink)
                blinkUntil = Mathf.Max(blinkUntil, Time.time + seconds);
        }

        public void ClearInvincibility()
        {
            invincibleUntil = 0f;
            blinkUntil = 0f;
        }

        public HitResult TakeHit(in HitInfo hit)
        {
            if (!player.IsAlive)
                return HitResult.Ignored;
            if (DamageRules.IsIgnoredByInvincibility(hit.Type, IsInvincible))
                return HitResult.Ignored;

            LevelManager level = LevelManager.Current;
            bool hasLivesLeft = level == null || level.LoseLife();
            GameEvents.RaisePlayerHit();

            if (DamageRules.RespawnsAtCheckpoint(hit.Type) || !hasLivesLeft)
            {
                CameraShake.Shake(config.DeathShakeForce);
                player.Die();
                if (level != null)
                    level.HandlePlayerDeath();
                else
                    player.RespawnAt(player.SpawnPosition, config.RespawnInvincibility, delay: 1.5f);
            }
            else
            {
                CameraShake.Shake(config.HitShakeForce);
                GrantInvincibility(config.HitInvincibility, blink: true);
                player.Knockback(hit.Direction, hit.Source);
            }
            return HitResult.Applied;
        }
    }
}
