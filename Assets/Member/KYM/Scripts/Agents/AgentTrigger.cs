using System;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AgentTrigger : MonoBehaviour, IModule
    {
        public event Action OnAnimationEnd;
        public event Action<AnimationEvent> OnAnimationEndDetailed; //어떤 애니메이션이 끝났는지
        public event Action OnDamageCast;
        public event Action<AnimationEvent> OnDamageCastStart;
        public event Action<AnimationEvent> OnDamageCastEnd;
        public event Action OnFacingLocked;
        public event Action OnFacingOn; //이 둘은 돌진 감지에도 가끔 쓰인다.
        public event Action<Foots> OnFootstep;
        
        public void Initialize(ModuleOwner owner) { }
        
        private void AnimationEndTrigger(AnimationEvent animationEvent)
        {
            OnAnimationEndDetailed?.Invoke(animationEvent);
            OnAnimationEnd?.Invoke();
        }
        private void DamageCastStartTrigger(AnimationEvent animationEvent) => OnDamageCastStart?.Invoke(animationEvent);
        private void DamageCastTrigger() => OnDamageCast?.Invoke();
        private void DamageCastEndTrigger(AnimationEvent animationEvent) => OnDamageCastEnd?.Invoke(animationEvent);
        private void FacingLockedTrigger() => OnFacingLocked?.Invoke();
        private void FacingOnTrigger() => OnFacingOn?.Invoke();
        
        private void FootstepTrigger(Foots footstep) => OnFootstep?.Invoke(footstep);
    }
}
