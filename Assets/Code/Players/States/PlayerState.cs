using Code.Entities;
using Code.FSM;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerState : EntityState
    {
        private const float InputThreshold = 0.1f;

        protected readonly Player _player;
        protected readonly CharacterMovement Movement;

        protected PlayerState(Entity entity, int animationHash) : base(entity, animationHash)
        {
            _player = entity as Player;
            Movement = entity.GetCompo<CharacterMovement>();
        }

        protected Vector2 ApplyMovementInput()
        {
            Vector2 input = _player.PlayerInput.MovementKey;
            Movement.SetMovementDirection(input);
            return input;
        }

        protected static bool HasMovementInput(Vector2 input) => input.magnitude > InputThreshold;
    }
}
