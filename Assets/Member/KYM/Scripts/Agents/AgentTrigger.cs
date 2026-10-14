using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AgentTrigger : MonoBehaviour, IModule
    {
        public event Action OnAnimationEnd;
        public event Action<AnimationEvent> OnAnimationEndDetailed; //어떤 애니메이션이 끝났는지
        public event Action OnDamageCast;
        public event Action OnFacingLocked;
        
        public void Initialize(ModuleOwner owner) { }
        
        private void AnimationEndTrigger(AnimationEvent animationEvent)
        {
            OnAnimationEndDetailed?.Invoke(animationEvent);
            OnAnimationEnd?.Invoke();
        }
        private void DamageCastTrigger() => OnDamageCast?.Invoke();
        private void FacingLockedTrigger() => OnFacingLocked?.Invoke();
    }
}
