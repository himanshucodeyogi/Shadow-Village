using Game.Collectibles;
using Game.LevelObjects;
using Game.Player;
using Game.Traps;
using UnityEditor;
using UnityEngine;
using static Game.Editor.Builders.BuildUtil;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Level building blocks used by the level builders: ground with grass silhouettes, spikes,
    /// enemies, traps, checkpoints, collectibles, hints and secret areas. Coordinates are world
    /// units; ground "top" is the walkable surface.
    /// </summary>
    internal sealed class LevelKit
    {
        private static readonly Color GroundColor = new(0.06f, 0.07f, 0.07f);

        private readonly Art art;
        private readonly Prefabs prefabs;
        private readonly Transform ground;
        private readonly Transform entities;
        private readonly Transform pickups;
        private readonly Transform zones;
        private int coinCount;

        public LevelKit(Art art, Prefabs prefabs)
        {
            this.art = art;
            this.prefabs = prefabs;
            ground = new GameObject("Ground").transform;
            entities = new GameObject("Entities").transform;
            pickups = new GameObject("Pickups").transform;
            zones = new GameObject("Zones").transform;
        }

        public int CoinCount => coinCount;

        // ---------------------------------------------------------------- terrain

        /// <summary>A solid block on the Ground layer, with a grass fringe along its top.</summary>
        public GameObject Block(string name, float xMin, float xMax, float yMin, float yMax, bool grass = true)
        {
            var block = new GameObject(name) { layer = Layer("Ground") };
            block.transform.SetParent(ground, false);
            block.transform.position = new Vector3((xMin + xMax) / 2f, (yMin + yMax) / 2f, 0f);
            block.transform.localScale = new Vector3(xMax - xMin, yMax - yMin, 1f);
            var renderer = block.AddComponent<SpriteRenderer>();
            renderer.sprite = art.Square;
            renderer.color = GroundColor;
            block.AddComponent<BoxCollider2D>();

            if (grass)
                GrassStrip(ground, name + "Grass", xMin, xMax, yMax, 1);
            return block;
        }

        private SpriteRenderer GrassStrip(Transform parent, string name, float xMin, float xMax, float top, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((xMin + xMax) / 2f, top + 0.17f, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = art.GrassTop;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = new Vector2(xMax - xMin + 0.2f, 0.5f);
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        public void Spikes(float xMin, float xMax, float top)
        {
            var go = new GameObject("Spikes") { layer = Layer("Hazard") };
            go.transform.SetParent(ground, false);
            go.transform.position = new Vector3((xMin + xMax) / 2f, top, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = art.Spikes;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = new Vector2(xMax - xMin, 0.625f);
            renderer.sortingOrder = 2;
            var collider = go.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(xMax - xMin - 0.2f, 0.4f);
            collider.offset = new Vector2(0f, 0.2f);
            go.AddComponent<Hazard>();
        }

        /// <summary>Wide trigger below the level: falling in costs a life and respawns at the checkpoint.</summary>
        public void DeathZone(float xMin, float xMax, float y)
        {
            var go = new GameObject("DeathZone") { layer = Layer("Hazard") };
            go.transform.SetParent(zones, false);
            go.transform.position = new Vector3((xMin + xMax) / 2f, y, 0f);
            var collider = go.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(xMax - xMin, 2f);
            go.AddComponent<Hazard>();
        }

        // ---------------------------------------------------------------- characters and objects

        public PlayerController Player(Vector2 position)
        {
            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.Player);
            player.transform.position = position;
            return player.GetComponent<PlayerController>();
        }

        public GameObject Enemy(GameObject prefab, float x, float y, int facing = -1)
        {
            GameObject enemy = Place(prefab, entities, new Vector2(x, y));
            var ai = enemy.GetComponent<Game.Enemies.EnemyBase>();
            Set(ai, ("startFacing", facing));
            return enemy;
        }

        public void SwingingBall(float pivotX, float pivotY, float phase, float amplitude = 50f, float period = 2.4f)
        {
            GameObject ball = Place(prefabs.SwingingBall, entities, new Vector2(pivotX, pivotY));
            Set(ball.GetComponent<SwingingHazard>(), ("phase", phase), ("amplitude", amplitude), ("period", period));
        }

        public void SpearTrap(float x, float top, float timeOffset)
        {
            GameObject trap = Place(prefabs.SpearTrap, entities, new Vector2(x, top));
            Set(trap.GetComponent<SpearTrap>(), ("timeOffset", timeOffset));
        }

        public void Checkpoint(float x, float top) => Place(prefabs.Checkpoint, entities, new Vector2(x, top));

        public void ExitShrine(float x, float top) => Place(prefabs.ExitShrine, entities, new Vector2(x, top));

        /// <summary>A gate with no switch, opened by script (the boss arena's exit).</summary>
        public Gate ScriptedGate(float x, float top) => Place(prefabs.Gate, entities, new Vector2(x, top)).GetComponent<Gate>();

        public void SwitchAndGate(float switchX, float gateX, float top)
        {
            GameObject gate = Place(prefabs.Gate, entities, new Vector2(gateX, top));
            GameObject target = Place(prefabs.Switch, entities, new Vector2(switchX, top));
            Set(target.GetComponent<ShurikenSwitch>(), ("gate", gate.GetComponent<Gate>()));
        }

        // ---------------------------------------------------------------- pickups

        public void Coin(float x, float y)
        {
            Place(prefabs.Coin, pickups, new Vector2(x, y));
            coinCount++;
        }

        /// <summary>A row of coins from x0 to x1 at height y, about one per unit.</summary>
        public void CoinLine(float x0, float x1, float y, float spacing = 1f)
        {
            for (float x = x0; x <= x1 + 0.01f; x += spacing)
                Coin(x, y);
        }

        /// <summary>A jump arc of coins between x0 and x1 peaking <paramref name="height"/> above y.</summary>
        public void CoinArc(float x0, float x1, float y, float height, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : i / (count - 1f);
                Coin(Mathf.Lerp(x0, x1, t), y + 4f * height * t * (1f - t));
            }
        }

        public void Gem(string id, float x, float y) => SetId(Place(prefabs.Gem, pickups, new Vector2(x, y)), id);

        public void Scroll(string id, float x, float y) => SetId(Place(prefabs.Scroll, pickups, new Vector2(x, y)), id);

        private static void SetId(GameObject pickup, string id) => Set(pickup.GetComponent<Collectible>(), ("id", id));

        // ---------------------------------------------------------------- zones

        public void Hint(float xMin, float xMax, string keyboardText, string touchText)
        {
            BoxCollider2D zone = Zone("Hint", xMin, xMax, 0f, 6f);
            Set(zone.gameObject.AddComponent<TutorialHint>(), ("keyboardText", keyboardText), ("touchText", touchText));
        }

        /// <summary>
        /// A hidden nook: black foreground silhouettes cover xMin..xMax up to <paramref name="coverTop"/>
        /// and fade out while the player stands inside (PRD Sec. 9).
        /// </summary>
        public void SecretArea(float xMin, float xMax, float floor, float coverTop)
        {
            var cover = new GameObject("SecretCover");
            cover.transform.SetParent(zones, false);
            cover.transform.position = new Vector3((xMin + xMax) / 2f, (floor + coverTop) / 2f, 0f);
            cover.transform.localScale = new Vector3(xMax - xMin, coverTop - floor, 1f);
            var renderer = cover.AddComponent<SpriteRenderer>();
            renderer.sprite = art.Square;
            renderer.color = GroundColor;
            renderer.sortingOrder = 30;
            SpriteRenderer grass = GrassStrip(zones, "SecretCoverGrass", xMin, xMax, coverTop, 31);

            BoxCollider2D zone = Zone("SecretArea", xMin + 0.4f, xMax - 0.4f, floor, coverTop);
            var area = zone.gameObject.AddComponent<SecretArea>();
            var serialized = new SerializedObject(area);
            SerializedProperty covers = serialized.FindProperty("covers");
            covers.arraySize = 2;
            covers.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            covers.GetArrayElementAtIndex(1).objectReferenceValue = grass;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private BoxCollider2D Zone(string name, float xMin, float xMax, float yMin, float yMax)
        {
            var go = new GameObject(name) { layer = Layer("Trigger") };
            go.transform.SetParent(zones, false);
            go.transform.position = new Vector3((xMin + xMax) / 2f, (yMin + yMax) / 2f, 0f);
            var collider = go.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(xMax - xMin, yMax - yMin);
            return collider;
        }

        private static GameObject Place(GameObject prefab, Transform parent, Vector2 position)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.position = position;
            return instance;
        }
    }
}
