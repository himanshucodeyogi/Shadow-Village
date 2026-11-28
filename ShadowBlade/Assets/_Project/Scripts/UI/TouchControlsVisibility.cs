using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// Shows the on-screen controls only on touch devices (PRD 8.10). Turn on
    /// <see cref="showInEditor"/> to try them in the Editor; the Device Simulator counts as mobile.
    /// </summary>
    public class TouchControlsVisibility : MonoBehaviour
    {
        [SerializeField] private GameObject controlsRoot;
        [SerializeField] private bool showInEditor;

        private void Awake()
        {
            controlsRoot.SetActive(Application.isMobilePlatform || (Application.isEditor && showInEditor));
        }
    }
}
