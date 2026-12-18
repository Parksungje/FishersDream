using System.Collections;
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerFishingIdleState : PlayerState
    {
        public PlayerFishingIdleState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            _player.ChangeState("FISHING_IDLE");
            _player.StartCoroutine(ChangeToFishingCastAfterDelay());
        }

        private IEnumerator ChangeToFishingCastAfterDelay()
        {
            yield return new WaitForSeconds(3f);
            _player.ChangeState("FISHING_HIT");
        }
    }
}