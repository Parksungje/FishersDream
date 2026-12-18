using Code.Entities;

namespace Code.Players.States
{
    public class PlayerWalkState : PlayerState
    {
        public PlayerWalkState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Update()
        {
            base.Update();
            var input = ApplyMovementInput();

            if (_player.PlayerInput.RunPressed)
                _player.ChangeState(PlayerStateNames.Move);
            else if (!HasMovementInput(input))
                _player.ChangeState(PlayerStateNames.Idle);
        }
    }
}
