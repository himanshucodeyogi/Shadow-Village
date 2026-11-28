using System.Collections;
using System.Collections.Generic;
using System.IO;
using Game.Core;
using Game.Player;
using Game.Save;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Game.Tests
{
    /// <summary>
    /// Shared setup for real-time PlayMode tests: saves go to a temp folder, spawned objects are
    /// cleaned up, and prefabs are loaded from the project.
    /// </summary>
    public abstract class PlayModeTestBase
    {
        protected const string PrefabRoot = "Assets/_Project/Prefabs";

        private readonly List<GameObject> spawned = new();

        protected string SaveDirectory { get; private set; }

        [SetUp]
        public void BaseSetUp()
        {
            SaveDirectory = Path.Combine(Path.GetTempPath(), "ShadowBladePlayTests", Path.GetRandomFileName());
            SaveManager.Instance.UseDirectory(SaveDirectory);
            GameManager.Instance.SetState(GameState.Playing);
        }

        [TearDown]
        public void BaseTearDown()
        {
            foreach (GameObject go in spawned)
                if (go != null)
                    Object.DestroyImmediate(go);
            spawned.Clear();
            GameManager.Instance.SetState(GameState.Menu);
            if (Directory.Exists(SaveDirectory))
                Directory.Delete(SaveDirectory, recursive: true);
        }

        /// <param name="configure">Runs before the instance's Awake, e.g. to set serialized fields.</param>
        protected GameObject Spawn(string prefabPath, Vector2 position, System.Action<GameObject> configure = null)
        {
#if UNITY_EDITOR
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabRoot}/{prefabPath}.prefab");
#else
            GameObject prefab = null;
#endif
            Assert.That(prefab, Is.Not.Null, $"missing prefab {prefabPath}");

            // Instantiating under an inactive parent delays Awake until the instance is moved out.
            var holder = new GameObject("SpawnHolder");
            holder.SetActive(false);
            GameObject instance = Object.Instantiate(prefab, position, Quaternion.identity, holder.transform);
            configure?.Invoke(instance);
            instance.transform.SetParent(null, true);
            Object.DestroyImmediate(holder);
            spawned.Add(instance);
            return instance;
        }

        protected static void SetField(Object target, string field, int value)
        {
#if UNITY_EDITOR
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
#endif
        }

        protected T Track<T>(T component) where T : Component
        {
            spawned.Add(component.gameObject);
            return component;
        }

        protected void Ground(float xMin, float xMax, float top = 0f)
        {
            var ground = new GameObject("TestGround") { layer = LayerMask.NameToLayer("Ground") };
            ground.transform.position = new Vector3((xMin + xMax) / 2f, top - 0.5f, 0f);
            ground.AddComponent<BoxCollider2D>().size = new Vector2(xMax - xMin, 1f);
            spawned.Add(ground);
        }

        protected PlayerController SpawnPlayer(Vector2 position) => Spawn("Player/Player", position).GetComponent<PlayerController>();

        /// <summary>A LevelManager wired to <paramref name="player"/> (created inactive so Awake sees its fields).</summary>
        protected LevelManager SpawnLevelManager(PlayerController player, int lives = 3)
        {
            var go = new GameObject("TestLevelManager");
            go.SetActive(false);
            var level = go.AddComponent<LevelManager>();
#if UNITY_EDITOR
            var settings = new SerializedObject(level);
            settings.FindProperty("player").objectReferenceValue = player;
            settings.FindProperty("startingLives").intValue = lives;
            settings.FindProperty("levelId").stringValue = "level_test";
            settings.ApplyModifiedPropertiesWithoutUndo();
#endif
            spawned.Add(go);
            go.SetActive(true);
            return level;
        }

        protected static IEnumerator WaitSeconds(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
                yield return null;
        }

        /// <summary>Waits (game time) until <paramref name="condition"/> holds or the timeout passes.</summary>
        protected static IEnumerator WaitUntil(System.Func<bool> condition, float timeout)
        {
            for (float t = 0f; t < timeout && !condition(); t += Time.deltaTime)
                yield return null;
        }
    }
}
