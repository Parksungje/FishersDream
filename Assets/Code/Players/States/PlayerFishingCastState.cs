using System.Collections;
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerFishingCastState : PlayerState
    {
        public PlayerFishingCastState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            _player.ChangeState("FISHING_CAST");
            _player.StartCoroutine(ChangeToFishingIdleAfterDelay());
        }

        private IEnumerator ChangeToFishingIdleAfterDelay()
        {
            yield return new WaitForSeconds(3f);
            _player.ChangeState("FISHING_IDLE");
        }
    }
}