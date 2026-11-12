using System;
using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerAnimateTrigger : AgentTrigger
    {
        public event Action<AnimationEvent> OnInteractionContact;

        private void InteractionTrigger(AnimationEvent animationEvent)
        {
            OnInteractionContact?.Invoke(animationEvent);
        }
    }
}