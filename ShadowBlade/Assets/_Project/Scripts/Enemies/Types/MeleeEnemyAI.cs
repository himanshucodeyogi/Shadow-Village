using System.Collections.Generic;
using Game.Audio;
using Game.Combat;
using Game.Core;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Bamboo Spearman and Shadow Swordsman (PRD 6.3): patrol, then close in on the player
    /// (Spearman advances at patrol speed, Swordsman chases at 1.5x) and strike after a visible
    /// wind-up. The difference between the two is data (EnemyConfig) plus the Swordsman's shield.
    /// </summary>
    public class MeleeEnemyAI : EnemyBase
    {
        private const float MaxHeightDifference = 1.5f;
        private const float StrikeHeight = 1.4f;

        private readonly HashSet<IDamageable> hitThisAttack = new();
        private bool struck;

        protected override void OnEnterState(EnemyState state)
        {
            if (state == EnemyState.Attack)
            {
                hitThisAttack.Clear();
                struck = false;
            }
        }

        protected override void TickAlert()
        {
            Vector2 toPlayer = Target.transform.position - transform.position;
            if (Mathf.Abs(toPlayer.x) <= config.AttackRange && Mathf.Abs(toPlayer.y) < MaxHeightDifference)
            {
                StopMoving();
                Enter(EnemyState.Attack);
                return;
            }

            if (config.AlertSpeed <= 0f || IsBlockedAhead())
                StopMoving();
            else
                SetVelocityX(Facing * EffectiveAlertSpeed);
        }

        protected override void TickAttack()
        {
            StopMoving();
            float windUp = IsHardMode ? config.AttackWindUp * 0.75f : config.AttackWindUp;
            float strikeEnd = windUp + config.AttackActiveTime;

            if (StateTime < windUp)
            {
                ShowWindUp(windUp > 0f ? StateTime / windUp : 1f);
            }
            else if (StateTime < strikeEnd)
            {
                if (!struck)
                {
                    struck = true;
                    ShowStrike();
                    GameEvents.RaiseSfx(SfxId.EnemySwing);
                }
                Vector2 center = (Vector2)transform.position + new Vector2(Facing * config.AttackRange * 0.5f, 0.9f);
                HitPlayerInBox(center, new Vector2(config.AttackRange, StrikeHeight), hitThisAttack);
            }
            else
            {
                ResetPose();
                float cooldown = IsHardMode ? config.AttackCooldown * 0.7f : config.AttackCooldown;
                if (StateTime >= strikeEnd + cooldown)
                    Enter(EnemyState.Alert);
            }
        }
    }
}
