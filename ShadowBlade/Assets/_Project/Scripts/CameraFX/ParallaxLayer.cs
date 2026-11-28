using UnityEngine;

namespace Game.CameraFX
{
    /// <summary>
    /// Background layer that scrolls slower than the camera (PRD 6.10): factor 0.1 = distant
    /// mountains, 0.3 = bamboo; above 1 = foreground fog that moves faster. The tiled sprite wraps
    /// by whole tiles to stay around the camera, so any level length is covered. Vertically it
    /// stays locked to the camera so tall levels never show the layer's edges.
    /// </summary>
    public class ParallaxLayer : MonoBehaviour
    {
        [Tooltip("How fast the layer appears to scroll compared with the world (0 = fixed to the sky).")]
        [SerializeField] private float factor = 0.1f;
        [SerializeField] private float verticalOffset;
        [Tooltip("Slow sideways drift in units/s (fog).")]
        [SerializeField] private float drift;
        [Tooltip("Width of one repeat of the tiled sprite, in units.")]
        [SerializeField, Min(0.01f)] private float tileWidth = 16f;

        private Transform cameraTransform;
        private float startX;
        private float cameraStartX;
        private float drifted;

        private void Start()
        {
            cameraTransform = Camera.main.transform;
            startX = transform.position.x;
            cameraStartX = cameraTransform.position.x;
        }

        private void LateUpdate()
        {
            drifted += drift * Time.deltaTime;
            Vector3 cameraPosition = cameraTransform.position;
            float x = startX + (cameraPosition.x - cameraStartX) * (1f - factor) + drifted;
            float fromCamera = Mathf.Repeat(x - cameraPosition.x + tileWidth * 0.5f, tileWidth) - tileWidth * 0.5f;
            transform.position = new Vector3(cameraPosition.x + fromCamera, cameraPosition.y + verticalOffset, transform.position.z);
        }
    }
}
