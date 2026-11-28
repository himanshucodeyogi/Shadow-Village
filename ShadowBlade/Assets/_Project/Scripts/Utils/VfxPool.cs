using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

namespace Game.Utils
{
    /// <summary>
    /// Pools one-shot effects per prefab (PRD 8.14). Instances live in the current scene and give
    /// themselves back after their lifetime via <see cref="PooledVfx"/>; pools reset on scene change.
    /// </summary>
    public static class VfxPool
    {
        private static readonly Dictionary<GameObject, ObjectPool<PooledVfx>> Pools = new();

        public static void Spawn(GameObject prefab, Vector2 position, bool flipX = false)
        {
            if (prefab == null)
                return;

            ObjectPool<PooledVfx> pool = GetPool(prefab);
            PooledVfx vfx = pool.Get();
            Transform t = vfx.transform;
            t.position = position;
            t.localScale = new Vector3(flipX ? -1f : 1f, 1f, 1f);
            vfx.Play(pool);
        }

        /// <summary>Creates instances up front so the first spawns during play don't allocate.</summary>
        public static void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null)
                return;

            ObjectPool<PooledVfx> pool = GetPool(prefab);
            var instances = new PooledVfx[count];
            for (int i = 0; i < count; i++)
                instances[i] = pool.Get();
            foreach (PooledVfx vfx in instances)
                pool.Release(vfx);
        }

        private static ObjectPool<PooledVfx> GetPool(GameObject prefab)
        {
            if (!Pools.TryGetValue(prefab, out ObjectPool<PooledVfx> pool))
            {
                pool = new ObjectPool<PooledVfx>(
                    createFunc: () =>
                    {
                        GameObject instance = Object.Instantiate(prefab);
                        return instance.TryGetComponent(out PooledVfx vfx) ? vfx : instance.AddComponent<PooledVfx>();
                    },
                    actionOnGet: vfx => vfx.gameObject.SetActive(true),
                    actionOnRelease: vfx => vfx.gameObject.SetActive(false),
                    actionOnDestroy: vfx =>
                    {
                        if (vfx != null)
                            Object.Destroy(vfx.gameObject);
                    },
                    collectionCheck: false,
                    maxSize: 32);
                Pools.Add(prefab, pool);
            }
            return pool;
        }

        // Pooled instances belong to the scene that is being unloaded, so forget them.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            Pools.Clear();
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
        }

        private static void OnActiveSceneChanged(Scene previous, Scene next) => Pools.Clear();
    }
}
