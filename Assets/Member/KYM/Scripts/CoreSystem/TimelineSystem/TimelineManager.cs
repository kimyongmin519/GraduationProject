using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Reflex.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.CoreSystem.TimelineSystem
{
    [RequireComponent(typeof(PlayableDirector))]
    [DisallowMultipleComponent]
    public class TimelineManager : MonoBehaviour, IInstaller
    {
        [SerializeField] private GameEventChannelSO uiChannel;

        private PlayableDirector _director;
        private bool _cancelled;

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

        public void Play(TimelineAsset timelineAsset)
        {
            if (IsPlaying) return;
            Debug.Assert(timelineAsset != null, "재생할 Timeline 에셋을 전달해야 합니다.", this);
            if (timelineAsset == null) return;

            _director.playableAsset = timelineAsset;
            _cancelled = false;
            IsPlaying = true;
            _director.time = 0;
            OnStarted?.Invoke();
            if (IsPlaying)
            {
                _director.Play();
                uiChannel.RaiseEvent(TimelineEvents.Started);
            }
        }

        public void Pause()
        {
            if (!IsPlaying) return;
            _director.Pause();
            // 재생 직후 멈춰도 현재 시간의 자세와 카메라를 적용한다.
            _director.Evaluate();
        }

        public void Resume()
        {
            if (IsPaused) _director.Resume();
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
            bool cancelled = _cancelled;
            uiChannel.RaiseEvent(TimelineEvents.Ended);
            OnEnded?.Invoke();
            if (cancelled) OnCancelled?.Invoke();
            else OnCompleted?.Invoke();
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
