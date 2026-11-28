using UnityEngine;
using UnityEngine.Pool;

namespace Game.Utils
{
    /// <summary>
    /// A pooled one-shot effect: restarts its particle systems when spawned and returns to its
    /// pool once <see cref="lifetime"/> has passed.
    /// </summary>
    public class PooledVfx : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float lifetime = 1f;

        private ParticleSystem[] particles;
        private IObjectPool<PooledVfx> pool;
        private float age;

        private void Awake()
        {
            particles = GetComponentsInChildren<ParticleSystem>(true);
        }

        public void Play(IObjectPool<PooledVfx> owner)
        {
            pool = owner;
            age = 0f;
            foreach (ParticleSystem system in particles)
            {
                system.Clear(true);
                system.Play(true);
            }
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime && pool != null)
            {
                IObjectPool<PooledVfx> owner = pool;
                pool = null;
                owner.Release(this);
            }
        }
    }
}
