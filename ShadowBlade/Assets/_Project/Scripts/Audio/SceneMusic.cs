using UnityEngine;

namespace Game.Audio
{
    /// <summary>Picks the music track for the scene it sits in (menu or gameplay).</summary>
    public class SceneMusic : MonoBehaviour
    {
        [SerializeField] private MusicId music = MusicId.Gameplay;

        private void Start()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMusic(music);
        }
    }
}
