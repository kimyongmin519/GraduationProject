using System.Collections;
using GGMLib.EventSystem;
using Member.CHJ.Scripts.UI.Alert;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Managers;
using Member.KYM.Scripts.CoreSystem.TimelineSystem;
using Member.PJM.Scripts.UI;
using Member.PJM.Scripts.UI.Indicators;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    public class SceneRegionIndicatorManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO dataChannel;
        [SerializeField] private TimelineManager timeline;
        [SerializeField] private string areaName;
        [SerializeField, Min(0f)] private float delay = 2f;

        private bool _loadReady;

        protected void OnEnable() => dataChannel.AddListener<SaveRestoreCompletedEvent>(HandleRestoreCompleted);

        private void HandleRestoreCompleted(SaveRestoreCompletedEvent evt) => _loadReady = true;

        private bool CanShowIndicator => _loadReady && (timeline == null || !timeline.IsPlaying)
            && (SceneLoadManager.Instance == null || !SceneLoadManager.Instance.IsLoading);

        protected IEnumerator Start()
        {
            // 모든 Start에서 시작되는 인트로와 저장 복원을 먼저 기다린다.
            yield return null;
            float elapsed = 0f;
            while (!CanShowIndicator || elapsed < delay)
            {
                if (CanShowIndicator) elapsed += Time.unscaledDeltaTime;
                else elapsed = 0f;
                yield return null;
            }
            IndicatorEvents.RegionFound(areaName);
            AlertEvents.Show(AlertType.RegionFound, areaName);
        }

        protected void OnDisable()
        {
            dataChannel.RemoveListener<SaveRestoreCompletedEvent>(HandleRestoreCompleted);
            StopAllCoroutines();
        }
    }
}
