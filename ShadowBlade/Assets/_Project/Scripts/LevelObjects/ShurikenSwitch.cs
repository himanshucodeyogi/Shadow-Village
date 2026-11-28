using Game.Combat;
using UnityEngine;

namespace Game.LevelObjects
{
    /// <summary>
    /// Shuriken switch (PRD 6.1, 6.6, Decision 9): a target on the Interactable layer that only a
    /// shuriken can trigger; it opens its linked gate once.
    /// </summary>
    public class ShurikenSwitch : MonoBehaviour, IDamageable
    {
        [SerializeField] private Gate gate;
        [SerializeField] private SpriteRenderer target;
        [SerializeField] private Color activatedColor = new(0.45f, 0.85f, 1f);

        public bool IsActivated { get; private set; }

        public HitResult TakeHit(in HitInfo hit)
        {
            if (hit.Type != HitType.Shuriken || IsActivated)
                return HitResult.Ignored;

            IsActivated = true;
            if (target != null)
                target.color = activatedColor;
            gate.Open();
            return HitResult.Applied;
        }
    }
}
