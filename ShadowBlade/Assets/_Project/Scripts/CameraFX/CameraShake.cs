using Unity.Cinemachine;
using UnityEngine;

namespace Game.CameraFX
{
    /// <summary>
    /// Screen shake on heavy hits and deaths (PRD 6.10, 6.11) through a Cinemachine impulse,
    /// picked up by the impulse listener on the follow camera.
    /// </summary>
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class CameraShake : MonoBehaviour
    {
        private static CameraShake current;
        private CinemachineImpulseSource source;

        private void Awake()
        {
            source = GetComponent<CinemachineImpulseSource>();
            current = this;
        }

        private void OnDestroy()
        {
            if (current == this)
                current = null;
        }

        public static void Shake(float force)
        {
            if (current != null && force > 0f)
                current.source.GenerateImpulseWithForce(force);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => current = null;
    }
}
