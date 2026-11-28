using Game.Utils;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Builders
{
    /// <summary>All particle effect prefabs (PRD 6.11).</summary>
    internal sealed class Vfx
    {
        public GameObject InkSplatter, LandDust, DashSparks, Smoke, CoinSparkle, GemShine, ScrollSparkle, ImpactSpark, CheckpointFlame;
    }

    /// <summary>Builds the particle prefabs: one-shots are pooled through VfxPool / PooledVfx.</summary>
    internal static class VfxBuilder
    {
        private const string Folder = "Assets/_Project/Prefabs/VFX";
        private const string MaterialPath = "Assets/_Project/Materials/ParticleSprite.mat";
        private const int SortingOrder = 20;

        private struct Burst
        {
            public string Name;
            public Sprite Sprite;
            public int Count;
            public Vector2 Lifetime, Speed, Size;
            public float Gravity;
            public Color ColorA, ColorB;
            public float Radius, Arc, ArcRotation;
            public float EndSize;
            public bool AlignToVelocity;
            public float PoolLifetime;
        }

        public static Vfx Build(Art art)
        {
            Material material = CreateMaterial();
            var ink = new Color(0.05f, 0.05f, 0.06f);
            var blood = new Color(0.35f, 0.02f, 0.04f);

            return new Vfx
            {
                InkSplatter = CreateBurst(material, new Burst
                {
                    Name = "InkSplatter", Sprite = art.InkBlob, Count = 18, Lifetime = new(0.5f, 0.9f), Speed = new(3f, 7f),
                    Size = new(0.15f, 0.45f), Gravity = 1.5f, ColorA = ink, ColorB = blood, Radius = 0.2f, Arc = 360f, EndSize = 0.6f, PoolLifetime = 1.2f,
                }),
                LandDust = CreateBurst(material, new Burst
                {
                    Name = "LandDust", Sprite = art.SoftDot, Count = 6, Lifetime = new(0.3f, 0.45f), Speed = new(1f, 2.5f),
                    Size = new(0.2f, 0.4f), Gravity = 0f, ColorA = new Color(0.7f, 0.75f, 0.72f, 0.5f), ColorB = new Color(0.6f, 0.65f, 0.62f, 0.35f),
                    Radius = 0.25f, Arc = 180f, EndSize = 1.8f, PoolLifetime = 0.6f,
                }),
                DashSparks = CreateBurst(material, new Burst
                {
                    Name = "DashSparks", Sprite = art.Spark, Count = 12, Lifetime = new(0.15f, 0.3f), Speed = new(5f, 11f),
                    Size = new(0.3f, 0.6f), Gravity = 0f, ColorA = new Color(0.55f, 0.9f, 1f), ColorB = Color.white,
                    Radius = 0.3f, Arc = 70f, ArcRotation = 145f, EndSize = 0.3f, AlignToVelocity = true, PoolLifetime = 0.5f,
                }),
                Smoke = CreateBurst(material, new Burst
                {
                    Name = "Smoke", Sprite = art.SoftDot, Count = 14, Lifetime = new(0.45f, 0.7f), Speed = new(0.5f, 1.8f),
                    Size = new(0.5f, 1.0f), Gravity = -0.15f, ColorA = new Color(0.92f, 0.92f, 0.94f, 0.85f), ColorB = new Color(0.75f, 0.78f, 0.8f, 0.7f),
                    Radius = 0.35f, Arc = 360f, EndSize = 1.7f, PoolLifetime = 0.9f,
                }),
                CoinSparkle = CreateBurst(material, new Burst
                {
                    Name = "CoinSparkle", Sprite = art.Sparkle, Count = 6, Lifetime = new(0.25f, 0.4f), Speed = new(0.5f, 1.6f),
                    Size = new(0.15f, 0.3f), Gravity = 0f, ColorA = new Color(1f, 0.92f, 0.45f), ColorB = Color.white,
                    Radius = 0.1f, Arc = 360f, EndSize = 0.2f, PoolLifetime = 0.5f,
                }),
                GemShine = CreateBurst(material, new Burst
                {
                    Name = "GemShine", Sprite = art.Sparkle, Count = 10, Lifetime = new(0.35f, 0.6f), Speed = new(1f, 2.6f),
                    Size = new(0.2f, 0.4f), Gravity = 0f, ColorA = new Color(0.5f, 0.85f, 1f), ColorB = Color.white,
                    Radius = 0.15f, Arc = 360f, EndSize = 0.2f, PoolLifetime = 0.7f,
                }),
                ScrollSparkle = CreateBurst(material, new Burst
                {
                    Name = "ScrollSparkle", Sprite = art.Sparkle, Count = 14, Lifetime = new(0.4f, 0.8f), Speed = new(1f, 3f),
                    Size = new(0.2f, 0.45f), Gravity = -0.3f, ColorA = new Color(1f, 0.85f, 0.5f), ColorB = new Color(1f, 0.4f, 0.3f),
                    Radius = 0.2f, Arc = 360f, EndSize = 0.2f, PoolLifetime = 0.9f,
                }),
                ImpactSpark = CreateBurst(material, new Burst
                {
                    Name = "ImpactSpark", Sprite = art.Spark, Count = 7, Lifetime = new(0.12f, 0.22f), Speed = new(3f, 6f),
                    Size = new(0.15f, 0.3f), Gravity = 0f, ColorA = new Color(1f, 0.9f, 0.6f), ColorB = Color.white,
                    Radius = 0.05f, Arc = 360f, EndSize = 0.3f, AlignToVelocity = true, PoolLifetime = 0.4f,
                }),
                CheckpointFlame = CreateFlame(material, art.SoftDot),
            };
        }

        private static Material CreateMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
                material = new Material(shader) { name = "ParticleSprite" };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            return material;
        }

        private static GameObject CreateBurst(Material material, Burst burst)
        {
            var go = new GameObject(burst.Name);
            ParticleSystem system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = system.main;
            main.duration = 0.3f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(burst.Lifetime.x, burst.Lifetime.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(burst.Speed.x, burst.Speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(burst.Size.x, burst.Size.y);
            main.startRotation = burst.AlignToVelocity ? new ParticleSystem.MinMaxCurve(0f) : new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(burst.ColorA, burst.ColorB);
            main.gravityModifier = burst.Gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 64;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst.Count) });

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = burst.Radius;
            shape.arc = burst.Arc;
            shape.rotation = new Vector3(0f, 0f, burst.ArcRotation);

            ConfigureLook(system, material, burst.Sprite, burst.EndSize, burst.AlignToVelocity, fadeColor: null);

            var pooled = go.AddComponent<PooledVfx>();
            var settings = new SerializedObject(pooled);
            settings.FindProperty("lifetime").floatValue = burst.PoolLifetime;
            settings.ApplyModifiedPropertiesWithoutUndo();

            return Save(go, burst.Name);
        }

        /// <summary>Looping blue flame for lit checkpoints; lives on the checkpoint, not pooled.</summary>
        private static GameObject CreateFlame(Material material, Sprite sprite)
        {
            var go = new GameObject("CheckpointFlame");
            ParticleSystem system = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.4f);
            main.startColor = new Color(0.45f, 0.8f, 1f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 40;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 20f;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.08f;
            shape.arc = 60f;
            shape.rotation = new Vector3(0f, 0f, 60f);

            ConfigureLook(system, material, sprite, 0.2f, false, new Color(0.15f, 0.35f, 1f));
            return Save(go, "CheckpointFlame");
        }

        private static void ConfigureLook(ParticleSystem system, Material material, Sprite sprite, float endSize, bool alignToVelocity, Color? fadeColor)
        {
            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = system.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            Color end = fadeColor ?? Color.white;
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(end, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = gradient;

            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, endSize));

            ParticleSystem.TextureSheetAnimationModule sheet = system.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Sprites;
            sheet.AddSprite(sprite);

            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = SortingOrder;
            renderer.alignment = alignToVelocity ? ParticleSystemRenderSpace.Velocity : ParticleSystemRenderSpace.View;
        }

        private static GameObject Save(GameObject go, string name)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Folder}/{name}.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
