using System;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.CameraSystem.CameraFeedbacks;

namespace Member.KYM.Scripts.CoreSystem.Events.CameraEvents
{
    public class CameraFeedbackPlayback
    {
        private enum StepState
        {
            Waiting,
            Playing,
            Finished
        }

        private readonly CameraFeedbackRequestData _request;
        private readonly CameraFeedbackStep[] _steps;
        private readonly StepState[] _states;
        private readonly double _startedAt;

        private int _completedSteps;

        public Guid PlaybackId => _request.PlaybackId;
        public CameraFeedbackSO Preset => _request.Preset;
        public bool IsFinished => _completedSteps == _steps.Length;

        public CameraFeedbackPlayback(CameraFeedbackRequestData request, double startedAt)
        {
            _request = request;
            _steps = request.Preset.steps;
            _states = new StepState[_steps.Length];
            _startedAt = startedAt;
        }

        public void Tick(double currentTime, GameEventChannelSO channel)
        {
            for (int i = 0; i < _steps.Length; i++)
            {
                if (_states[i] == StepState.Finished) continue;

                CameraFeedbackStep step = _steps[i];
                double startTime = _startedAt + step.startTime;
                double endTime = startTime + step.duration;

                if (_states[i] == StepState.Waiting)
                {
                    if (currentTime < startTime) continue;

                    // 이미 지나간 짧은 효과를 뒤늦게 시작하지 않는다.
                    if (currentTime >= endTime)
                    {
                        FinishStep(i);
                        continue;
                    }

                    _states[i] = StepState.Playing;

                    channel.RaiseEvent(CameraFeedbackEvents.StepStarted.InitData(
                        _request, i, step, startTime));
                }

                if (currentTime >= endTime)
                {
                    channel.RaiseEvent(CameraFeedbackEvents.StepStopped.InitData(
                        PlaybackId, i));

                    FinishStep(i);
                }
            }
        }

        public void Stop(GameEventChannelSO channel)
        {
            for (int i = 0; i < _steps.Length; i++)
            {
                if (_states[i] == StepState.Finished) continue;

                if (_states[i] == StepState.Playing)
                {
                    channel.RaiseEvent(CameraFeedbackEvents.StepStopped.InitData(
                        PlaybackId, i));
                }

                FinishStep(i);
            }
        }

        private void FinishStep(int index)
        {
            _states[index] = StepState.Finished;
            _completedSteps++;
        }
    }
}
