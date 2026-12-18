using Code.Entities;
using Code.Fishing;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerFishingHitState : PlayerState
    {
        public PlayerFishingHitState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            _player.ChangeState("FISHING_HIT");
        }
    }
}