using System.Linq;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    [RequireComponent(typeof(Animator))]
    public class AgentRenderer : MonoBehaviour, IModule, IRenderer
    {
        public Animator Animator { get; private set; }
        protected ModuleOwner _owner;
        
        
        public virtual void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            Animator = GetComponent<Animator>();
        }

        public virtual void PlayClip(int clipHash, float normalizedTime, float crossFadeDuration, int layerIndex = 0)
        {
            Animator.CrossFadeInFixedTime(clipHash, crossFadeDuration, layerIndex, normalizedTime);
        }

        protected virtual void OnAnimatorMove()
        {
            if (!isActiveAndEnabled || Animator == null) return;
            ApplyRootMotion();
        }

        protected virtual void ApplyRootMotion()
        {
            if (Animator.applyRootMotion)
                Animator.ApplyBuiltinRootMotion();
        }
    }
}
