using System.Collections;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using TMPro;
using System;
using UnityEngine;

namespace Member.KYM.Scripts.UI.TutorialUI
{
    public class TutorialObjectiveUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text contentText;
        [SerializeField] private GameObject checkmark;
        [SerializeField] private RectTransform lineRoot;
        [SerializeField] private Color completedColor = Color.gray;
        [SerializeField, Min(0.01f)] private float completeDuration = 0.3f;
        [Header("카운트 증가 연출")]
        [SerializeField, Min(1f)] private float countScaleMultiplier = 1.04f;
        [SerializeField, Min(0.01f)] private float countScaleDuration = 0.2f;

        private Color _contentColor;
        private Coroutine _completeRoutine;
        private Coroutine _countScaleRoutine;
        private Vector3 _initialScale;
        private int _previousCount;

        private TutorialObjective _objective;
        private bool _isCompleted;

        public event Action OnCountIncreased;
        public event Action OnCompleted;
        
        private void Awake()
        {
            _contentColor = contentText.color;
            _initialScale = transform.localScale;
        }

        public void Bind(TutorialObjective objective)
        {
            Unbind();

            _objective = objective;
            _objective.OnProgressChanged += HandleProgressChanged;
            _previousCount = objective.CurrentCount;
            
            RefreshProgress();

            _isCompleted = _objective.IsCompleted;
            SetCompletedVisual(_isCompleted);
        }

        private void HandleProgressChanged(TutorialObjective objective)
        {
            RefreshProgress();
            bool countIncreased = objective.CurrentCount > _previousCount;
            if (countIncreased)
            {
                StopCountScale();
                _countScaleRoutine = StartCoroutine(AnimateCountScale());
            }
            _previousCount = objective.CurrentCount;

            if (!_isCompleted && objective.IsCompleted)
            {
                _isCompleted = true;
                PlayCompleteEffect();
                OnCompleted?.Invoke();
            }
            else if (countIncreased && !objective.IsCompleted)
                OnCountIncreased?.Invoke();
        }

        private void RefreshProgress()
        {
            contentText.text =
                $"{_objective.ObjectiveData.ContentStr} " +
                $"({_objective.CurrentCount}/{_objective.ObjectiveData.TargetCount})";
        }

        private void SetCompletedVisual(bool completed)
        {
            checkmark.SetActive(completed);
            SetLineProgress(completed ? 1f : 0f);

            contentText.color = completed ? completedColor : _contentColor;
        }

        private void SetLineProgress(float progress)
        {
            Vector3 scale = lineRoot.localScale;
            scale.x = progress;
            lineRoot.localScale = scale;
        }

        private void PlayCompleteEffect()
        {
            checkmark.SetActive(true);
            _completeRoutine = StartCoroutine(AnimateCompletion());
        }

        private IEnumerator AnimateCompletion()
        {
            float elapsed = 0f;

            while (elapsed < completeDuration)
            {
                elapsed += Time.unscaledDeltaTime;

                float progress = Mathf.Clamp01(elapsed / completeDuration);
                float eased = Mathf.SmoothStep(0f, 1f, progress);

                SetLineProgress(eased);
                contentText.color = Color.Lerp(_contentColor, completedColor, eased);

                yield return null;
            }

            SetCompletedVisual(true);
            _completeRoutine = null;
        }

        private IEnumerator AnimateCountScale()
        {
            float elapsed = 0f;
            while (elapsed < countScaleDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / countScaleDuration);
                float scale = 1f + (countScaleMultiplier - 1f) * Mathf.Sin(progress * Mathf.PI);
                transform.localScale = _initialScale * scale;
                yield return null;
            }

            transform.localScale = _initialScale;
            _countScaleRoutine = null;
        }

        private void StopCountScale()
        {
            if (_countScaleRoutine != null)
            {
                StopCoroutine(_countScaleRoutine);
                _countScaleRoutine = null;
            }
            transform.localScale = _initialScale;
        }

        public void Unbind()
        {
            StopCountScale();
            if (_completeRoutine != null)
            {
                StopCoroutine(_completeRoutine);
                _completeRoutine = null;
            }
            
            if (_objective == null) return;

            _objective.OnProgressChanged -= HandleProgressChanged;
            _objective = null;
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void OnDisable()
        {
            StopCountScale();
        }
    }
}
