using Member.KYM.Scripts.Enemies.Boss.Effects;
using UnityEngine;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;

namespace Member.KYM.Scripts.Enemies.Boss
{
    [CreateAssetMenu(fileName = "Boss phase", menuName = "KymSO/Boss/Phase")]
    public class BossPhaseDataSO : ScriptableObject
    {
        [SerializeField, Range(0f, 1f)] private float enterHealthRatio = 0.5f;
        [SerializeField] private EnemyCombatProfileSO combatProfile;
        [SerializeField] private BossPhaseEffectSO[] effects = new BossPhaseEffectSO[0];
        [Header("페이즈별 기본 애니메이션")]
        [Tooltip("비어 있으면 BT 액션의 기본 IDLE 애니메이션을 사용한다.")]
        [SerializeField] private AnimParamSO idleAnimation;
        [Tooltip("비어 있으면 BT 액션의 기본 추격 애니메이션을 사용한다.")]
        [SerializeField] private AnimParamSO chaseAnimation;
        [Header("보스 전환 애니메이션")]
        [SerializeField] private AnimParamSO transitionAnimation;
        [SerializeField, Min(0f)] private float transitionCrossFade = 0.15f;
        [SerializeField, Min(0.1f)] private float transitionTimeout = 10f;
        [SerializeField] private bool invincibleDuringTransition = true;
        [Tooltip("체력 조건을 만족하면 현재 공격이 끝나기 전에도 다음 페이즈로 전환한다.")]
        [SerializeField] private bool transitionDuringAttack;

        public float EnterHealthRatio => enterHealthRatio;
        public AnimParamSO IdleAnimation => idleAnimation;
        public AnimParamSO ChaseAnimation => chaseAnimation;
        public AnimParamSO TransitionAnimation => transitionAnimation;
        public float TransitionCrossFade => transitionCrossFade;
        public float TransitionTimeout => transitionTimeout;
        public bool InvincibleDuringTransition => invincibleDuringTransition;
        public bool TransitionDuringAttack => transitionDuringAttack;
        public EnemyCombatProfileSO CombatProfile => combatProfile;
        public System.Collections.Generic.IReadOnlyList<BossPhaseEffectSO> Effects => effects;
    }
}
