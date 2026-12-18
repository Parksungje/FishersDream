using Code.Entities;

namespace Code.Players.States
{
    public class PlayerMoveState : PlayerState
    {
        public PlayerMoveState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            Movement.UseRunSpeed();
        }

        public override void Update()
        {
            base.Update();
            var input = ApplyMovementInput();

            if (!_player.PlayerInput.RunPressed)
                _player.ChangeState(PlayerStateNames.Walk);
            else if (!HasMovementInput(input))
                _player.ChangeState(PlayerStateNames.Idle);
        }

        public override void Exit()
        {
            base.Exit();
            Movement.UseWalkSpeed();
        }
    }
}
