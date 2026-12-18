using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Players
{
    [CreateAssetMenu(fileName = "PlayerInput", menuName = "SO/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
    {
        private Controls _controls;

        public Vector2 MovementKey { get; private set; }
        public bool CastPressed { get; set; }
        public bool RunPressed => Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

        private void OnEnable()
        {
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
            }

            _controls.Player.Enable();
        }

        private void OnDisable()
        {
            _controls?.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementKey = context.ReadValue<Vector2>();
        }

        public void OnOnCastPressed(InputAction.CallbackContext context)
        {
            if (context.started)
                CastPressed = true;
            else if (context.canceled)
                CastPressed = false;
        }
    }
}
