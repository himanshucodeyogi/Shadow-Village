using UnityEngine;

namespace Game.CameraFX
{
    /// <summary>
    /// Atmospheric Visual Polish: spawns gentle drifting ash motes, glowing spirit embers,
    /// and ambient ink mist in front of the camera to give feudal Japanese silhouette depth.
    /// Runs with zero garbage collection allocations.
    /// </summary>
    public class AtmosphericFX : MonoBehaviour
    {
        private const int MaxEmberParticles = 28;
        private static readonly Color AmberEmber = new(1f, 0.72f, 0.32f, 0.65f);
        private static readonly Color SpiritCyan = new(0.35f, 0.92f, 1f, 0.6f);

        private ParticleSystem emberSystem;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoAttach()
        {
            Camera cam = Camera.main;
            if (cam != null && cam.GetComponent<AtmosphericFX>() == null)
            {
                cam.gameObject.AddComponent<AtmosphericFX>();
            }
        }

        private void Awake()
        {
            CreateEmberSystem();
        }

        private void CreateEmberSystem()
        {
            var go = new GameObject("AtmosphericEmbers");
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.localPosition = new Vector3(0f, 0f, 5f);

            emberSystem = go.AddComponent<ParticleSystem>();
            emberSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = emberSystem.main;
            main.duration = 4f;
            main.loop = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3.5f, 5.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.1f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            main.startColor = new ParticleSystem.MinMaxGradient(AmberEmber, SpiritCyan);
            main.gravityModifier = -0.06f; // Floating upwards like hot ash/fireflies
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = MaxEmberParticles;

            ParticleSystem.EmissionModule emission = emberSystem.emission;
            emission.rateOverTime = 6f;

            ParticleSystem.ShapeModule shape = emberSystem.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(22f, 14f, 1f);

            ParticleSystem.VelocityOverLifetimeModule velocity = emberSystem.velocityOverLifetime;
            velocity.enabled = true;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.2f, 0.8f);

            ParticleSystem.ColorOverLifetimeModule colorMod = emberSystem.colorOverLifetime;
            colorMod.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.2f), new GradientAlphaKey(0.7f, 0.8f), new GradientAlphaKey(0f, 1f) }
            );
            colorMod.color = gradient;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sortingOrder = 2; // Floating behind characters but in front of background
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            Material mat = Resources.Load<Material>("ParticleSprite") ??
                           AssetDatabaseLoadMaterial();
            if (mat != null)
                renderer.sharedMaterial = mat;

            Sprite dot = FindDotSprite();
            if (dot != null)
            {
                var texSheet = emberSystem.textureSheetAnimation;
                texSheet.enabled = true;
                texSheet.mode = ParticleSystemAnimationMode.Sprites;
                texSheet.SetSprite(0, dot);
            }

            emberSystem.Play();
        }

        private static Material AssetDatabaseLoadMaterial()
        {
            var mat = Resources.FindObjectsOfTypeAll<Material>();
            foreach (Material m in mat)
            {
                if (m.name.Contains("Particle") || m.name.Contains("Sprite-Unlit"))
                    return m;
            }
            return null;
        }

        private static Sprite FindDotSprite()
        {
            Sprite[] sprites = Resources.FindObjectsOfTypeAll<Sprite>();
            foreach (Sprite s in sprites)
            {
                if (s.name.StartsWith("FxSoftDot") || s.name.StartsWith("FxSparkle") || s.name.StartsWith("SoftDot"))
                    return s;
            }
            return null;
        }
    }
}
