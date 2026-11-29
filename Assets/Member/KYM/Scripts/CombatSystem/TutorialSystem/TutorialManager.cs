using System;
using System.Collections.Generic;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class TutorialManager : MonoBehaviour, ISaveable
    {
        [SerializeField] private PlayerController player;
        [FormerlySerializedAs("gameplayChannel")]
        [SerializeField] private GameEventChannelSO tutorialChannel;
        [SerializeField] private TutorialStepDataSO[] steps = Array.Empty<TutorialStepDataSO>();
        [SerializeField] private GameEventChannelSO dataChannel;
        [SerializeField] private TutorialIntroController introController;
        [Header("씬 시작 설정")]
        [SerializeField] private bool autoStartOnSceneLoad;
        [SerializeField] private TimelineManager timeline;
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }

        private int _currentIdx;
        private TutorialStep _currentStep;
        private TutorialContext _context;
        private TutorialProgressData _progress = new();
        private TutorialProgressData _pendingProgress;
        private bool _loadReady;
        private bool _started;
        private bool _refreshPending;
        private bool _beginRequested;

        public TutorialStep CurrentStep => _currentStep;
        public IReadOnlyList<TutorialStepDataSO> Steps => steps;
        public bool HasStarted => _progress.HasStarted;
        public bool IsProgressReady => _loadReady && _started && !_refreshPending;
        public event Action<TutorialStep> OnStepChanged;
        public event Action<TutorialStep> OnStepStarted;
        public event Action<TutorialStep> OnStepCompleted;
        public event Action<TutorialStep> OnProgressChanged;
        public event Action OnProgressRestored;
        public UnityEvent OnTutorialCompleted;

        private void OnEnable()
        {
            dataChannel.AddListener<SaveRestoreCompletedEvent>(HandleRestoreCompleted);
            if (_loadReady) _refreshPending = true;
        }

        private void Start() => _started = true;

        private void Update()
        {
            if (!_loadReady || !_started || !_refreshPending) return;
            if (timeline != null && timeline.IsPlaying) return;
            _refreshPending = false;

            if (_pendingProgress != null)
            {
                EndCurrentStep(false);
                _progress = _pendingProgress;
                _pendingProgress = null;
            }
            else EndCurrentStep(true);

            _context ??= new TutorialContext(player, tutorialChannel);
            // 이전 저장에 튜토리얼 기록이 없어도 완료한 인트로를 다시 기다리지 않는다.
            if (autoStartOnSceneLoad || _beginRequested || introController != null && introController.PlaybackCompleted)
                _progress.HasStarted = true;

            _beginRequested = false;
            FindCurrentIndex();
            OnStepChanged?.Invoke(null);
            OnProgressRestored?.Invoke();

            if (_progress.HasStarted && _currentIdx < steps.Length)
                BeginCurrentStep();
            else player.PlayerInput.ClearInputRestriction(this);
        }

        private void HandleRestoreCompleted(SaveRestoreCompletedEvent evt)
        {
            _loadReady = true;
            _refreshPending = true;
        }

        public string GetSaveData()
        {
            if (_pendingProgress != null)
                return SerializeProgress(_pendingProgress);

            CaptureCurrentStep();
            if (_beginRequested) _progress.HasStarted = true;
            return SerializeProgress(_progress);
        }

        private string SerializeProgress(TutorialProgressData progress)
        {
            foreach (TutorialStepDataSO step in steps)
            {
                if (step.SaveObjectiveProgress) continue;
                TutorialStepProgress saved = progress.Steps.Find(item => item.StepKey == step.ProgressKey);
                saved?.Objectives?.Clear();
            }
            return JsonUtility.ToJson(progress);
        }

        public void RestoreData(string data)
        {
            _pendingProgress = JsonUtility.FromJson<TutorialProgressData>(data);
        }

        public bool IsStepCompleted(TutorialStepDataSO step)
        {
            return _progress.Steps.Exists(item => item.StepKey == step.ProgressKey && item.Completed);
        }

        private void FindCurrentIndex()
        {
            _currentIdx = Array.FindIndex(steps, step => !IsStepCompleted(step));
            if (_currentIdx < 0) _currentIdx = steps.Length;
        }

        [ContextMenu("튜토리얼 시작")]
        public void BeginTutorial()
        {
            if (_currentStep != null || !Application.isPlaying) return;
            _beginRequested = true;
            _refreshPending = true;
        }

        private void BeginCurrentStep()
        {
            TutorialStepDataSO data = steps[_currentIdx];
            TutorialStepProgress saved = _progress.Steps.Find(item => item.StepKey == data.ProgressKey);
            _currentStep = new TutorialStep(data, _context, saved);
            player.PlayerInput.SetInputRestriction(this, _currentStep.StepData.AllowedInputs);
            _currentStep.OnCompleted += HandleStepCompleted;
            _currentStep.OnProgressChanged += HandleProgressChanged;
            TutorialStep step = _currentStep;
            OnStepChanged?.Invoke(_currentStep);
            step.Begin();
            if (_currentStep == step)
                OnStepStarted?.Invoke(step);
        }

        private void HandleStepCompleted()
        {
            TutorialStep completedStep = _currentStep;
            CaptureCurrentStep();
            EndCurrentStep(false);
            OnStepCompleted?.Invoke(completedStep);
            FindCurrentIndex();

            if (_currentIdx >= steps.Length)
            {
                player.PlayerInput.ClearInputRestriction(this);
                OnStepChanged?.Invoke(null);
                OnTutorialCompleted?.Invoke();
                Debug.Log("튜토리얼 완료");
                return;
            }

            BeginCurrentStep();
        }

        private void HandleProgressChanged()
        {
            CaptureCurrentStep();
            OnProgressChanged?.Invoke(_currentStep);
        }

        private void CaptureCurrentStep()
        {
            if (_currentStep == null) return;

            TutorialStepProgress captured = _currentStep.CaptureProgress();
            int index = _progress.Steps.FindIndex(item => item.StepKey == captured.StepKey);
            if (index < 0) _progress.Steps.Add(captured);
            else _progress.Steps[index] = captured;
        }

        private void EndCurrentStep(bool capture)
        {
            if (_currentStep == null) return;
            if (capture) CaptureCurrentStep();
            TutorialStep step = _currentStep;
            _currentStep = null;
            step.OnCompleted -= HandleStepCompleted;
            step.OnProgressChanged -= HandleProgressChanged;
            step.End();
        }

        private void OnDisable()
        {
            dataChannel.RemoveListener<SaveRestoreCompletedEvent>(HandleRestoreCompleted);
            if (_currentStep != null)
            {
                EndCurrentStep(true);
                OnStepChanged?.Invoke(null);
            }
            if (player != null && player.PlayerInput != null)
                player.PlayerInput.ClearInputRestriction(this);
        }
    }
}
