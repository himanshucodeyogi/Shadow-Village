using Game.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Plays the button click sound (PRD 6.9) whenever this button is pressed.</summary>
    [RequireComponent(typeof(Button))]
    public class ClickSound : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Play);
        }

        private static void Play()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySfx(SfxId.ButtonClick);
        }
    }
}
