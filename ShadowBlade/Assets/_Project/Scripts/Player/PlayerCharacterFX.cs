using System.Collections;
using Game.CameraFX;
using Game.Player.States;
using Game.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Player
{
    /// <summary>
    /// Visual character polish:
    /// 1. Glowing cyan ninja eye glint with breathing pulse and i-frame flicker.
    /// 2. Atomic Katana Flash: multi-blade cross slashes, horizontal laser cutting beam,
    ///    real-time 2D Point Light flash, shockwave distortion, and screen flash flare.
    /// 3. Atomic Cross-Cut (X-Cut) impact flash on sliced enemies with camera micro-shake.
    /// </summary>
    public class PlayerCharacterFX : MonoBehaviour
    {
        private static readonly Color EyeColor = new(0.2f, 0.95f, 1f, 0.98f);
        private static readonly Color FlashCoreColor = new(1f, 1f, 1f, 0.98f);
        private static readonly Color FlashRimColor = new(0.15f, 0.92f, 1f, 0.95f);
        private static readonly Color LightColor = new(0.2f, 0.95f, 1f, 1f);

        private const float EyeHeight = 1.42f;
        private const float EyeForwardOffset = 0.16f;

        private PlayerController player;
        private SpriteRenderer eyeRenderer;

        // Atomic Katana Flash objects
        private GameObject slashContainer;
        private SpriteRenderer primaryArcRenderer;
        private SpriteRenderer counterArcRenderer;
        private SpriteRenderer slashBeamRenderer;
        private SpriteRenderer shockwaveRenderer;
        private Light2D flashPointLight;
        private GameObject screenFlashObject;
        private SpriteRenderer screenFlashRenderer;

        private Coroutine slashRoutine;
        private Coroutine screenFlashRoutine;

        private Sprite brushStrokeSprite;
        private Sprite softDotSprite;
        private Sprite squareSprite;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
            LoadSprites();
            CreateEyeGlint();
            CreateAtomicSlashFX();
            CreateScreenFlash();
        }

        private void LoadSprites()
        {
            brushStrokeSprite = Resources.Load<Sprite>("Placeholder/BrushStroke") ??
                                FindSpriteByName("BrushStroke");
            softDotSprite = Resources.Load<Sprite>("Placeholder/FxSoftDot") ??
                            FindSpriteByName("FxSoftDot");
            squareSprite = Resources.Load<Sprite>("Placeholder/Square") ??
                           FindSpriteByName("Square");
        }

        private void Start()
        {
            if (player != null && player.StateMachine != null)
                player.StateMachine.StateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            if (player != null && player.StateMachine != null)
                player.StateMachine.StateChanged -= OnStateChanged;

            if (screenFlashObject != null)
                Destroy(screenFlashObject);
        }

        // ---------- Glowing Eye Glint ----------

        private void CreateEyeGlint()
        {
            var eyeGo = new GameObject("NinjaEyeGlint");
            eyeGo.transform.SetParent(transform, worldPositionStays: false);
            eyeGo.transform.localPosition = new Vector3(EyeForwardOffset, EyeHeight, 0f);
            eyeGo.transform.localScale = new Vector3(0.2f, 0.2f, 1f);

            eyeRenderer = eyeGo.AddComponent<SpriteRenderer>();
            eyeRenderer.color = EyeColor;
            eyeRenderer.sortingOrder = 16;

            if (softDotSprite != null)
                eyeRenderer.sprite = softDotSprite;
        }

        // ---------- Atomic Katana Flash Architecture ----------

        private void CreateAtomicSlashFX()
        {
            slashContainer = new GameObject("AtomicKatanaFlash");
            slashContainer.transform.SetParent(transform, worldPositionStays: false);
            slashContainer.transform.localPosition = Vector3.zero;

            // 1. Primary crescent slash arc (wide high-speed arc)
            var primaryArcGo = new GameObject("PrimarySlashArc");
            primaryArcGo.transform.SetParent(slashContainer.transform, worldPositionStays: false);
            primaryArcRenderer = primaryArcGo.AddComponent<SpriteRenderer>();
            primaryArcRenderer.sprite = brushStrokeSprite;
            primaryArcRenderer.color = FlashRimColor;
            primaryArcRenderer.sortingOrder = 15;

            // 2. Secondary counter-cut crescent (cross-cut intersecting arc)
            var counterArcGo = new GameObject("CounterSlashArc");
            counterArcGo.transform.SetParent(slashContainer.transform, worldPositionStays: false);
            counterArcRenderer = counterArcGo.AddComponent<SpriteRenderer>();
            counterArcRenderer.sprite = brushStrokeSprite;
            counterArcRenderer.color = FlashCoreColor;
            counterArcRenderer.sortingOrder = 16;

            // 3. Dimensional cutting laser beam (horizontal trajectory line)
            var beamGo = new GameObject("SlashLaserBeam");
            beamGo.transform.SetParent(slashContainer.transform, worldPositionStays: false);
            slashBeamRenderer = beamGo.AddComponent<SpriteRenderer>();
            slashBeamRenderer.sprite = brushStrokeSprite ?? squareSprite;
            slashBeamRenderer.color = FlashCoreColor;
            slashBeamRenderer.sortingOrder = 17;

            // 4. Expanding shockwave ring
            var shockwaveGo = new GameObject("ShockwaveRing");
            shockwaveGo.transform.SetParent(slashContainer.transform, worldPositionStays: false);
            shockwaveRenderer = shockwaveGo.AddComponent<SpriteRenderer>();
            shockwaveRenderer.sprite = softDotSprite;
            shockwaveRenderer.color = new Color(0.3f, 0.95f, 1f, 0.5f);
            shockwaveRenderer.sortingOrder = 13;

            // 5. Dynamic 2D Point Light (casts real-time radiant glow onto world & enemies)
            var lightGo = new GameObject("FlashPointLight");
            lightGo.transform.SetParent(slashContainer.transform, worldPositionStays: false);
            flashPointLight = lightGo.AddComponent<Light2D>();
            flashPointLight.lightType = Light2D.LightType.Point;
            flashPointLight.color = LightColor;
            flashPointLight.intensity = 0f;
            flashPointLight.pointLightInnerRadius = 0.8f;
            flashPointLight.pointLightOuterRadius = 5.2f;

            slashContainer.SetActive(false);
        }

        // ---------- Camera Screen Flash Flare ----------

        private void CreateScreenFlash()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;

            screenFlashObject = new GameObject("AtomicScreenFlashOverlay");
            screenFlashObject.transform.SetParent(cam.transform, worldPositionStays: false);
            screenFlashObject.transform.localPosition = new Vector3(0f, 0f, 1f);
            screenFlashObject.transform.localScale = new Vector3(32f, 20f, 1f);

            screenFlashRenderer = screenFlashObject.AddComponent<SpriteRenderer>();
            screenFlashRenderer.sprite = squareSprite;
            screenFlashRenderer.color = new Color(0.6f, 0.95f, 1f, 0f);
            screenFlashRenderer.sortingOrder = 99; // In front of everything for split-second flash
            screenFlashObject.SetActive(false);
        }

        private void OnStateChanged(PlayerStateId from, PlayerStateId to)
        {
            if (to == PlayerStateId.Dash)
                TriggerAtomicFlash();
        }

        public void TriggerAtomicFlash()
        {
            if (slashRoutine != null)
                StopCoroutine(slashRoutine);
            slashRoutine = StartCoroutine(PlayAtomicFlashRoutine());

            if (screenFlashRoutine != null)
                StopCoroutine(screenFlashRoutine);
            screenFlashRoutine = StartCoroutine(PlayScreenFlashRoutine());

            CameraShake.Shake(0.12f);
        }

        private IEnumerator PlayAtomicFlashRoutine()
        {
            if (slashContainer == null)
                yield break;

            int facing = player != null ? player.Motor.Facing : 1;
            slashContainer.transform.localPosition = new Vector3(facing * 0.85f, 0.92f, 0f);
            slashContainer.SetActive(true);

            // Setup primary crescent arc
            primaryArcRenderer.transform.localPosition = new Vector3(0.15f * facing, 0f, 0f);
            primaryArcRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, facing > 0 ? -18f : 198f);
            primaryArcRenderer.transform.localScale = new Vector3(facing * 1.8f, 1.6f, 1f);

            // Setup counter-cut cross arc
            counterArcRenderer.transform.localPosition = new Vector3(0.35f * facing, 0.1f, 0f);
            counterArcRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, facing > 0 ? 35f : 145f);
            counterArcRenderer.transform.localScale = new Vector3(facing * 1.4f, -1.3f, 1f);

            // Setup trajectory laser beam
            slashBeamRenderer.transform.localPosition = new Vector3(-0.5f * facing, 0f, 0f);
            slashBeamRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, facing > 0 ? 0f : 180f);
            slashBeamRenderer.transform.localScale = new Vector3(3.2f, 0.35f, 1f);

            // Setup shockwave
            shockwaveRenderer.transform.localPosition = Vector3.zero;
            shockwaveRenderer.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

            float duration = 0.18f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float progress = t / duration;
                float easeOut = 1f - Mathf.Pow(1f - progress, 3);
                float fade = 1f - progress;

                // Scale and fade primary arc
                Color c1 = Color.Lerp(FlashCoreColor, FlashRimColor, progress);
                c1.a = fade * FlashRimColor.a;
                primaryArcRenderer.color = c1;
                primaryArcRenderer.transform.localScale = new Vector3(
                    facing * Mathf.Lerp(1.6f, 2.3f, easeOut),
                    Mathf.Lerp(1.4f, 2.0f, easeOut),
                    1f
                );

                // Scale and fade counter arc
                Color c2 = FlashCoreColor;
                c2.a = fade * 0.9f;
                counterArcRenderer.color = c2;
                counterArcRenderer.transform.localScale = new Vector3(
                    facing * Mathf.Lerp(1.2f, 1.9f, easeOut),
                    -Mathf.Lerp(1.1f, 1.7f, easeOut),
                    1f
                );

                // Stretch and fade laser beam
                Color cBeam = FlashCoreColor;
                cBeam.a = Mathf.Pow(fade, 2f);
                slashBeamRenderer.color = cBeam;
                slashBeamRenderer.transform.localScale = new Vector3(
                    Mathf.Lerp(2.8f, 4.8f, easeOut),
                    Mathf.Lerp(0.35f, 0.05f, progress),
                    1f
                );

                // Expand shockwave
                Color cShock = FlashRimColor;
                cShock.a = fade * 0.45f;
                shockwaveRenderer.color = cShock;
                float shockScale = Mathf.Lerp(0.4f, 2.8f, easeOut);
                shockwaveRenderer.transform.localScale = new Vector3(shockScale, shockScale, 1f);

                // Dynamic 2D Light pulse
                if (flashPointLight != null)
                {
                    flashPointLight.intensity = Mathf.Lerp(3.6f, 0f, progress * progress);
                    flashPointLight.pointLightOuterRadius = Mathf.Lerp(5.2f, 6.5f, progress);
                }

                yield return null;
            }

            if (flashPointLight != null)
                flashPointLight.intensity = 0f;

            slashContainer.SetActive(false);
            slashRoutine = null;
        }

        private IEnumerator PlayScreenFlashRoutine()
        {
            if (screenFlashObject == null)
            {
                CreateScreenFlash();
                if (screenFlashObject == null)
                    yield break;
            }

            screenFlashObject.SetActive(true);
            float flashDuration = 0.07f;
            Color flashColor = new(0.7f, 0.95f, 1f, 0.22f); // Electric cyan lens flash

            for (float t = 0f; t < flashDuration; t += Time.deltaTime)
            {
                float a = Mathf.Lerp(flashColor.a, 0f, t / flashDuration);
                screenFlashRenderer.color = new Color(flashColor.r, flashColor.g, flashColor.b, a);
                yield return null;
            }

            screenFlashObject.SetActive(false);
            screenFlashRoutine = null;
        }

        // ---------- Enemy Atomic X-Cut Flash on Hit ----------

        public void OnEnemyCut(Vector2 hitPosition)
        {
            StartCoroutine(SpawnEnemyCutFlashRoutine(hitPosition));
            CameraShake.Shake(0.18f);
        }

        private IEnumerator SpawnEnemyCutFlashRoutine(Vector2 pos)
        {
            var cutGo = new GameObject("AtomicEnemyXCut");
            cutGo.transform.position = pos;

            // Slash line 1 (diagonal +45 deg)
            var slash1 = new GameObject("CutSlash1");
            slash1.transform.SetParent(cutGo.transform, worldPositionStays: false);
            slash1.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            var sr1 = slash1.AddComponent<SpriteRenderer>();
            sr1.sprite = brushStrokeSprite ?? squareSprite;
            sr1.color = FlashCoreColor;
            sr1.sortingOrder = 22;

            // Slash line 2 (diagonal -45 deg)
            var slash2 = new GameObject("CutSlash2");
            slash2.transform.SetParent(cutGo.transform, worldPositionStays: false);
            slash2.transform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            var sr2 = slash2.AddComponent<SpriteRenderer>();
            sr2.sprite = brushStrokeSprite ?? squareSprite;
            sr2.color = FlashRimColor;
            sr2.sortingOrder = 23;

            // Dynamic point light on cut impact
            var cutLight = cutGo.AddComponent<Light2D>();
            cutLight.lightType = Light2D.LightType.Point;
            cutLight.color = FlashRimColor;
            cutLight.intensity = 3.0f;
            cutLight.pointLightOuterRadius = 4.0f;

            float duration = 0.14f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float p = t / duration;
                float fade = 1f - p;
                float scaleX = Mathf.Lerp(1.4f, 2.4f, p);
                float scaleY = Mathf.Lerp(0.3f, 0.05f, p);

                slash1.transform.localScale = new Vector3(scaleX, scaleY, 1f);
                slash2.transform.localScale = new Vector3(scaleX, scaleY, 1f);

                Color c1 = FlashCoreColor;
                c1.a = fade;
                sr1.color = c1;

                Color c2 = FlashRimColor;
                c2.a = fade;
                sr2.color = c2;

                cutLight.intensity = Mathf.Lerp(3.0f, 0f, p);
                yield return null;
            }

            Destroy(cutGo);
        }

        // ---------- LateUpdate for Glowing Eye Glint ----------

        private void LateUpdate()
        {
            if (player == null || eyeRenderer == null)
                return;

            PlayerStateId state = player.StateMachine.CurrentId;
            bool isVisible = state != PlayerStateId.Dead && state != PlayerStateId.Disguise;
            eyeRenderer.enabled = isVisible;

            if (!isVisible)
                return;

            int facing = player.Motor.Facing;
            float pulse = 1f + 0.15f * Mathf.Sin(Time.time * 7f);
            eyeRenderer.transform.localPosition = new Vector3(facing * EyeForwardOffset, EyeHeight, 0f);
            eyeRenderer.transform.localScale = new Vector3(0.2f * pulse, 0.2f * pulse, 1f);

            // Eye flickers slightly during i-frames blinking
            if (player.Health.IsBlinking)
                eyeRenderer.enabled = Mathf.Repeat(Time.time * 12f, 1f) >= 0.5f;
        }

        private Sprite FindSpriteByName(string spriteName)
        {
            Sprite[] sprites = Resources.FindObjectsOfTypeAll<Sprite>();
            foreach (Sprite s in sprites)
            {
                if (s.name.StartsWith(spriteName))
                    return s;
            }
            return null;
        }
    }
}
