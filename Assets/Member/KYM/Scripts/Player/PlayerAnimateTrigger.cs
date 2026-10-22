using System;
using Member.KYM.Scripts.Agents;
using UnityEngine;

namespace Member.KYM.Scripts.Player
{
    public class PlayerAnimateTrigger : AgentTrigger
    {
        public event Action<Foots> OnFootstep;

        private void FootstepTrigger(Foots footstep)
        {
            OnFootstep?.Invoke(footstep);
        }
    }
}