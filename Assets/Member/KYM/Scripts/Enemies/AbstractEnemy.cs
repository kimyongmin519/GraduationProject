using System;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Enemies.BT;
using Member.KYM.Scripts.Enemies.BT.Events;
using Member.KYM.Scripts.Enemies.Navigation;
using Reflex.Attributes;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Member.KYM.Scripts.Enemies.Boss;

namespace Member.KYM.Scripts.Enemies
{
    [RequireComponent(typeof(BehaviorGraphAgent), typeof(NavMeshAgent))]
    public class AbstractEnemy : Agent
    {
        [field: SerializeField] public EnemyDataSO EnemyData { get; private set; }

        public INavMovement NavMovement { get; private set; }
        public IRenderer Renderer { get; private set; }
        public BehaviorGraphAgent BTAgent { get; private set; }
        public AgentSensor Sensor { get; private set; }
        public AbstractSkillModule SkillModule { get; private set; }
        public AgentTrigger Trigger { get; private set; }
        public StateChannel StateChannel { get; private set; } //외부에서 BT의 상태를 변경할 수 있게.

        [Inject] [field: SerializeField] public WayPoints StageWayPoints { get; private set; }
        public int CurrentWayPoint { get; set; } = -1;

        [SerializeField] private bool isDebugMode = false;
        private BossPhaseModule _phaseModule;
        protected override bool CanReceiveDamage => _phaseModule == null || !_phaseModule.IsTransitionInvincible;
        protected override bool CanReactToHit => _phaseModule == null || !_phaseModule.IsTransitioning;
        protected override void InitializeModules()
        {
            base.InitializeModules();
            _phaseModule = GetModule<BossPhaseModule>();
            NavMovement = GetModule<INavMovement>();
            Renderer = GetModule<IRenderer>();
            BTAgent = GetComponent<BehaviorGraphAgent>();
            Sensor = GetModule<AgentSensor>();
            SkillModule = GetModule<AbstractSkillModule>();
            Trigger = GetModule<AgentTrigger>();
        }

        protected override void HandleHitEvent()
        {
            if (IsDead) return; //사망했다면 피격처리 하지 않는다.

            StateChannel.SendEventMessage(EnemyState.STUN_HIT);
        }

        protected override void HandleDeath()
        {
            base.HandleDeath();

            Collider[] bodyColliders = GetComponents<Collider>();
            foreach (Collider c in bodyColliders)
                c.enabled = false;

            StateChannel.SendEventMessage(EnemyState.DEATH);
        }

        protected virtual void Start()
        {
            SetVariableValue(BtVar.Enemy, this);
            if (!GetVariable(BtVar.StateChannel, out BlackboardVariable<StateChannel> stateChannel))
            {
                Debug.LogError("상태 변경 채널이 존재하지 않습니다.");
                return;
            }
            StateChannel = stateChannel.Value;
        }

        public void SetVariableValue<T>(string variableName, T value)
        {
            Debug.Assert(!string.IsNullOrEmpty(variableName), "변수 이름은 공백일 수 없습니다.");

            if (BTAgent.GetVariable<T>(variableName, out BlackboardVariable<T> variable))
            {
                variable.Value = value;
            }
            else
            {
                Debug.LogError($"Variable {variableName} not found.");
            }
        }

        public bool GetVariable<T>(string variableName, out BlackboardVariable<T> value)
        {
            Debug.Assert(!string.IsNullOrEmpty(variableName), "변수 이름은 공백일 수 없습니다.");
            return BTAgent.GetVariable<T>(variableName, out value);
        }

        public void RemoveAfterDeath()
        {
            if (IsDead)
                Destroy(gameObject);
        }

        private void OnDrawGizmos()
        {
            if (!isDebugMode) return;
            if(EnemyData == null) return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, EnemyData.DetectRadius);
        }
    }
}
