using System.Collections;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using TMPro;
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

        private Color _contentColor;
        private Coroutine _completeRoutine;

        private TutorialObjective _objective;
        private bool _isCompleted;
        
        private void Awake()
        {
            _contentColor = contentText.color;
        }

        public void Bind(TutorialObjective objective)
        {
            Unbind();

            _objective = objective;
            _objective.OnProgressChanged += HandleProgressChanged;
            
            RefreshProgress();

            _isCompleted = _objective.IsCompleted;
            SetCompletedVisual(_isCompleted);
        }

        private void HandleProgressChanged(TutorialObjective objective)
        {
            RefreshProgress();

            if (!_isCompleted && objective.IsCompleted)
            {
                _isCompleted = true;
                PlayCompleteEffect();
            }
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

        public void Unbind()
        {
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
    }
}