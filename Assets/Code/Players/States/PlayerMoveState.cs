// PlayerMoveState.cs
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerMoveState : PlayerState
    {
        private float _defaultSpeed;

        public PlayerMoveState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            _defaultSpeed = Movement._moveSpeed;
            Movement._moveSpeed = Movement._runSpeed;
        }

        public override void Update()
        {
            base.Update();
            Vector2 movementKey = _player.PlayerInput.MovementKey;
            Movement.SetMovementDirection(movementKey);

            if (!_player.PlayerInput.RunPressed)
            {
                _player.ChangeState("WALK");
                return;
            }

            if (movementKey.magnitude < _inputThreshold)
                _player.ChangeState("IDLE");
        }

        public override void Exit()
        {
            base.Exit();
            Movement._moveSpeed = _defaultSpeed;
        }
    }
}