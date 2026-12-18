using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerIdleState : PlayerState
    {
        public PlayerIdleState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            Movement.SetMovementDirection(Vector2.zero);
        }

        public override void Update()
        {
            base.Update();
            if (HasMovementInput(ApplyMovementInput()))
                _player.ChangeState(PlayerStateNames.Move);
        }
    }
}
