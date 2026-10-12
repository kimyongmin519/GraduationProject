using System;
using System.Collections.Generic;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Enemies.Boss.Effects;
using UnityEngine;
using Member.KYM.Scripts.Enemies.BT;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.Enemies.Boss
{
    public class BossPhaseModule : MonoBehaviour, IModule, IAfterInitModule
    {
        #region 임시코드

        [FormerlySerializedAs("OnPhaseChangedUnityEvent")] public UnityEvent OnBeginTransition;

        #endregion
        
        [SerializeField] private BossPhaseDataSO[] phases = new BossPhaseDataSO[0];
        private readonly List<BossPhaseEffect> _effects = new List<BossPhaseEffect>();
        private AbstractEnemy _owner;
        private bool _initialized;
        private bool _changing;
        private bool _faulted;
        private int _selectedSkill = -1;
        private int _selectionRevision = -1;
        private int _transitionIndex = -1;
        private float _transitionElapsed;
        private int _transitionId;

        public BossPhaseDataSO TransitionPhase => IsTransitioning ? phases[_transitionIndex] : null;
        public int TransitionId => _transitionId;
        public event Action OnTransitionEnded;

        public bool IsTransitioning => _transitionIndex >= 0;
        public bool IsTransitionInvincible => IsTransitioning && phases[_transitionIndex].InvincibleDuringTransition;

        public int CurrentPhaseIndex { get; private set; } = -1;
        public int Revision { get; private set; }
        public BossPhaseDataSO CurrentPhase => CurrentPhaseIndex >= 0 ? phases[CurrentPhaseIndex] : null;
        public EnemyCombatProfileSO CurrentCombatProfile => CurrentPhase?.CombatProfile;
        public event Action<int, BossPhaseDataSO> OnPhaseChanged;

        private bool IsAlive => _owner != null && !_owner.IsDead && _owner.Health != null
            && _owner.Health.MaxHealth > 0f && _owner.Health.CurrentHealth > 0f;

        public bool HasPendingPhase => _initialized && !_faulted && IsAlive && CurrentPhaseIndex >= 0
            && CurrentPhaseIndex + 1 < phases.Length
            && _owner.Health.CurrentHealth / _owner.Health.MaxHealth <= phases[CurrentPhaseIndex + 1].EnterHealthRatio;

        public bool CanAdvancePhase => isActiveAndEnabled && !_changing && !IsTransitioning && HasPendingPhase
            && (!_owner.SkillModule.IsUsingSkill || phases[CurrentPhaseIndex + 1].TransitionDuringAttack);
        
        public bool CanStartSkill => isActiveAndEnabled && _initialized && !_faulted && !_changing && !IsTransitioning
            && IsAlive && CurrentPhase != null && !HasPendingPhase;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner as AbstractEnemy;
        }

        public void AfterInit()
        {
            if (_owner == null || _owner.Health == null || _owner.SkillModule == null || !ValidatePhases())
            {
                _faulted = true;
                Debug.LogError("BossPhaseModule에 적, 체력 모듈, 스킬 모듈 및 유효한 페이즈 데이터가 필요합니다.", this);
                return;
            }
            _initialized = true;
            _owner.OnDeath.AddListener(HandleDeath);
            if (isActiveAndEnabled && IsAlive) SetPhase(0);
        }

        private bool ValidatePhases()
        {
            if (phases == null || phases.Length == 0) return false;
            float previous = 1f;
            for (int i = 0; i < phases.Length; i++)
            {
                BossPhaseDataSO phase = phases[i];
                if (phase == null || phase.CombatProfile == null) return false;
                if (i == 0) continue; // 첫 페이즈는 체력 조건 없이 적용한다.
                float threshold = phase.EnterHealthRatio;
                if (float.IsNaN(threshold) || threshold <= 0f || threshold >= previous) return false;
                previous = threshold;
            }
            return true;
        }

        private void Update()
        {
            if (!_initialized || _faulted || !IsAlive) return;
            if (IsTransitioning)
            {
                UpdateTransition(Time.deltaTime);
                return;
            }
            // 스킬의 종료 처리가 모두 끝난 뒤 전환하도록 OnSkillEnd 대신 Update에서 확인한다.
            TryAdvancePhase();
            if (IsTransitioning) return;
            if (!CanStartSkill && CurrentPhase == null) return;
            try
            {
                foreach (BossPhaseEffect effect in _effects.ToArray())
                {
                    if (!IsAlive || !isActiveAndEnabled || _faulted) break;
                    effect.Tick(Time.deltaTime);
                }
            }
            catch (Exception exception)
            {
                _faulted = true;
                ClearEffects();
                Debug.LogException(exception, this);
            }
        }

        public bool TryAdvancePhase()
        {
            if (!CanAdvancePhase) return false;
            if (_owner.SkillModule.IsUsingSkill)
            {
                // 공격 종료 이벤트에서 재진입하거나 새 공격을 시작하지 못하도록 잠근다.
                _changing = true;
                try
                {
                    _owner.SkillModule.StopSkillIfNotFinished();
                }
                catch (Exception exception)
                {
                    _faulted = true;
                    ClearEffects();
                    Debug.LogException(exception, this);
                    return false;
                }
                finally { _changing = false; }
                // 공격 정리 중 사망하거나 모듈이 비활성화되면 전환하지 않는다.
                if (!CanAdvancePhase || _owner.SkillModule.IsUsingSkill) return false;
            }
            int next = CurrentPhaseIndex + 1;
            return phases[next].TransitionAnimation == null ? SetPhase(next) : BeginTransition(next);
        }

        private bool BeginTransition(int index)
        {
            BossPhaseDataSO data = phases[index];
            if (_owner.StateChannel == null || !(data.TransitionTimeout > 0f)
                || float.IsInfinity(data.TransitionTimeout))
            {
                _faulted = true;
                ClearEffects();
                Debug.LogError("보스 페이즈 전환에는 StateChannel과 0보다 큰 제한 시간이 필요합니다.", this);
                return false;
            }
            _transitionIndex = index;
            _transitionId++;
            _transitionElapsed = 0f;
            _selectedSkill = -1;
            _selectionRevision = -1;
            ClearEffects();
            
            // BT를 활성화한 상태로 유지하고 PHASE_TRANSITION 분기로 전환을 요청한다.
            _owner.StateChannel.SendEventMessage(EnemyState.PHASE_TRANSITION);
            return true;
        }

        private void UpdateTransition(float deltaTime)
        {
            _transitionElapsed += deltaTime;
            if (_transitionElapsed < TransitionPhase.TransitionTimeout) return;
            // BT 전환 분기가 없거나 실행되지 않은 경우에도 잠금이 남지 않도록 복구한다.
            Debug.LogWarning("페이즈 전환 제한 시간을 초과하여 전환을 완료하고 전투 잠금을 해제합니다.", this);
            CompleteTransition(_transitionId);
        }

        public bool CompleteTransition(int transitionId)
        {
            if (!IsTransitioning || transitionId != _transitionId || !isActiveAndEnabled || !IsAlive)
                return false;
            // 새 페이즈 효과를 모두 적용할 때까지 피격 및 스킬 사용 제한을 유지한다.
            bool applied = SetPhase(_transitionIndex);
            EndTransition();
            if (isActiveAndEnabled && IsAlive)
                _owner.StateChannel?.SendEventMessage(EnemyState.COMBAT);
            return applied;
        }

        public void CancelTransition(int transitionId)
        {
            if (!IsTransitioning || transitionId != _transitionId) return;
            EndTransition();
            if (isActiveAndEnabled && IsAlive && !_faulted)
            {
                SetPhase(CurrentPhaseIndex);
                _owner.StateChannel?.SendEventMessage(EnemyState.COMBAT);
            }
        }

        public void FailTransition(int transitionId)
        {
            if (!IsTransitioning || transitionId != _transitionId) return;
            _faulted = true;
            EndTransition();
            if (isActiveAndEnabled && IsAlive)
                _owner.StateChannel?.SendEventMessage(EnemyState.COMBAT);
        }

        private void EndTransition()
        {
            if (!IsTransitioning) return;
            _transitionIndex = -1;
            if (OnTransitionEnded == null) return;
            foreach (Action handler in OnTransitionEnded.GetInvocationList())
            {
                try { handler(); }
                catch (Exception exception) { Debug.LogException(exception, this); }
            }
        }

        public bool AllowsSkill(int skillIndex)
        {
            if (!CanStartSkill || CurrentCombatProfile.skills == null) return false;
            foreach (CombatSkillEntry entry in CurrentCombatProfile.skills)
                if (entry != null && entry.skillIndex == skillIndex && entry.weight > 0f) return true;
            return false;
        }

        public void RecordSelection(int skillIndex)
        {
            _selectedSkill = skillIndex;
            _selectionRevision = Revision;
        }

        public bool IsSelectionCurrent(int skillIndex) => _selectionRevision == Revision && _selectedSkill == skillIndex;

        private bool SetPhase(int index)
        {
            _changing = true;
            try
            {
                ClearEffects();
                CurrentPhaseIndex = index;
                #region 임시코드

                if (CurrentPhaseIndex != 0)
                {
                    OnBeginTransition?.Invoke();
                }
                
                #endregion
                Revision++;
                _selectedSkill = -1;
                _selectionRevision = -1;
                if (CurrentPhase.Effects != null)
                    foreach (BossPhaseEffectSO definition in CurrentPhase.Effects)
                    {
                        if (definition == null) continue;
                        BossPhaseEffect effect = definition.CreateEffect(_owner);
                        if (effect == null) throw new InvalidOperationException("페이즈 효과의 실행 객체가 생성되지 않았습니다.");
                        _effects.Add(effect);
                        effect.Enter();
                    }
                OnPhaseChanged?.Invoke(index, CurrentPhase);
                return true;
            }
            catch (Exception exception)
            {
                _faulted = true;
                ClearEffects();
                Debug.LogException(exception, this);
                return false;
            }
            finally { _changing = false; }
        }

        private void ClearEffects()
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                try { _effects[i].Dispose(); }
                catch (Exception exception) { Debug.LogException(exception, this); }
            }
            _effects.Clear();
        }
        
        public bool ResetPhases()
        {
            if (!_initialized || _changing || IsTransitioning || !isActiveAndEnabled || !IsAlive || _owner.SkillModule.IsUsingSkill)
                return false;
            if (!ValidatePhases()) return false;
            _faulted = false;
            return SetPhase(0);
        }

        private void HandleDeath() { EndTransition(); ClearEffects(); }
        private void OnDisable() { EndTransition(); ClearEffects(); }
        private void OnEnable()
        {
            if (_initialized && !_faulted && IsAlive)
                SetPhase(CurrentPhaseIndex < 0 ? 0 : CurrentPhaseIndex);
        }
        private void OnDestroy()
        {
            EndTransition();
            if (_owner != null) _owner.OnDeath.RemoveListener(HandleDeath);
            ClearEffects();
        }
    }
}
