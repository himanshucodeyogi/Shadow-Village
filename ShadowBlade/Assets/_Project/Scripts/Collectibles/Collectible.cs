using Game.Core;
using Game.Player;
using Game.Save;
using Game.Utils;
using UnityEngine;

namespace Game.Collectibles
{
    public enum CollectibleKind
    {
        Coin,
        Gem,
        Scroll,
    }

    /// <summary>
    /// Coins, gems and secret scrolls (PRD 6.5, 8.8, Decision 13). Bob and shine in place; picked
    /// up on touch and saved immediately. Coins come back on every replay; a gem or scroll that
    /// is already in the save shows as a faded ghost and can't be collected again.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Collectible : MonoBehaviour
    {
        private const float GhostAlpha = 0.3f;

        [SerializeField] private CollectibleKind kind;
        [Tooltip("Unique within the level; required for gems and scrolls.")]
        [SerializeField] private string id;
        [SerializeField] private Transform visual;
        [SerializeField] private GameObject collectVfx;
        [SerializeField, Min(0f)] private float bobHeight = 0.12f;
        [SerializeField, Min(0f)] private float bobSpeed = 2.5f;
        [SerializeField, Min(0f)] private float shineAmount = 0.08f;

        private Vector3 visualStart;
        private float phase;

        public CollectibleKind Kind => kind;
        public string Id => id;

        private void Awake()
        {
            visualStart = visual.localPosition;
            // Different phases so a row of coins doesn't bob in lockstep.
            phase = transform.position.x * 0.7f;
        }

        private void Start()
        {
            if (kind != CollectibleKind.Coin && IsAlreadyCollected())
                ShowAsGhost();
        }

        private void Update()
        {
            float t = Time.time * bobSpeed + phase;
            visual.localPosition = visualStart + Vector3.up * (Mathf.Sin(t) * bobHeight);
            float shine = 1f + Mathf.Sin(t * 2f) * shineAmount;
            visual.localScale = new Vector3(shine, shine, 1f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.IsAlive)
                return;

            if (LevelManager.Current != null)
                LevelManager.Current.Collect(this);
            VfxPool.Spawn(collectVfx, visual.position);
            gameObject.SetActive(false);
        }

        private bool IsAlreadyCollected()
        {
            SaveManager save = SaveManager.Instance;
            LevelManager level = LevelManager.Current;
            if (save == null || level == null)
                return false;
            return kind == CollectibleKind.Gem
                ? save.IsGemCollected(level.LevelId, id)
                : save.IsScrollCollected(level.LevelId, id);
        }

        private void ShowAsGhost()
        {
            GetComponent<Collider2D>().enabled = false;
            foreach (SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
            {
                Color color = renderer.color;
                color.a = GhostAlpha;
                renderer.color = color;
            }
        }
    }
}
