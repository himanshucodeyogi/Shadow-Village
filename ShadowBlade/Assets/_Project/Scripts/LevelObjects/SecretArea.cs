using Game.Player;
using UnityEngine;

namespace Game.LevelObjects
{
    /// <summary>
    /// Hidden area behind the black foreground silhouettes (PRD 6.6, Sec. 9): the covering sprites
    /// fade out while the player is inside, revealing gems and scrolls.
    /// </summary>
    public class SecretArea : PlayerTrigger
    {
        [SerializeField] private SpriteRenderer[] covers;
        [SerializeField, Range(0f, 1f)] private float revealedAlpha = 0.2f;
        [SerializeField, Min(0f)] private float fadeSpeed = 4f;

        private float targetAlpha = 1f;

        protected override void OnPlayerEnter(PlayerController player) => targetAlpha = revealedAlpha;

        protected override void OnPlayerExit(PlayerController player) => targetAlpha = 1f;

        private void Update()
        {
            foreach (SpriteRenderer cover in covers)
            {
                Color color = cover.color;
                color.a = Mathf.MoveTowards(color.a, targetAlpha, fadeSpeed * Time.deltaTime);
                cover.color = color;
            }
        }
    }
}
