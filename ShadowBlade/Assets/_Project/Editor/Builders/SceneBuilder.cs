using Game.Audio;
using Game.CameraFX;
using Game.Core;
using Game.Player;
using Game.Utils;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static Game.Editor.Builders.BuildUtil;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Scene plumbing shared by every level (camera rig, parallax, post-processing, UI, managers
    /// hooks) plus the Main Menu and the dev test room.
    /// </summary>
    internal static class SceneBuilder
    {
        private const string Root = "Assets/_Project";
        private const string TemplateScene = Root + "/Rendering/SceneTemplates/URP2DSceneTemplate.unity";
        private const string VolumeProfilePath = Root + "/Rendering/GameplayVolumeProfile.asset";
        private static readonly Color Sky = new(0.42f, 0.53f, 0.48f);

        /// <summary>Starts a scene at <paramref name="path"/> from the URP 2D template (camera + global light), keeping its GUID.</summary>
        public static Scene NewScene(string path, Color background)
        {
            Scene scene = EditorSceneManager.OpenScene(TemplateScene, OpenSceneMode.Single);
            EditorSceneManager.SaveScene(scene, path);
            Camera camera = Object.FindAnyObjectByType<Camera>();
            camera.backgroundColor = background;
            camera.orthographicSize = 6f;
            return scene;
        }

        public static void Save(Scene scene)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        // ---------------------------------------------------------------- gameplay rig

        /// <summary>Camera, parallax, post-processing, UI, music and the LevelManager for a level.</summary>
        public static void GameplayRig(Art art, GameObject levelUi, GameObject touchControls, PlayerController player,
            Rect bounds, string levelId, string nextLevelId, int lives, bool unlimitedLives = false)
        {
            Camera camera = Object.FindAnyObjectByType<Camera>();
            camera.backgroundColor = Sky;
            camera.gameObject.AddComponent<CinemachineBrain>();
            camera.gameObject.AddComponent<PostProcessingQuality>();
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            var boundsObject = new GameObject("CameraBounds") { layer = Layer("Ignore Raycast") };
            var boundsShape = boundsObject.AddComponent<PolygonCollider2D>();
            boundsShape.isTrigger = true;
            boundsShape.points = new[]
            {
                new Vector2(bounds.xMin, bounds.yMin), new Vector2(bounds.xMax, bounds.yMin),
                new Vector2(bounds.xMax, bounds.yMax), new Vector2(bounds.xMin, bounds.yMax),
            };

            // PRD 6.10 / Sec. 10: damping 0.3 s, look-ahead 0.3 s, orthographic size 6.
            var followCamera = new GameObject("CM Follow Camera");
            followCamera.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
            var cinemachine = followCamera.AddComponent<CinemachineCamera>();
            cinemachine.Follow = player.transform;
            LensSettings lens = cinemachine.Lens;
            lens.OrthographicSize = 6f;
            cinemachine.Lens = lens;
            var composer = followCamera.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = 10f;
            composer.TargetOffset = new Vector3(0f, 1.5f, 0f);
            composer.Damping = new Vector3(0.3f, 0.3f, 0f);
            composer.Lookahead = new LookaheadSettings { Enabled = true, Time = 0.3f, Smoothing = 5f, IgnoreY = true };
            followCamera.AddComponent<CinemachineConfiner2D>().BoundingShape2D = boundsShape;
            followCamera.AddComponent<CinemachineImpulseListener>();

            var shakeObject = new GameObject("CameraShake");
            var impulse = shakeObject.AddComponent<CinemachineImpulseSource>();
            impulse.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            impulse.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            impulse.ImpulseDefinition.ImpulseDuration = 0.2f;
            shakeObject.AddComponent<CameraShake>();

            var volume = new GameObject("Global Volume").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = GameplayVolumeProfile();

            BuildParallax(art, player.transform.position.x);

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            PrefabUtility.InstantiatePrefab(levelUi);
            PrefabUtility.InstantiatePrefab(touchControls);
            Set(new GameObject("Music").AddComponent<SceneMusic>(), ("music", MusicId.Gameplay));

            var level = new GameObject("LevelManager").AddComponent<LevelManager>();
            Set(level, ("levelId", levelId), ("nextLevelId", nextLevelId), ("player", player), ("startingLives", lives),
                ("unlimitedLives", unlimitedLives));
        }

        private static void BuildParallax(Art art, float startX)
        {
            var background = new GameObject("Parallax").transform;
            ParallaxLayer(background, "Mountains", art.Mountains, startX, 0.1f, -1.2f, 8f, Color.white, -100, 0f);
            ParallaxLayer(background, "Bamboo", art.Bamboo, startX, 0.3f, 0f, 14f, new Color(1f, 1f, 1f, 0.92f), -90, 0f);
            ParallaxLayer(background, "Fog", art.Fog, startX, 1.15f, -3.6f, 6f, new Color(1f, 1f, 1f, 0.4f), 40, 0.25f);
        }

        private static void ParallaxLayer(Transform parent, string name, Sprite sprite, float startX,
            float factor, float verticalOffset, float height, Color color, int sortingOrder, float drift)
        {
            // Half the widest view (21:9 at orthographic size 6 is ~25 units) plus margin, on both
            // sides, plus one tile so wrapping never shows an edge.
            const float halfView = 16f;
            float tileWidth = sprite.bounds.size.x;
            float width = 2f * (halfView + tileWidth);

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(startX, verticalOffset, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = new Vector2(width, height);
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            Set(go.AddComponent<ParallaxLayer>(), ("factor", factor), ("verticalOffset", verticalOffset), ("drift", drift), ("tileWidth", tileWidth));
        }

        // PRD 6.11: bloom, vignette, color grading.
        private static VolumeProfile GameplayVolumeProfile()
        {
            VolumeProfile profile = LoadOrCreate<VolumeProfile>(VolumeProfilePath);
            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.intensity.Override(0.55f);
            bloom.threshold.Override(0.85f);
            Vignette vignette = GetOrAdd<Vignette>(profile);
            vignette.intensity.Override(0.32f);
            vignette.smoothness.Override(0.45f);
            ColorAdjustments grading = GetOrAdd<ColorAdjustments>(profile);
            grading.contrast.Override(12f);
            grading.saturation.Override(-10f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component))
                return component;
            component = profile.Add<T>(true);
            component.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        // ---------------------------------------------------------------- main menu

        public static void BuildMainMenu(Art art)
        {
            Scene scene = NewScene(Root + "/Scenes/MainMenu.unity", new Color(0.05f, 0.06f, 0.06f));
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Set(new GameObject("Music").AddComponent<SceneMusic>(), ("music", MusicId.Menu));
            UiBuilder.BuildMainMenu(art);
            Save(scene);
        }

        // ---------------------------------------------------------------- dev test room

        /// <summary>Movement course from M1 plus a combat zone with every enemy and trap (development builds).</summary>
        public static void BuildTestRoom(Art art, Prefabs prefabs, GameObject levelUi, GameObject touchControls)
        {
            Scene scene = NewScene($"{Root}/Scenes/Dev/{SceneNames.MovementTestRoom}.unity", Sky);
            var kit = new LevelKit(art, prefabs);

            kit.Block("LeftWall", -12f, -10f, -4f, 14f, grass: false);
            kit.Block("FloorA", -10f, 20f, -4f, 0f);
            kit.Block("Step_1u", 2f, 5f, 0f, 1f);
            kit.Block("Platform_TapJump", 7f, 10f, 1.0f, 1.4f);
            kit.Block("Platform_FullJump", 12f, 15f, 2.6f, 3.0f);
            kit.Block("Pit1_3u", 20f, 23f, -4f, -3f);
            kit.Block("FloorB", 23f, 33f, -4f, 0f);
            kit.Block("LowCeiling", 26f, 30f, 2.6f, 3.2f);
            kit.Block("Pit2_5u", 33f, 38f, -4f, -3f);
            kit.Block("FloorC", 38f, 50f, -4f, 0f);
            kit.Block("Ledge_DoubleJump", 42f, 46f, 4.8f, 5.2f);
            kit.Block("Pit3_8u_DoubleJump", 50f, 58f, -4f, -3f);
            kit.Block("FloorD", 58f, 140f, -4f, 0f);
            kit.Block("Wall_4u_DoubleJump", 68f, 69f, 0f, 4f);

            // Combat zone
            kit.Checkpoint(82f, 0f);
            kit.Enemy(prefabs.Spearman, 92f, 0f);
            kit.Enemy(prefabs.Swordsman, 104f, 0f);
            kit.Block("GunnerTower", 113f, 115f, 0f, 2.5f);
            kit.Enemy(prefabs.Gunner, 114f, 2.5f);
            kit.Spikes(119f, 121f, 0f);
            kit.SpearTrap(124f, 0f, 0f);
            kit.SwingingBall(128.5f, 6.5f, 0f);
            kit.SwitchAndGate(132f, 136f, 0f);
            kit.Block("GateRock", 134.8f, 137.2f, 4.1f, 14f, grass: false);
            kit.Block("RightWall", 140f, 142f, -4f, 14f, grass: false);
            kit.CoinLine(-8f, 0f, 0.6f);

            PlayerController player = kit.Player(new Vector2(-6f, 0.05f));
            GameplayRig(art, levelUi, touchControls, player, new Rect(-12f, -4f, 154f, 18f), "test_room", "", 99);
            Set(new GameObject("DevStatsOverlay").AddComponent<DevStatsOverlay>(), ("player", player));
            Save(scene);
        }
    }
}
