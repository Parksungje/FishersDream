using System.Collections;
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerFishingIdleState : PlayerState
    {
        private const float WaitDuration = 3f;

        public PlayerFishingIdleState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            _player.StartCoroutine(SwitchToFishingHit());
        }

        private IEnumerator SwitchToFishingHit()
        {
            yield return new WaitForSeconds(WaitDuration);
            _player.ChangeState(PlayerStateNames.FishingHit);
        }
    }
}
