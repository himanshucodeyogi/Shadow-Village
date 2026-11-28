using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Input
{
    /// <summary>
    /// Single access point for gameplay input (PRD 8.4, 8.11). Keyboard, gamepad and the on-screen
    /// touch buttons all drive the same actions in GameInput.inputactions, so callers never care
    /// which device is used.
    /// </summary>
    [CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
    public class InputReader : ScriptableObject
    {
        private const string GameplayMapName = "Gameplay";

        [SerializeField] private InputActionAsset actions;

        private InputActionMap gameplay;
        private InputAction move;
        private InputAction jump;
        private InputAction dash;
        private InputAction shuriken;
        private InputAction disguise;
        private InputAction pause;

        public float MoveX => move?.ReadValue<float>() ?? 0f;
        public bool JumpHeld => jump != null && jump.IsPressed();
        public bool JumpPressedThisFrame => WasPressed(jump);
        public bool DashPressedThisFrame => WasPressed(dash);
        public bool ShurikenPressedThisFrame => WasPressed(shuriken);
        public bool DisguisePressedThisFrame => WasPressed(disguise);

        /// <summary>Esc, gamepad Start, and the Android Back button (reported as Escape).</summary>
        public bool PausePressedThisFrame => WasPressed(pause);

        public void EnableGameplay()
        {
            // Looked up on every enable: with domain reload off, cached actions could belong to a
            // reimported (destroyed) asset from an earlier Play session.
            gameplay = actions.FindActionMap(GameplayMapName, throwIfNotFound: true);
            move = gameplay.FindAction("Move", throwIfNotFound: true);
            jump = gameplay.FindAction("Jump", throwIfNotFound: true);
            dash = gameplay.FindAction("DashSlash", throwIfNotFound: true);
            shuriken = gameplay.FindAction("Shuriken", throwIfNotFound: true);
            disguise = gameplay.FindAction("Disguise", throwIfNotFound: true);
            pause = gameplay.FindAction("Pause", throwIfNotFound: true);
            gameplay.Enable();
        }

        public void DisableGameplay()
        {
            gameplay?.Disable();
        }

        private static bool WasPressed(InputAction action) => action != null && action.WasPressedThisFrame();
    }
}
