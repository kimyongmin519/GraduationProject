using System;
using System.Collections.Generic;
using System.Linq;
using LitMotion;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Effects
{
    // UI의 하나의 연출 Sequence. 이 컴포넌트를 사용해서 연출을 재생한다.
    public class UISequence : MonoBehaviour
    {
        // UI Effect 실행 순서
        [SerializeField] private List<UIEffectStep> steps = new();
        // 
        private readonly List<AbstractUIEffect> _effects = new();
        // 끊긴 연출만 바꾸던 값. 원래 모습으로 돌려보낸다.
        private readonly List<AbstractUIEffect> _returning = new();
        private MotionHandle _motion;

        public IReadOnlyList<UIEffectStep> Steps => steps;
        public IEnumerable<Component> Targets => _effects.Select(effect => effect.Target);
        public float Duration { get; private set; }
        public bool IsPlaying => _motion.IsActive();

        private void OnDestroy() => _motion.TryCancel();

        // 인스펙터에서 칸을 복제하면 이펙트 객체를 함께 쓰게 되므로 따로 복사한다.
        private void OnValidate()
        {
            HashSet<AbstractUIEffect> used = new();
            foreach (UIEffectStep step in steps)
            {
                if (step.effect != null && !used.Add(step.effect)) step.effect = step.effect.Clone();
            }
        }

        // 재생할 이펙트를 준비한다. 다시 부르면 처음부터 새로 준비한다.
        public void Build()
        {
            _effects.Clear();
            Duration = 0f;
            (float start, float end)[] times = GetTimes();
            for (int i = 0; i < steps.Count; i++)
            {
                string problem = steps[i].GetProblem();
                if (problem != null)
                {
                    // 플레이 중이 아닐 때는 인스펙터가 알려준다.
                    if (Application.isPlaying) Debug.LogWarning($"{name} 연출의 {i + 1}번째 칸을 건너뜁니다. {problem}", this);
                    continue;
                }

                // 미리보는 동안 인스펙터에서 값을 고칠 수 있어서 복사해서 쓴다.
                AbstractUIEffect effect = steps[i].effect.Clone();
                effect.SetStartTime(times[i].start);
                effect.IsFirst = !_effects.Exists(effect.IsSame);
                _effects.Add(effect);
                Duration = Mathf.Max(Duration, times[i].end);
            }
        }

        // 이펙트마다 시작 시간과 끝나는 시간을 계산해서 튜플 배열로 넘겨줌. 
        // withPrevious(이전 이펙트와 동시 실행)이라면 무시하고 진행함.
        public (float start, float end)[] GetTimes()
        {
            var times = new (float start, float end)[steps.Count];
            float start = 0f;
            float last = 0f;
            for (int i = 0; i < steps.Count; i++)
            {
                start = (steps[i].withPrevious ? start : last) + steps[i].delay;
                if (steps[i].GetProblem() != null) continue;
                times[i] = (start, start + steps[i].effect.Length);
                last = Mathf.Max(last, times[i].end);
            }
            return times;
        }

        public void RememberOrigin()
        {
            foreach (AbstractUIEffect effect in _effects)
            {
                if (effect.Target != null) effect.RememberOrigin();
            }
        }

        // 글자를 여러 번 바꿨을 수 있어서 뒤에서부터 되돌린다.
        public void Restore()
        {
            _motion.TryCancel();
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                if (_effects[i].Target != null) _effects[i].Restore();
            }
        }

        // 서서히 돌아갈 수 없는 것만 바로 되돌린다.
        public void RestoreInstant()
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                if (_effects[i].IsInstant) _effects[i].Restore();
            }
        } 
        
        // 연출을 시작하는 함수. onComplete에 함수 넣으면 끝났을 때 실행
        public void Play(Action onComplete = null)
        {
            Begin(false);
            Run(onComplete);
        }

        // 재생 중이던 연출을 멈추고, 지금 모습에서 이어서 재생한다.
        public void Continue(UISequence interrupted, Action onComplete = null)
        {
            // LitMotion 정지. 
            interrupted._motion.TryCancel();
            Begin(true);
            for (int i = interrupted._effects.Count - 1; i >= 0; i--)
            {
                AbstractUIEffect effect = interrupted._effects[i];
                if (_effects.Exists(effect.IsSame)) continue;
                effect.BeginReturn();
                _returning.Add(effect);
            }
            Run(onComplete);
        }

        private void Begin(bool fromCurrent)
        {
            _motion.TryCancel();
            _returning.Clear();
            for (int i = _effects.Count - 1; i >= 0; i--) _effects[i].Begin(fromCurrent && _effects[i].IsFirst);
        }

        private void Run(Action onComplete)
        {
            Evaluate(0f);
            if (Duration <= 0f)
            {
                onComplete?.Invoke();
                return;
            }

            // 게임이 느려지거나 멈춰도 제 속도로 재생한다.
            _motion = LMotion.Create(0f, Duration, Duration)
                .WithScheduler(MotionScheduler.UpdateIgnoreTimeScale)
                .WithOnComplete(onComplete)
                .Bind(this, static (time, sequence) => sequence.Evaluate(time));
        }

        // 재생하지 않고 time초일 때의 모습만 보여준다. 에디터 미리보기에 쓴다.
        public void Preview(float time)
        {
            Begin(false);
            Evaluate(time);
        }

        private void Evaluate(float time)
        {
            foreach (AbstractUIEffect effect in _effects) effect.Evaluate(time);

            float progress = time >= Duration ? 1f : EaseUtility.Evaluate(time / Duration, Ease.OutCubic);
            foreach (AbstractUIEffect effect in _returning) effect.Return(progress);
        }
    }
}
