// PlayerWalkState.cs
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerWalkState : PlayerState
    {
        public PlayerWalkState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Update()
        {
            base.Update();
            Vector2 movementKey = _player.PlayerInput.MovementKey;
            Movement.SetMovementDirection(movementKey);

            if (_player.PlayerInput.RunPressed)
            {
                _player.ChangeState("MOVE");
                return;
            }

            if (movementKey.magnitude < _inputThreshold)
                _player.ChangeState("IDLE");
        }
    }
}