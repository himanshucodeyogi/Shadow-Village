using UnityEngine;
using UnityEngine.Pool;

namespace Game.Combat
{
    /// <summary>Pooled projectiles for one shooter (PRD 8.14), pre-warmed so firing never allocates.</summary>
    public class ProjectilePool
    {
        private readonly ObjectPool<Projectile> pool;

        public ProjectilePool(Projectile prefab, int prewarm, int maxSize = 16)
        {
            pool = new ObjectPool<Projectile>(
                createFunc: () => Object.Instantiate(prefab),
                actionOnGet: projectile => projectile.gameObject.SetActive(true),
                actionOnRelease: projectile => projectile.gameObject.SetActive(false),
                actionOnDestroy: projectile =>
                {
                    if (projectile != null)
                        Object.Destroy(projectile.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: prewarm,
                maxSize: maxSize);

            var warm = new Projectile[prewarm];
            for (int i = 0; i < prewarm; i++)
                warm[i] = pool.Get();
            foreach (Projectile projectile in warm)
                pool.Release(projectile);
        }

        public void Fire(Vector2 position, Vector2 velocity, float range, GameObject owner)
        {
            Projectile projectile = pool.Get();
            projectile.Launch(position, velocity, range, owner, pool.Release);
        }

        public void Clear() => pool.Clear();
    }
}
