using Game.Utils;
using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Shadow Swordsman's shield (PRD 6.3, Decision 2): its presence makes frontal shurikens
    /// bounce off (see DamageRules.IsBlockedByShield); this component handles the block feedback.
    /// </summary>
    public class EnemyShield : MonoBehaviour
    {
        private const float FlashDuration = 0.15f;

        [SerializeField] private SpriteRenderer shieldSprite;
        [SerializeField] private GameObject blockVfx;
        [SerializeField] private Color flashColor = new(1f, 0.85f, 0.5f);

        private float flashTimeLeft;

        public void PlayBlock(Vector2 at)
        {
            flashTimeLeft = FlashDuration;
            VfxPool.Spawn(blockVfx, at);
        }

        private void Update()
        {
            if (shieldSprite == null)
                return;
            flashTimeLeft = Mathf.Max(0f, flashTimeLeft - Time.deltaTime);
            shieldSprite.color = flashTimeLeft > 0f ? flashColor : Color.white;
        }
    }
}
