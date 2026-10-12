using System;
using System.Collections.Generic;
using System.Reflection;
using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Agents.StatSystem;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Enemies.Boss;
using Member.KYM.Scripts.Enemies.Boss.Effects;
using Member.KYM.Scripts.Enemies.Boss.BT;
using Member.KYM.Scripts.Enemies.BT;
using Member.KYM.Scripts.Enemies.BT.Events;
using Member.KYM.Scripts.Enemies.BT.Actions;
using Member.KYM.Scripts.Enemies.BT.Conditions;
using Unity.Behavior;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;
using Action = System.Action;

namespace Member.KYM.Tests.Editor
{
    public class BossPhaseTests
    {
        private readonly List<Object> _objects = new List<Object>();

        private T Asset<T>() where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            _objects.Add(asset);
            return asset;
        }

        private static void Set(object target, string name, object value)
        {
            for (Type type = target.GetType(); type != null; type = type.BaseType)
            {
                FieldInfo field = type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (field == null) continue;
                field.SetValue(target, value);
                return;
            }
            throw new MissingFieldException(name);
        }

        // Runtime MonoBehaviours do not receive lifecycle callbacks automatically in EditMode.
        private static void Lifecycle(BossPhaseModule module, string method)
            => typeof(BossPhaseModule).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(module, null);

        private BossPhaseModule CreateBoss(out HealthModule health, out TestSkills skills, params BossPhaseDataSO[] phases)
        {
            GameObject go = new GameObject("Phase test boss");
            go.SetActive(false);
            _objects.Add(go);
            TestBoss owner = go.AddComponent<TestBoss>();
            health = go.AddComponent<HealthModule>();
            Set(health, "maxHealth", 100f);
            health.Initialize(owner);
            skills = new TestSkills();
            Set(owner, "<Health>k__BackingField", health);
            Set(owner, "<SkillModule>k__BackingField", skills);
            owner.OnDeath = new UnityEvent();
            Set(owner, "<StateChannel>k__BackingField", Asset<StateChannel>());
            BossPhaseModule module = go.AddComponent<BossPhaseModule>();
            Set(owner, "_moduleDict", new Dictionary<Type, IModule> { { typeof(BossPhaseModule), module } });
            Set(module, "phases", phases);
            module.Initialize(owner);
            Set(owner, "_phaseModule", module);
            go.SetActive(true);
            module.AfterInit();
            return module;
        }

        private BossPhaseDataSO Phase(float threshold, params BossPhaseEffectSO[] effects)
        {
            BossPhaseDataSO phase = Asset<BossPhaseDataSO>();
            Set(phase, "enterHealthRatio", threshold);
            Set(phase, "combatProfile", Asset<EnemyCombatProfileSO>());
            Set(phase, "effects", effects);
            return phase;
        }

        [TearDown]
        public void Cleanup()
        {
            for (int i = _objects.Count - 1; i >= 0; i--) Object.DestroyImmediate(_objects[i]);
            _objects.Clear();
        }

        [Test]
        public void WaitsForAttackAndReplacesEffectsWithoutRepeating()
        {
            CountingEffectSO first = Asset<CountingEffectSO>();
            CountingEffectSO second = Asset<CountingEffectSO>();
            BossPhaseModule module = CreateBoss(out HealthModule health, out TestSkills skills,
                Phase(1f, first), Phase(0.5f, second));
            Assert.AreEqual(1, first.Entered);
            skills.Busy = true;
            health.ApplyDamage(60f);
            Assert.IsTrue(module.HasPendingPhase);
            Assert.IsFalse(module.CanStartSkill);
            Assert.IsFalse(module.TryAdvancePhase());
            Assert.AreEqual(0, first.Disposed);
            skills.Busy = false;
            Assert.IsTrue(module.TryAdvancePhase());
            Assert.AreEqual(1, first.Disposed);
            Assert.AreEqual(1, second.Entered);
            Assert.IsFalse(module.TryAdvancePhase());
            module.enabled = false;
            Lifecycle(module, "OnDisable");
            Assert.AreEqual(1, second.Disposed);
            module.enabled = true;
            Lifecycle(module, "OnEnable");
            Assert.AreEqual(2, second.Entered);
            Assert.IsTrue(module.ResetPhases());
            Assert.AreEqual(2, second.Disposed);
            Assert.AreEqual(2, first.Entered);
        }

        [Test]
        public void LethalHealthDoesNotAdvanceBeforeDeathEvent()
        {
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), Phase(0.5f));
            health.OnHealthChanged += (_, __) => Assert.IsFalse(module.TryAdvancePhase());
            health.ApplyDamage(100f);
            Assert.AreEqual(0, module.CurrentPhaseIndex);
            Assert.IsFalse(module.CanStartSkill);
        }

        [Test]
        public void LargeDamageAdvancesInOrderAndInvalidatesOldSelection()
        {
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), Phase(0.7f), Phase(0.3f));
            module.RecordSelection(4);
            health.ApplyDamage(80f);
            Assert.IsTrue(module.TryAdvancePhase());
            Assert.AreEqual(1, module.CurrentPhaseIndex);
            Assert.IsFalse(module.IsSelectionCurrent(4));
            Assert.IsFalse(module.CanStartSkill);
            Assert.IsTrue(module.TryAdvancePhase());
            Assert.AreEqual(2, module.CurrentPhaseIndex);
            Assert.IsTrue(module.CanStartSkill);
        }

        [Test]
        public void SharedDefinitionCreatesIndependentRuntimeEffects()
        {
            CountingEffectSO effect = Asset<CountingEffectSO>();
            BossPhaseDataSO phase = Phase(1f, effect);
            BossPhaseModule first = CreateBoss(out _, out _, phase);
            BossPhaseModule second = CreateBoss(out _, out _, phase);
            Assert.AreEqual(2, effect.Entered);
            first.enabled = false;
            Lifecycle(first, "OnDisable");
            Assert.AreEqual(1, effect.Disposed);
            Assert.IsTrue(second.CanStartSkill);
        }

        [Test]
        public void RemovingPhaseModifierPreservesExternalBuffAndTracksBaseChanges()
        {
            StatSO stat = Asset<StatSO>();
            Set(stat, "maxValue", 100f);
            stat.BaseValue = 10f;
            object external = new object();
            object phase = new object();
            stat.AddModifier(external, 2f);
            stat.AddMultiplier(phase, 1.5f);
            Assert.AreEqual(18f, stat.Value);
            stat.BaseValue = 20f;
            Assert.AreEqual(33f, stat.Value);
            stat.RemoveMultiplier(phase);
            Assert.AreEqual(22f, stat.Value);
            stat.RemoveMultiplier(phase);
            Assert.AreEqual(22f, stat.Value);
        }

        private void ConfigureAnimation(BossPhaseModule module, BossPhaseDataSO phase)
        {
            TestBoss owner = module.GetComponent<TestBoss>();
            AgentRenderer renderer = module.gameObject.AddComponent<AgentRenderer>();
            AgentTrigger trigger = module.gameObject.AddComponent<AgentTrigger>();
            renderer.Initialize(owner);
            var controller = new AnimatorController();
            _objects.Insert(0, controller);
            controller.AddLayer("Base Layer");
            var machine = controller.layers[0].stateMachine;
            _objects.Insert(0, machine);
            var idle = machine.AddState("Idle");
            var transition = machine.AddState("PhaseTransition");
            _objects.Insert(0, idle);
            _objects.Insert(0, transition);
            machine.defaultState = idle;
            renderer.Animator.runtimeAnimatorController = controller;
            renderer.Animator.Rebind();
            renderer.Animator.Update(0f);
            Set(owner, "<AgentRenderer>k__BackingField", renderer);
            Set(owner, "<Trigger>k__BackingField", trigger);
            AnimParamSO animation = Asset<AnimParamSO>();
            Set(animation, "<ParamName>k__BackingField", "PhaseTransition");
            Set(animation, "<ParamHash>k__BackingField", Animator.StringToHash("PhaseTransition"));
            Set(phase, "transitionAnimation", animation);
        }

        [Test]
        public void AnimationDefersEffectsAndReleasesInvincibilityOnCompletion()
        {
            CountingEffectSO effect = Asset<CountingEffectSO>();
            BossPhaseDataSO next = Phase(0.5f, effect);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), next);
            ConfigureAnimation(module, next);
            TestBoss owner = module.GetComponent<TestBoss>();
            EnemyState state = EnemyState.COMBAT;
            owner.StateChannel.Event += value => state = value;
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            Assert.AreEqual(EnemyState.PHASE_TRANSITION, state);
            Assert.IsTrue(owner.GetComponent<BehaviorGraphAgent>().enabled);
            bool rootMotion = owner.AgentRenderer.Animator.applyRootMotion;
            var action = new BossPhaseTransitionAction { Enemy = new BlackboardVariable<AbstractEnemy>(owner) };
            Assert.AreEqual(Node.Status.Running, ActionLifecycle(action, "OnStart"));
            Assert.AreEqual(rootMotion, owner.AgentRenderer.Animator.applyRootMotion);
            Assert.IsTrue(module.GetComponent<AgentRenderer>().enabled);
            Assert.IsTrue(module.IsTransitioning);
            Assert.IsTrue(module.IsTransitionInvincible);
            Assert.AreEqual(0, module.CurrentPhaseIndex);
            Assert.AreEqual(0, effect.Entered);
            Assert.IsFalse(module.CanStartSkill);
            module.GetComponent<TestBoss>().ApplyDamage(new DamageData { DamageAmount = 5f });
            Assert.AreEqual(40f, health.CurrentHealth);
            // Clip-authored events require PlayMode; verify the BT completion path here.
            var playback = (BossPhaseTransitionPlayback)typeof(BossPhaseTransitionAction)
                .GetField("_playback", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(action);
            Set(playback, "<Finished>k__BackingField", true);
            Assert.AreEqual(Node.Status.Success, ActionLifecycle(action, "OnUpdate"));
            ActionLifecycle(action, "OnEnd");
            Assert.AreEqual(EnemyState.COMBAT, state);
            Assert.AreEqual(1, module.CurrentPhaseIndex);
            Assert.AreEqual(1, effect.Entered);
            Assert.IsFalse(module.IsTransitioning);
            Assert.IsTrue(module.GetComponent<AgentRenderer>().enabled);
            Assert.AreEqual(rootMotion, owner.AgentRenderer.Animator.applyRootMotion);
        }

        [Test]
        public void VulnerableTransitionTakesDamageWithoutHitReactionAndCancelsOnDeath()
        {
            BossPhaseDataSO next = Phase(0.5f);
            Set(next, "invincibleDuringTransition", false);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), next);
            ConfigureAnimation(module, next);
            TestBoss owner = module.GetComponent<TestBoss>();
            int hits = 0;
            owner.OnHit = new UnityEvent();
            owner.OnHit.AddListener(() => hits++);
            health.OnDeath += () => owner.OnDeath.Invoke();
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            var playback = new BossPhaseTransitionPlayback(owner, module);
            Assert.IsTrue(playback.Start());
            owner.ApplyDamage(new DamageData { DamageAmount = 10f });
            Assert.AreEqual(30f, health.CurrentHealth);
            Assert.AreEqual(0, hits);
            Assert.IsTrue(module.IsTransitioning);
            owner.ApplyDamage(new DamageData { DamageAmount = 100f });
            Assert.IsFalse(module.IsTransitioning);
            Assert.IsTrue(owner.AgentRenderer is Behaviour renderer && renderer.enabled);
            Assert.AreEqual(0, module.CurrentPhaseIndex);
        }

        [Test]
        public void AnimationTimeoutCompletesInsteadOfLeavingInvincibilityLocked()
        {
            BossPhaseDataSO next = Phase(0.5f);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), next);
            ConfigureAnimation(module, next);
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            bool warned = false;
            Application.LogCallback captureWarning = (message, stackTrace, type) =>
            {
                if (type == LogType.Warning && message == "페이즈 전환 제한 시간을 초과하여 전환을 완료하고 전투 잠금을 해제합니다.")
                    warned = true;
            };
            Application.logMessageReceived += captureWarning;
            try
            {
                typeof(BossPhaseModule).GetMethod("UpdateTransition", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(module, new object[] { 11f });
            }
            finally
            {
                Application.logMessageReceived -= captureWarning;
            }
            Assert.IsTrue(warned);
            Assert.IsFalse(module.IsTransitionInvincible);
            Assert.AreEqual(1, module.CurrentPhaseIndex);
        }

        [Test]
        public void DisablingTransitionPreservesExternalInvincibility()
        {
            BossPhaseDataSO next = Phase(0.5f);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), next);
            ConfigureAnimation(module, next);
            TestBoss owner = module.GetComponent<TestBoss>();
            owner.AddStatus(AgentStatus.Invincible);
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            Lifecycle(module, "OnDisable");
            Assert.IsFalse(module.IsTransitioning);
            Assert.IsTrue(owner.HasStatus(AgentStatus.Invincible));
            Assert.AreEqual(0, module.CurrentPhaseIndex);
        }

        private static Node.Status ActionLifecycle(BossPhaseTransitionAction action, string method)
        {
            object result = typeof(BossPhaseTransitionAction)
                .GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(action, null);
            return result is Node.Status status ? status : Node.Status.Success;
        }

        [Test]
        public void AbortingBtTransitionRestoresPreviousEffectsAndMovementControl()
        {
            CountingEffectSO first = Asset<CountingEffectSO>();
            CountingEffectSO second = Asset<CountingEffectSO>();
            BossPhaseDataSO next = Phase(0.5f, second);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f, first), next);
            ConfigureAnimation(module, next);
            TestBoss owner = module.GetComponent<TestBoss>();
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            var action = new BossPhaseTransitionAction { Enemy = new BlackboardVariable<AbstractEnemy>(owner) };
            Assert.AreEqual(Node.Status.Running, ActionLifecycle(action, "OnStart"));
            Assert.IsTrue(module.GetComponent<AgentRenderer>().enabled);
            ActionLifecycle(action, "OnEnd");
            Assert.IsFalse(module.IsTransitioning);
            Assert.IsTrue(module.GetComponent<AgentRenderer>().enabled);
            Assert.AreEqual(0, module.CurrentPhaseIndex);
            Assert.AreEqual(2, first.Entered);
            Assert.AreEqual(0, second.Entered);
        }

        [Test]
        public void StaleTransitionCallbackCannotCompleteOrCancelNewTransition()
        {
            BossPhaseDataSO next = Phase(0.5f);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), next);
            ConfigureAnimation(module, next);
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            int oldId = module.TransitionId;
            module.CancelTransition(oldId);
            Assert.IsTrue(module.TryAdvancePhase());
            Assert.IsFalse(module.CompleteTransition(oldId));
            module.CancelTransition(oldId);
            Assert.IsTrue(module.IsTransitioning);
            Assert.IsTrue(module.CompleteTransition(module.TransitionId));
        }

        [Test]
        public void BtChecksPhaseRulesBeforeStartingAnOtherwiseAvailableSkill()
        {
            BossPhaseModule module = CreateBoss(out HealthModule health, out TestSkills skills, Phase(1f), Phase(0.5f));
            module.CurrentCombatProfile.skills = new[] { new CombatSkillEntry { skillIndex = 4 } };
            TestBoss owner = module.GetComponent<TestBoss>();
            var action = new UseSkillAction
            {
                Enemy = new BlackboardVariable<AbstractEnemy>(owner),
                SkillNumber = new BlackboardVariable<int>(5)
            };
            module.RecordSelection(5);
            Assert.AreEqual(Node.Status.Failure, typeof(UseSkillAction)
                .GetMethod("OnStart", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(action, null));
            Assert.IsFalse(skills.IsUsingSkill);

            var any = new CanUseAnySkillCondition { Enemy = new BlackboardVariable<AbstractEnemy>(owner) };
            var specific = new CanUseSkillCondition
            {
                Enemy = new BlackboardVariable<AbstractEnemy>(owner),
                SkillNumber = new BlackboardVariable<int>(4),
                TargetGameObject = new BlackboardVariable<GameObject>(owner.gameObject)
            };
            Assert.IsTrue(any.IsTrue());
            Assert.IsTrue(specific.IsTrue());
            module.RecordSelection(4);
            action.SkillNumber.Value = 4;
            health.ApplyDamage(60f);
            Assert.IsTrue(skills.CanUseSkill(4));
            Assert.IsFalse(any.IsTrue());
            Assert.IsFalse(specific.IsTrue());
            Assert.AreEqual(Node.Status.Failure, typeof(UseSkillAction)
                .GetMethod("OnStart", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(action, null));
            Assert.IsFalse(skills.IsUsingSkill);
        }

        [Test]
        public void SharedEnemySkillModuleWorksWithoutBossModules()
        {
            var go = new GameObject("일반 적 스킬 테스트");
            _objects.Add(go);
            TestBoss owner = go.AddComponent<TestBoss>();
            EnemySkillModule module = go.AddComponent<EnemySkillModule>();
            var skill = new TestSkill();
            Set(module, "<Enemy>k__BackingField", owner);
            Set(module, "_skillDict", new Dictionary<int, ISkill> { { 4, skill } });
            Assert.IsTrue(module.CanUseAnySkill());
            Assert.IsTrue(module.CanUseSkill(4));
            Assert.IsFalse(module.CanUseSkill(5));
            module.UseSkill(4);
            Assert.IsTrue(module.IsUsingSkill);
            Assert.IsFalse(module.CanUseSkill(4));
            module.StopSkillIfNotFinished();
            Assert.IsFalse(module.IsUsingSkill);
            Assert.IsTrue(module.CanUseSkill(4));
        }

        private sealed class TestSkill : ISkill
        {
            public event Action OnSkillEnd;
            public SkillDataSO SkillData => null;
            public bool IsUsing { get; private set; }
            public float NormalizedCooldown => 1f;
            public void InitializeSkill(ISkillModule skillModule) { }
            public bool CanUseSkill(GameObject target = null) => !IsUsing;
            public void UseSkill(GameObject target = null) => IsUsing = true;
            public void StopSkill()
            {
                IsUsing = false;
                OnSkillEnd?.Invoke();
            }
        }

        [Test]
        public void AttackInterruptOptionStopsSkillBeforeRequestingTransition()
        {
            CountingEffectSO effect = Asset<CountingEffectSO>();
            BossPhaseDataSO next = Phase(0.5f, effect);
            BossPhaseModule module = CreateBoss(out HealthModule health, out TestSkills skills, Phase(1f), next);
            ConfigureAnimation(module, next);
            skills.Busy = true;
            health.ApplyDamage(60f);
            Assert.IsFalse(module.CanAdvancePhase);
            Set(next, "transitionDuringAttack", true);
            Assert.IsTrue(module.CanAdvancePhase);
            skills.OnCurrentSkillEnd += () =>
            {
                Assert.IsFalse(module.CanStartSkill);
                Assert.IsFalse(module.TryAdvancePhase());
            };
            Assert.IsTrue(module.TryAdvancePhase());
            Assert.IsFalse(skills.IsUsingSkill);
            Assert.IsTrue(module.IsTransitioning);
            Assert.AreEqual(0, effect.Entered);
            Assert.AreEqual(1, skills.StopCount);
        }

        [Test]
        public void DeathDuringAttackCleanupPreventsPhaseTransition()
        {
            BossPhaseDataSO next = Phase(0.5f);
            Set(next, "transitionDuringAttack", true);
            BossPhaseModule module = CreateBoss(out HealthModule health, out TestSkills skills, Phase(1f), next);
            skills.Busy = true;
            health.ApplyDamage(60f);
            skills.OnCurrentSkillEnd += () => health.ApplyDamage(100f);
            Assert.IsFalse(module.TryAdvancePhase());
            Assert.IsFalse(module.IsTransitioning);
            Assert.AreEqual(0, module.CurrentPhaseIndex);
        }

        [Test]
        public void TransitionKeepsNavRendererEnabledAndRestoresNavigationPause()
        {
            BossPhaseDataSO next = Phase(0.5f);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, Phase(1f), next);
            ConfigureAnimation(module, next);
            TestBoss owner = module.GetComponent<TestBoss>();
            Animator animator = owner.AgentRenderer.Animator;
            var renderer = module.gameObject.AddComponent<NavAgentRenderer>();
            Set(renderer, "<Animator>k__BackingField", animator);
            Set(owner, "<AgentRenderer>k__BackingField", renderer);
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            var playback = new BossPhaseTransitionPlayback(owner, module);
            Assert.IsTrue(playback.Start());
            Assert.IsTrue(renderer.enabled);
            Assert.IsTrue(renderer.NavigationAnimationPaused);
            playback.Dispose();
            Assert.IsTrue(renderer.enabled);
            Assert.IsFalse(renderer.NavigationAnimationPaused);
        }

        [Test]
        public void PhaseAnimationActionReadsEachBossCurrentPhaseWithoutChangingFallback()
        {
            AnimParamSO walk = Asset<AnimParamSO>();
            AnimParamSO run = Asset<AnimParamSO>();
            AnimParamSO idle = Asset<AnimParamSO>();
            AnimParamSO fallback = Asset<AnimParamSO>();
            Set(walk, "<ParamHash>k__BackingField", 10);
            Set(run, "<ParamHash>k__BackingField", 20);
            Set(idle, "<ParamHash>k__BackingField", 30);
            Set(fallback, "<ParamHash>k__BackingField", 40);
            BossPhaseDataSO first = Phase(1f);
            BossPhaseDataSO second = Phase(0.5f);
            Set(first, "chaseAnimation", walk);
            Set(second, "chaseAnimation", run);
            Set(second, "idleAnimation", idle);
            BossPhaseModule module = CreateBoss(out HealthModule health, out _, first, second);
            TestBoss owner = module.GetComponent<TestBoss>();
            var renderer = new RecordingRenderer();
            Set(owner, "<AgentRenderer>k__BackingField", renderer);
            var action = new PlayBossPhaseAnimationAction
            {
                Enemy = new BlackboardVariable<AbstractEnemy>(owner),
                AnimationType = new BlackboardVariable<BossPhaseAnimationType>(BossPhaseAnimationType.Chase),
                DefaultClip = new BlackboardVariable<AnimParamSO>(fallback)
            };
            Assert.AreEqual(Node.Status.Success, PlayPhaseAnimation(action));
            Assert.AreEqual(10, renderer.LastHash);
            health.ApplyDamage(60f);
            Assert.IsTrue(module.TryAdvancePhase());
            Assert.AreEqual(Node.Status.Success, PlayPhaseAnimation(action));
            Assert.AreEqual(20, renderer.LastHash);
            action.AnimationType.Value = BossPhaseAnimationType.Idle;
            Assert.AreEqual(Node.Status.Success, PlayPhaseAnimation(action));
            Assert.AreEqual(30, renderer.LastHash);
            Assert.AreSame(fallback, action.DefaultClip.Value);
            Assert.AreSame(walk, first.ChaseAnimation);
        }

        [Test]
        public void PhaseAnimationActionFallsBackForEmptySettingsAndOrdinaryEnemies()
        {
            BossPhaseModule module = CreateBoss(out _, out _, Phase(1f));
            TestBoss owner = module.GetComponent<TestBoss>();
            var renderer = new RecordingRenderer();
            Set(owner, "<AgentRenderer>k__BackingField", renderer);
            AnimParamSO fallback = Asset<AnimParamSO>();
            Set(fallback, "<ParamHash>k__BackingField", 40);
            var action = new PlayBossPhaseAnimationAction
            {
                Enemy = new BlackboardVariable<AbstractEnemy>(owner),
                DefaultClip = new BlackboardVariable<AnimParamSO>(fallback)
            };
            Assert.AreEqual(Node.Status.Success, PlayPhaseAnimation(action));
            Assert.AreEqual(40, renderer.LastHash);
            Set(owner, "_moduleDict", new Dictionary<Type, IModule>());
            action.AnimationType.Value = BossPhaseAnimationType.Chase;
            Assert.AreEqual(Node.Status.Success, PlayPhaseAnimation(action));
            Assert.AreEqual(40, renderer.LastHash);
        }

        private static Node.Status PlayPhaseAnimation(PlayBossPhaseAnimationAction action)
            => (Node.Status)typeof(PlayBossPhaseAnimationAction)
                .GetMethod("OnStart", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(action, null);

        private sealed class RecordingRenderer : IRenderer
        {
            public Animator Animator => null;
            public int LastHash;
            public void PlayClip(int clipHash, float normalizedTime, float crossFadeDuration, int layerIndex = 0)
                => LastHash = clipHash;
        }

        // 기본 어셈블리의 테스트 검색 여부와 무관하게 메뉴와 executeMethod로 실행할 수 있다.
        [MenuItem("Tools/KYM/Run Boss Phase Tests")]
        public static void RunBatch()
        {
            var tests = new BossPhaseTests();
            Action[] cases = { tests.WaitsForAttackAndReplacesEffectsWithoutRepeating,
                tests.LethalHealthDoesNotAdvanceBeforeDeathEvent,
                tests.LargeDamageAdvancesInOrderAndInvalidatesOldSelection,
                tests.SharedDefinitionCreatesIndependentRuntimeEffects,
                tests.RemovingPhaseModifierPreservesExternalBuffAndTracksBaseChanges,
                tests.AnimationDefersEffectsAndReleasesInvincibilityOnCompletion,
                tests.VulnerableTransitionTakesDamageWithoutHitReactionAndCancelsOnDeath,
                tests.AnimationTimeoutCompletesInsteadOfLeavingInvincibilityLocked,
                tests.DisablingTransitionPreservesExternalInvincibility,
                tests.AbortingBtTransitionRestoresPreviousEffectsAndMovementControl,
                tests.StaleTransitionCallbackCannotCompleteOrCancelNewTransition,
                tests.BtChecksPhaseRulesBeforeStartingAnOtherwiseAvailableSkill,
                tests.SharedEnemySkillModuleWorksWithoutBossModules,
                tests.AttackInterruptOptionStopsSkillBeforeRequestingTransition,
                tests.DeathDuringAttackCleanupPreventsPhaseTransition,
                tests.TransitionKeepsNavRendererEnabledAndRestoresNavigationPause,
                tests.PhaseAnimationActionReadsEachBossCurrentPhaseWithoutChangingFallback,
                tests.PhaseAnimationActionFallsBackForEmptySettingsAndOrdinaryEnemies };
            foreach (Action test in cases)
            {
                try { test(); }
                finally { tests.Cleanup(); }
            }
            Debug.Log("BOSS_PHASE_TESTS_PASSED: " + cases.Length);
        }
    }

    public class TestBoss : AbstractEnemy
    {
        protected override void Awake() { }
        protected override void Start() { }
        protected override void OnDestroy() { }
    }

    public class CountingEffectSO : BossPhaseEffectSO
    {
        public int Entered;
        public int Disposed;
        public override BossPhaseEffect CreateEffect(AbstractEnemy owner) => new Runtime(this);
        private sealed class Runtime : BossPhaseEffect
        {
            private readonly CountingEffectSO _data;
            private bool _active;
            public Runtime(CountingEffectSO data) => _data = data;
            public override void Enter() { _active = true; _data.Entered++; }
            public override void Dispose() { if (_active) _data.Disposed++; _active = false; }
        }
    }

    public class TestSkills : ISkillModule
    {
        public bool Busy;
        public int StopCount;
        public bool IsUsingSkill => Busy;
        public ModuleOwner Owner => null;
        public event Action OnCurrentSkillEnd;
        public bool CanUseAnySkill(GameObject target = null) => !Busy;
        public bool CanUseSkill(int index, GameObject target = null) => !Busy;
        public void UseSkill(int index, GameObject target = null) => Busy = true;
        public void InvokeSkillEnd() { Busy = false; OnCurrentSkillEnd?.Invoke(); }
        public void StopSkillIfNotFinished()
        {
            if (!Busy) return;
            StopCount++;
            InvokeSkillEnd();
        }
    }
}
