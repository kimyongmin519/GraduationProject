using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Reflex.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    [RequireComponent(typeof(PlayableDirector))]
    [DisallowMultipleComponent]
    public class TimelineManager : MonoBehaviour, IInstaller
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [Header("종료 화면 복원")]
        [SerializeField, Min(0f)] private float endFadeOutDuration = 0.35f;
        [Header("길게 눌러 스킵")]
        [SerializeField, Min(0.1f)] private float skipHoldDuration = 1f;

        private PlayableDirector _director;
        private bool _cancelled;
        private float _skipHoldTime;
        private bool _skipHoldStarted;
        private bool _skipCompleted;
        private bool _skipUIVisible;
        private int _skipFramesBeforeEnd;

        public bool IsPlaying { get; private set; }
        public bool IsPaused => IsPlaying && _director.state == PlayState.Paused;
        public event Action OnStarted;
        public event Action OnCompleted;
        public event Action OnCancelled;
        public event Action OnEnded;

        private void Awake()
        {
            _director = GetComponent<PlayableDirector>();
            _director.playOnAwake = false; //시작하자마자 재생 막기
            _director.extrapolationMode = DirectorWrapMode.None; //홀드나 반복하지않고 바로 종료
        }

        private void OnEnable() => _director.stopped += HandleStopped;

        public void Play(TimelineAsset timelineAsset) => Play(timelineAsset, 10);

        public void Play(TimelineAsset timelineAsset, int skipFramesBeforeEnd, bool stopBgm = true)
        {
            if (IsPlaying) return;
            Debug.Assert(timelineAsset != null, "재생할 Timeline 에셋을 전달해야 합니다.", this);
            if (timelineAsset == null) return;

            _director.playableAsset = timelineAsset;
            _cancelled = false;
            _skipCompleted = false;
            _skipFramesBeforeEnd = Mathf.Max(1, skipFramesBeforeEnd);
            ResetSkipInput();
            IsPlaying = true;
            _director.time = 0;
            OnStarted?.Invoke();
            if (IsPlaying)
            {
                _director.Play();
                uiChannel.RaiseEvent(TimelineEvents.Started.InitData(stopBgm));
            }
        }

        public void Pause()
        {
            if (!IsPlaying) return;
            ResetSkipInput();
            _director.Pause();
            // 재생 직후 멈춰도 현재 시간의 자세와 카메라를 적용한다.
            _director.Evaluate();
        }

        public void Resume()
        {
            if (IsPaused) _director.Resume();
        }

        private void Update()
        {
            if (!IsPlaying || IsPaused || _skipCompleted || !Application.isFocused)
            {
                ResetSkipInput();
                return;
            }

            Keyboard keyboard = Keyboard.current;
            UpdateSkipInput(Time.unscaledDeltaTime, keyboard != null && keyboard.spaceKey.isPressed,
                keyboard != null && keyboard.spaceKey.wasPressedThisFrame);
        }

        private void UpdateSkipInput(float deltaTime, bool pressed, bool pressedThisFrame)
        {
            if (!pressed)
            {
                _skipHoldStarted = false;
                _skipHoldTime = 0f;
            }
            else
            {
                if (pressedThisFrame) _skipHoldStarted = true;
                if (_skipHoldStarted) _skipHoldTime += deltaTime;
            }

            float progress = Mathf.Clamp01(_skipHoldTime / skipHoldDuration);
            _skipUIVisible = true;
            uiChannel.RaiseEvent(TimelineEvents.SkipProgress.InitData(this, true, progress));

            if (progress >= 1f)
                SkipToEnding(_skipFramesBeforeEnd);
        }

        private void ResetSkipInput()
        {
            _skipHoldTime = 0f;
            _skipHoldStarted = false;
            if (!_skipUIVisible) return;

            _skipUIVisible = false;
            uiChannel.RaiseEvent(TimelineEvents.SkipProgress.InitData(this, false, 0f));
        }

        public void SkipToEnding(int framesBeforeEnd)
        {
            if (!IsPlaying || _skipCompleted) return;

            _skipCompleted = true;
            ResetSkipInput();
            TimelineAsset asset = (TimelineAsset)_director.playableAsset;
            double timeBeforeEnd = Mathf.Max(1, framesBeforeEnd) / asset.editorSettings.frameRate;
            SkipTo(asset.duration - timeBeforeEnd);
        }

        public void SkipTo(double time)
        {
            if (!IsPlaying) return;
            double targetTime = Math.Clamp(time, 0d, _director.duration);
            // 목표 구간에 도달한 뒤 다시 눌러도 이전 시점으로 돌아가지 않는다.
            if (_director.time >= targetTime) return;

            _director.Pause();
            _director.time = targetTime;
            _director.Evaluate();
            if (!IsPlaying) return;

            if (targetTime >= _director.duration)
            {
                _director.Stop();
                Finish();
            }
            else _director.Resume();
        }

        public void Cancel()
        {
            if (!IsPlaying) return;
            _cancelled = true;
            _director.Stop();
            // 비활성화 과정에서 Director의 정지 알림이 오지 않아도 종료를 처리한다.
            Finish();
        }

        private void HandleStopped(PlayableDirector director) => Finish();

        private void Finish()
        {
            if (!IsPlaying) return;
            IsPlaying = false;
            ResetSkipInput();
            bool cancelled = _cancelled;
            try
            {
                uiChannel.RaiseEvent(TimelineEvents.Ended);
                OnEnded?.Invoke();
                if (cancelled) OnCancelled?.Invoke();
                else OnCompleted?.Invoke();
            }
            finally
            {
                uiChannel.RaiseEvent(SceneLoadEvents.FadeOut.InitData(endFadeOutDuration));
            }
        }

        private void OnDisable()
        {
            Cancel();
            _director.stopped -= HandleStopped;
        }


        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(this);
        }
    }
}
