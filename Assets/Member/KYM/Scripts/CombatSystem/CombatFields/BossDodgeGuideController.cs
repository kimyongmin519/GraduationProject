using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.Enemies;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.Player.Combat.Skills;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    public class BossDodgeGuideController : MonoBehaviour, ISaveable
    {
        private enum GuideState { Waiting, Armed, Showing, Finished }
        [Serializable]
        private struct GuideSaveData { public bool Completed; }

        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        private bool _guideCompleted;

        public string GetSaveData() => JsonUtility.ToJson(new GuideSaveData { Completed = _guideCompleted });

        public void RestoreData(string data)
        {
            CancelGuide();
            _guideCompleted = !string.IsNullOrEmpty(data) && JsonUtility.FromJson<GuideSaveData>(data).Completed;
            _state = _guideCompleted ? GuideState.Finished : GuideState.Waiting;
            TryArm();
            ApplyRollRestriction();
        }

        [SerializeField] private BossIntroController intro;
        [SerializeField] private BossZone zone;
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private CameraFeedbackSO guideFeedback;
        [SerializeField] private CameraFeedbackSO recoveryFeedback;
        [SerializeField] private CameraFeedbackSO successFeedback;
        [SerializeField, Min(0.1f)] private float guideDuration = 3f;
        [SerializeField] private string message = "SPACE를 짧게 눌러 굴러서 피하세요!";

        private PlayerController _player;
        private AbstractEnemy _boss;
        private PlayerSkillModule _skills;
        private PlayerRollingSkill _rollingSkill;
        private BossDodgeGuideTrigger _guideTrigger;
        private GuideState _state;
        private Guid _guidePlaybackId;
        private Guid _recoveryPlaybackId;
        private float _endTime;

        private void OnEnable()
        {
            zone.OnPlayerEnter += HandlePlayerEnter;
            zone.OnPlayerExit += HandlePlayerExit;
            intro.OnBossIntroCompleted += HandleBossReady;
            if (intro.SpawnedBoss != null) HandleBossReady(intro.SpawnedBoss);
        }

        private void HandlePlayerEnter(PlayerController player)
        {
            if (_player == player) return;
            UnsubscribePlayer();
            _player = player;
            _skills = player.GetModule<PlayerSkillModule>();
            _rollingSkill = _skills.GetSkill<PlayerRollingSkill>();
            _skills.OnSkillStarted += HandleSkillStarted;
            _player.OnDeath.AddListener(HandlePlayerDeath);
            if (!_guideCompleted && _state == GuideState.Finished) _state = GuideState.Waiting;
            TryArm();
            ApplyRollRestriction();
        }

        private void HandleBossReady(AbstractEnemy boss)
        {
            if (_boss == boss) return;
            CancelGuide();
            UnsubscribeBoss();
            _boss = boss;
            _guideTrigger = boss.GetModule<BossDodgeGuideTrigger>();
            Debug.Assert(_guideTrigger != null, "회피 안내 보스에는 BossDodgeGuideTrigger가 필요합니다.", this);
            _guideTrigger.OnGuideRequested += BeginGuide;
            _boss.OnDeath.AddListener(HandleBossDeath);
            _state = _guideCompleted ? GuideState.Finished : GuideState.Waiting;
            TryArm();
            ApplyRollRestriction();
        }

        private void TryArm()
        {
            if (!_guideCompleted && _state == GuideState.Waiting && _player != null && _boss != null)
                _state = GuideState.Armed;
        }

        private void ApplyRollRestriction()
        {
            if (_player == null) return;
            if (_guideCompleted || _state == GuideState.Showing || _state == GuideState.Finished)
                _player.PlayerInput.ClearInputRestriction(this);
            else
                _player.PlayerInput.SetInputRestriction(this, PlayerInputMask.All & ~PlayerInputMask.Roll);
        }

        private void BeginGuide()
        {
            if (_state != GuideState.Armed || _player.IsDead || _boss.IsDead) return;
            if (!IsPlayerInGuideAttackRange()) return;

            _state = GuideState.Showing;
            ApplyRollRestriction();
            _endTime = Time.unscaledTime + guideDuration;
            _player.StaminaModule.EnsureMinimum(_rollingSkill.StaminaCost);
            StopFeedback(ref _recoveryPlaybackId);
            _guidePlaybackId = PlayFeedback(guideFeedback);
            uiChannel.RaiseEvent(BossDodgeGuideEvents.SetUI.InitData(true, message));
        }

        private bool IsPlayerInGuideAttackRange()
        {
            SkillDataSO skillData = _boss.SkillModule.CurrentSkillData;
            if (skillData == null) return false;

            Vector3 offset = _player.transform.position - _boss.SkillModule.CurrentSkillStartPosition;
            offset.y = 0f;
            float range = Mathf.Max(0f, skillData.skillRange);
            return offset.sqrMagnitude <= range * range;
        }

        private void HandleSkillStarted(ISkill skill)
        {
            if (_state == GuideState.Showing && skill is PlayerRollingSkill)
                FinishGuide(true);
        }

        private void Update()
        {
            if (_state == GuideState.Showing && Time.unscaledTime >= _endTime)
                FinishGuide(false);
        }

        private void FinishGuide(bool succeeded)
        {
            _guideCompleted = succeeded;
            _state = succeeded ? GuideState.Finished : GuideState.Armed;
            ApplyRollRestriction();
            StopFeedback(ref _guidePlaybackId);
            HideGuideText();
            _recoveryPlaybackId = PlayFeedback(succeeded ? successFeedback : recoveryFeedback);
        }

        private Guid PlayFeedback(CameraFeedbackSO preset)
        {
            PlayCameraFeedbackEvent request = CameraFeedbackEvents.Play.InitData(preset, _player.transform.position);
            Guid id = request.PlaybackId;
            cameraChannel.RaiseEvent(request);
            return id;
        }

        private void StopFeedback(ref Guid playbackId)
        {
            if (playbackId == Guid.Empty) return;
            Guid id = playbackId;
            playbackId = Guid.Empty;
            cameraChannel.RaiseEvent(CameraFeedbackEvents.Stop.InitData(id));
        }

        private void HideGuideText() =>
            uiChannel.RaiseEvent(BossDodgeGuideEvents.SetUI.InitData(false, string.Empty));

        private void CancelGuide()
        {
            _state = GuideState.Finished;
            ApplyRollRestriction();
            StopFeedback(ref _guidePlaybackId);
            StopFeedback(ref _recoveryPlaybackId);
            HideGuideText();
        }

        private void HandlePlayerDeath()
        {
            CancelGuide();
        }

        private void HandleBossDeath()
        {
            CancelGuide();
        }

        private void HandlePlayerExit()
        {
            CancelGuide();
            UnsubscribePlayer();
            _player = null;
            _skills = null;
            _rollingSkill = null;
        }

        private void UnsubscribePlayer()
        {
            if (_skills != null) _skills.OnSkillStarted -= HandleSkillStarted;
            if (_player != null)
            {
                _player.OnDeath.RemoveListener(HandlePlayerDeath);
                _player.PlayerInput.ClearInputRestriction(this);
            }
        }

        private void UnsubscribeBoss()
        {
            if (_guideTrigger != null) _guideTrigger.OnGuideRequested -= BeginGuide;
            if (_boss != null) _boss.OnDeath.RemoveListener(HandleBossDeath);
        }

        private void OnDisable()
        {
            zone.OnPlayerEnter -= HandlePlayerEnter;
            zone.OnPlayerExit -= HandlePlayerExit;
            intro.OnBossIntroCompleted -= HandleBossReady;
            CancelGuide();
            UnsubscribePlayer();
            UnsubscribeBoss();
            _player = null;
            _boss = null;
            _skills = null;
            _rollingSkill = null;
            _guideTrigger = null;
        }
    }
}
