using System.Collections;
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerFishingCastState : PlayerState
    {
        private const float CastDuration = 3f;

        public PlayerFishingCastState(Entity entity, int animationHash) : base(entity, animationHash) { }

        public override void Enter()
        {
            base.Enter();
            _player.StartCoroutine(SwitchToFishingIdle());
        }

        private IEnumerator SwitchToFishingIdle()
        {
            yield return new WaitForSeconds(CastDuration);
            _player.ChangeState(PlayerStateNames.FishingIdle);
        }
    }
}
