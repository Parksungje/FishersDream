using Code.Entities;
using UnityEngine;

namespace Code.Players
{
    public class CharacterMovement : MonoBehaviour, IEntityComponent
    {
        private const float RotationSpeed = 20f;
        private const float GroundedStickVelocity = -0.03f;
        private const float IsometricYaw = -45f;

        [SerializeField] private float gravity = -9.8f;
        [SerializeField] private CharacterController controller;
        [SerializeField] private float _runSpeed;
        [SerializeField] private float _moveSpeed;

        private Entity _entity;
        private Vector3 _velocity;
        private Vector3 _movementDirection;
        private Vector3 _autoMovement;
        private float _verticalVelocity;
        private float _walkSpeed;

        public bool IsGround => controller.isGrounded;
        public bool CanManualMovement { get; set; } = true;
        public Vector3 Velocity => _velocity;

        public void Initialize(Entity entity)
        {
            _entity = entity;
            _walkSpeed = _moveSpeed;
        }

        public void SetMovementDirection(Vector2 movementInput)
        {
            _movementDirection = new Vector3(movementInput.x, 0, movementInput.y).normalized;
        }

        public void SetAutoMovement(Vector3 autoMovement) => _autoMovement = autoMovement;

        public void StopImmediately() => _movementDirection = Vector3.zero;

        public void UseRunSpeed() => _moveSpeed = _runSpeed;

        public void UseWalkSpeed() => _moveSpeed = _walkSpeed;

        private void FixedUpdate()
        {
            CalculateMovement();
            ApplyGravity();
            controller.Move(_velocity);
        }

        private void CalculateMovement()
        {
            _velocity = CanManualMovement
                ? Quaternion.Euler(0, IsometricYaw, 0) * _movementDirection * (_moveSpeed * Time.fixedDeltaTime)
                : _autoMovement * Time.fixedDeltaTime;

            if (_velocity.magnitude <= 0) return;

            Quaternion targetRotation = Quaternion.LookRotation(_velocity);
            Transform body = _entity.transform;
            body.rotation = Quaternion.Lerp(body.rotation, targetRotation, Time.fixedDeltaTime * RotationSpeed);
        }

        private void ApplyGravity()
        {
            if (IsGround && _verticalVelocity < 0)
                _verticalVelocity = GroundedStickVelocity;
            else
                _verticalVelocity += gravity * Time.fixedDeltaTime;

            _velocity.y = _verticalVelocity;
        }
    }
}
