using Game.Player.States;
using Game.Utils;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Drives the player visuals from its state (PRD 6.1, 6.11, 8.5): a sprite per pose (idle,
    /// run cycle, jump, fall, dash, log while disguised), facing flip, squash and stretch, idle
    /// breathing, double-jump flip, dash afterimages ("ghost silhouettes"), blinking i-frames and
    /// the effects for landing, dashing and dying. Swap to an Animator when final art arrives.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        private const int AfterimageCount = 6;
        private const float AfterimageLifetime = 0.2f;
        private const float BlinkFrequency = 12f;
        private const float MinRunAnimationSpeed = 0.35f;
        private const float BreathAmount = 0.012f;
        private const float BreathSpeed = 2.2f;
        private static readonly Vector3 JumpStretch = new(0.8f, 1.2f, 1f);
        private static readonly Vector3 LandSquash = new(1.25f, 0.75f, 1f);
        private static readonly Vector3 DashStretch = new(1.3f, 0.8f, 1f);
        private static readonly Vector3 ThrowLean = new(0.92f, 1.06f, 1f);

        [Tooltip("Scaled for squash and stretch; sits at the feet so the player stays planted.")]
        [SerializeField] private Transform squashPivot;
        [Tooltip("Rotated for the double-jump flip; sits at the body center.")]
        [SerializeField] private Transform flipPivot;
        [SerializeField] private SpriteRenderer sprite;

        [Header("Poses (the sprite's own sprite is the idle pose)")]
        [SerializeField] private Sprite[] runFrames = System.Array.Empty<Sprite>();
        [SerializeField] private Sprite jumpSprite;
        [SerializeField] private Sprite fallSprite;
        [SerializeField] private Sprite dashSprite;
        [SerializeField] private Sprite logSprite;
        [Tooltip("Run cycle frames per second at full run speed.")]
        [SerializeField, Min(0f)] private float runFramesPerSecond = 12f;

        [Header("Motion")]
        [SerializeField, Min(0f)] private float squashRecoverSpeed = 12f;
        [SerializeField, Min(0.01f)] private float doubleJumpFlipDuration = 0.3f;
        [SerializeField] private Color afterimageColor = new(0.45f, 0.85f, 1f, 0.55f);

        [Header("Effects")]
        [SerializeField] private GameObject landDustVfx;
        [SerializeField] private GameObject dashSparksVfx;
        [SerializeField] private GameObject smokeVfx;
        [SerializeField] private GameObject deathVfx;

        private readonly SpriteRenderer[] afterimages = new SpriteRenderer[AfterimageCount];
        private readonly float[] afterimageAge = new float[AfterimageCount];
        private int nextAfterimage;

        private PlayerController player;
        private Sprite idleSprite;
        private Vector3 squash = Vector3.one;
        private float flipTimeLeft;
        private int flipDirection = 1;
        private float runCycle;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
            idleSprite = sprite.sprite;
        }

        // Start, not OnEnable: the state machine is created in PlayerController.Awake.
        private void Start()
        {
            player.StateMachine.StateChanged += OnStateChanged;
            CreateAfterimages();
        }

        private void OnDestroy()
        {
            if (player != null && player.StateMachine != null)
                player.StateMachine.StateChanged -= OnStateChanged;
            foreach (SpriteRenderer afterimage in afterimages)
                if (afterimage != null)
                    Destroy(afterimage.gameObject);
        }

        public void PlayThrow() => squash = ThrowLean;

        /// <summary>Leaves a fading copy of the current silhouette behind (dash trail).</summary>
        public void SpawnAfterimage()
        {
            SpriteRenderer afterimage = afterimages[nextAfterimage];
            if (afterimage == null)
                return;

            afterimage.sprite = sprite.sprite;
            afterimage.flipX = sprite.flipX;
            afterimage.transform.SetPositionAndRotation(sprite.transform.position, sprite.transform.rotation);
            afterimage.transform.localScale = sprite.transform.lossyScale;
            afterimage.color = afterimageColor;
            afterimage.gameObject.SetActive(true);
            afterimageAge[nextAfterimage] = 0f;
            nextAfterimage = (nextAfterimage + 1) % AfterimageCount;
        }

        private void CreateAfterimages()
        {
            for (int i = 0; i < AfterimageCount; i++)
            {
                var go = new GameObject("PlayerAfterimage");
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = sprite.sortingOrder - 1;
                renderer.sharedMaterial = sprite.sharedMaterial;
                go.SetActive(false);
                afterimages[i] = renderer;
            }
        }

        private void OnStateChanged(PlayerStateId from, PlayerStateId to)
        {
            bool wasAirborne = from is PlayerStateId.Jump or PlayerStateId.Fall or PlayerStateId.DoubleJump;
            Vector2 feet = transform.position;

            if (from == PlayerStateId.Disguise)
                VfxPool.Spawn(smokeVfx, feet + Vector2.up * 0.6f);
            if (from == PlayerStateId.Dead)
                sprite.enabled = true;

            switch (to)
            {
                case PlayerStateId.Jump:
                    squash = JumpStretch;
                    break;
                case PlayerStateId.DoubleJump:
                    squash = JumpStretch;
                    flipTimeLeft = doubleJumpFlipDuration;
                    flipDirection = player.Motor.Facing;
                    break;
                case PlayerStateId.Idle or PlayerStateId.Run when wasAirborne:
                    squash = LandSquash;
                    flipTimeLeft = 0f;
                    VfxPool.Spawn(landDustVfx, feet);
                    break;
                case PlayerStateId.Dash:
                    squash = DashStretch;
                    flipTimeLeft = 0f;
                    VfxPool.Spawn(dashSparksVfx, feet + Vector2.up * 0.9f, flipX: player.Motor.Facing < 0);
                    break;
                case PlayerStateId.Disguise:
                    squash = LandSquash;
                    VfxPool.Spawn(smokeVfx, feet + Vector2.up * 0.6f);
                    break;
                case PlayerStateId.Dead:
                    sprite.enabled = false;
                    flipTimeLeft = 0f;
                    VfxPool.Spawn(deathVfx, feet + Vector2.up * 0.9f);
                    break;
            }
        }

        private void LateUpdate()
        {
            PlayerStateId state = player.StateMachine.CurrentId;
            sprite.sprite = PoseFor(state);
            sprite.flipX = player.Motor.Facing < 0;

            squash = Vector3.Lerp(squash, Vector3.one, 1f - Mathf.Exp(-squashRecoverSpeed * Time.deltaTime));
            float breath = state == PlayerStateId.Idle ? 1f + Mathf.Sin(Time.time * BreathSpeed) * BreathAmount : 1f;
            squashPivot.localScale = new Vector3(squash.x, squash.y * breath, squash.z);

            float flipAngle = 0f;
            if (flipTimeLeft > 0f)
            {
                flipTimeLeft = Mathf.Max(0f, flipTimeLeft - Time.deltaTime);
                float progress = 1f - flipTimeLeft / doubleJumpFlipDuration;
                // Negative z spins clockwise: a forward flip when facing right.
                flipAngle = -360f * progress * flipDirection;
            }
            flipPivot.localRotation = Quaternion.Euler(0f, 0f, flipAngle);

            bool hidden = player.Health.IsBlinking && Mathf.Repeat(Time.time * BlinkFrequency, 1f) < 0.5f;
            sprite.color = hidden ? new Color(1f, 1f, 1f, 0.3f) : Color.white;

            FadeAfterimages();
        }

        private Sprite PoseFor(PlayerStateId state)
        {
            switch (state)
            {
                case PlayerStateId.Run when runFrames.Length > 0:
                    // The legs keep pace with the actual speed, so slow starts don't look like sliding.
                    float speed = Mathf.Abs(player.Motor.Velocity.x) / Mathf.Max(0.01f, player.Motor.Config.MaxRunSpeed);
                    runCycle += Time.deltaTime * runFramesPerSecond * Mathf.Max(MinRunAnimationSpeed, speed);
                    return runFrames[(int)runCycle % runFrames.Length];
                case PlayerStateId.Jump or PlayerStateId.DoubleJump:
                    return OrIdle(jumpSprite);
                case PlayerStateId.Fall or PlayerStateId.Hurt:
                    return OrIdle(fallSprite);
                case PlayerStateId.Dash:
                    return OrIdle(dashSprite);
                case PlayerStateId.Disguise:
                    return OrIdle(logSprite);
                default:
                    return idleSprite;
            }
        }

        private Sprite OrIdle(Sprite pose) => pose != null ? pose : idleSprite;

        private void FadeAfterimages()
        {
            for (int i = 0; i < AfterimageCount; i++)
            {
                SpriteRenderer afterimage = afterimages[i];
                if (afterimage == null || !afterimage.gameObject.activeSelf)
                    continue;

                afterimageAge[i] += Time.deltaTime;
                float alpha = 1f - afterimageAge[i] / AfterimageLifetime;
                if (alpha <= 0f)
                {
                    afterimage.gameObject.SetActive(false);
                    continue;
                }
                Color color = afterimageColor;
                color.a *= alpha;
                afterimage.color = color;
            }
        }
    }
}
