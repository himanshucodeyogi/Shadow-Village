using System;
using Game.Audio;
using Game.Core;
using Game.Utils;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Shurikens and darts. Moves in FixedUpdate and circle-casts along its path each step, so fast
    /// projectiles never tunnel through thin platforms. Stops at the first thing it hits.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private HitType hitType;
        [Tooltip("Targets plus Ground (and Interactable for shurikens).")]
        [SerializeField] private LayerMask hitMask;
        [SerializeField, Min(0.01f)] private float radius = 0.15f;
        [SerializeField] private Transform visual;
        [Tooltip("Degrees per second; 0 for darts.")]
        [SerializeField] private float spinSpeed;
        [SerializeField] private GameObject impactVfx;

        private Vector2 velocity;
        private float distanceLeft;
        private GameObject owner;
        private Action<Projectile> release;

        public void Launch(Vector2 position, Vector2 launchVelocity, float range, GameObject source, Action<Projectile> onRelease)
        {
            transform.position = position;
            velocity = launchVelocity;
            distanceLeft = range;
            owner = source;
            release = onRelease;

            if (visual != null && spinSpeed == 0f)
                visual.right = launchVelocity.normalized;
        }

        private void FixedUpdate()
        {
            Vector2 position = transform.position;
            Vector2 step = velocity * Time.fixedDeltaTime;
            float distance = step.magnitude;

            RaycastHit2D hit = Physics2D.CircleCast(position, radius, velocity.normalized, distance, hitMask);
            if (hit.collider != null)
            {
                Impact(hit);
                return;
            }

            transform.position = position + step;
            distanceLeft -= distance;
            if (distanceLeft <= 0f)
                Despawn();
        }

        private void Update()
        {
            if (visual != null && spinSpeed != 0f)
                visual.Rotate(0f, 0f, -spinSpeed * Mathf.Sign(velocity.x) * Time.deltaTime);
        }

        private void Impact(RaycastHit2D hit)
        {
            var target = hit.collider.GetComponentInParent<IDamageable>();
            HitResult result = target?.TakeHit(new HitInfo(owner, velocity.normalized, hitType)) ?? HitResult.Ignored;
            if (result != HitResult.Applied)
            {
                // Walls and shields: a little spark and a clank instead of a kill.
                if (impactVfx != null)
                    VfxPool.Spawn(impactVfx, hit.point);
                if (result == HitResult.Blocked || target == null)
                    GameEvents.RaiseSfx(SfxId.ShieldClank);
            }
            Despawn();
        }

        private void Despawn()
        {
            if (release != null)
                release(this);
            else
                Destroy(gameObject);
        }
    }
}
