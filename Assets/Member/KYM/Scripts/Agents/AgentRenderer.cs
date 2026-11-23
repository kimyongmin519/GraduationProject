    using System.Linq;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    [RequireComponent(typeof(Animator))]
    public class AgentRenderer : MonoBehaviour, IModule, IRenderer
    {
        [Tooltip("HeavyHit 블렌드 트리에 전달할 상하 공격 방향 파라미터입니다. 사용하지 않으면 비워둡니다.")]
        [SerializeField] private AnimParamSO hitDirectionYParam;

        public Animator Animator { get; private set; }
        protected ModuleOwner _owner;
        
        
        public virtual void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            Animator = GetComponent<Animator>();
        }

        public virtual void PlayClip(int clipHash,float crossFadeDuration, float normalizedTime, int layerIndex = 0)
        {
            Animator.CrossFadeInFixedTime(clipHash, crossFadeDuration, layerIndex, normalizedTime);
        }

        public void SetHitImpactDirection(Vector3 worldDirection)
        {
            if (hitDirectionYParam == null) return;

            Vector3 localDirection = _owner.transform.InverseTransformDirection(worldDirection.normalized);
            Animator.SetFloat(hitDirectionYParam.ParamHash, localDirection.y);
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
