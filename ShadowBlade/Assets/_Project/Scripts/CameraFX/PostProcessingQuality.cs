using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.CameraFX
{
    /// <summary>
    /// Quality tiers (PRD 8.15): on low-end devices (under 3 GB RAM) post-processing is switched
    /// off to protect the 30 FPS minimum.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PostProcessingQuality : MonoBehaviour
    {
        private const int LowEndMemoryMb = 3072;

        public static bool IsLowEnd => SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize < LowEndMemoryMb;

        private void Awake()
        {
            var cameraData = GetComponent<Camera>().GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = !IsLowEnd;
        }
    }
}
