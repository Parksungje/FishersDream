using Code.Entities;
using Code.Fishing;
using Code.FSM;

namespace Code.Players.States
{
    public abstract class PlayerState : EntityState
    {
        protected Player _player;
        protected readonly float _inputThreshold = 0.1f;
        protected CharacterMovement Movement;
        
        protected PlayerState(Entity entity, int animationHash) : base(entity, animationHash)
        {
            _player = entity as Player;
            Movement = entity.GetCompo<CharacterMovement>();
        }
    }
}