using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AgentTrigger : MonoBehaviour, IModule
    {
        public event Action OnAnimationEnd;
        public event Action<AnimationEvent> OnAnimationEndDetailed;
        public event Action OnDamageCast;
        
        public void Initialize(ModuleOwner owner) { }
        
        private void AnimationEndTrigger(AnimationEvent animationEvent)
        {
            OnAnimationEndDetailed?.Invoke(animationEvent);
            OnAnimationEnd?.Invoke();
        }
        private void DamageCastTrigger() => OnDamageCast?.Invoke();
    }
}
