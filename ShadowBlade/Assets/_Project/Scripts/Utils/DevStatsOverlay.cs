using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Utils
{
    /// <summary>
    /// Development-only IMGUI overlay for test rooms: FPS, player state and velocity, plus a Menu
    /// button. Also logs FPS every few seconds so on-device performance shows up in logcat.
    /// Disabled in release builds.
    /// </summary>
    public class DevStatsOverlay : MonoBehaviour
    {
        private const float ReferenceHeight = 1080f;
        private const float DisplayInterval = 0.5f;
        private const float LogInterval = 5f;

        [SerializeField] private PlayerController player;

        private float displayTimer;
        private int displayFrames;
        private float displayFps;

        private float logTimer;
        private int logFrames;
        private float logLongestFrame;

        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;

        private void Awake()
        {
            if (!Debug.isDebugBuild)
                enabled = false;
        }

        private void Update()
        {
            float frameTime = Time.unscaledDeltaTime;

            displayTimer += frameTime;
            displayFrames++;
            if (displayTimer >= DisplayInterval)
            {
                displayFps = displayFrames / displayTimer;
                displayTimer = 0f;
                displayFrames = 0;
            }

            logTimer += frameTime;
            logFrames++;
            logLongestFrame = Mathf.Max(logLongestFrame, frameTime);
            if (logTimer >= LogInterval)
            {
                Debug.Log($"[DevStats] avg {logFrames / logTimer:F1} FPS, worst frame {logLongestFrame * 1000f:F1} ms");
                logTimer = 0f;
                logFrames = 0;
                logLongestFrame = 0f;
            }
        }

        private void OnGUI()
        {
            labelStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 34 };
            buttonStyle ??= new GUIStyle(GUI.skin.button) { fontSize = 34 };

            float scale = Screen.height / ReferenceHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;

            string stats = $"{displayFps:F0} FPS";
            if (player != null)
            {
                Vector2 velocity = player.Motor.Velocity;
                stats += $"   {player.StateMachine.CurrentId}   v=({velocity.x:F1}, {velocity.y:F1})";
            }
            GUI.Label(new Rect(140f, 30f, 1200f, 60f), stats, labelStyle);

            if (GUI.Button(new Rect(width - 360f, 30f, 200f, 90f), "Menu", buttonStyle))
                SceneLoader.Instance.Load(SceneNames.MainMenu);
        }
    }
}
