using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Code.Players
{
    [CreateAssetMenu(fileName = "PlayerInput", menuName = "SO/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
    {
        [SerializeField] private LayerMask whatIsGround;
        
        public Vector2 MovementKey { get; set; }
        public bool CastPressed { get; set; }
        public bool RunPressed => Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

        private Controls _controls;
        private Vector2 _screenPosition;
        private Vector3 _worldPosition;
        public bool enabled;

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
            _controls.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            if (ShouldIgnoreMovementInput()) return;

            MovementKey = context.ReadValue<Vector2>();
        }

        public void OnOnCastPressed(InputAction.CallbackContext context)
        {
            if (context.started)
                CastPressed = true;
            else if (context.canceled)
                CastPressed = false;
        }

        private bool ShouldIgnoreMovementInput()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            return sceneName == "FishingPlaceScene";
        }
    }
}