using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Melee hit detection: an overlap box that delivers one hit to every damageable inside it
    /// (each target at most once per attack, tracked by the caller's set).
    /// </summary>
    public static class HitQuery
    {
        private static readonly List<Collider2D> Results = new();

        public static int HitBox(Vector2 center, Vector2 size, LayerMask mask, in HitInfo hit, HashSet<IDamageable> alreadyHit)
        {
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = mask, useTriggers = false };
            Physics2D.OverlapBox(center, size, 0f, filter, Results);

            int hits = 0;
            foreach (Collider2D collider in Results)
            {
                var target = collider.GetComponentInParent<IDamageable>();
                if (target == null || !alreadyHit.Add(target))
                    continue;
                if (target.TakeHit(hit) != HitResult.Ignored)
                    hits++;
            }
            return hits;
        }
    }
}
