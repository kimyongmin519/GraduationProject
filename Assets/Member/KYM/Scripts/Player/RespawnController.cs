using System.Collections;
using GGMLib.EventSystem;
using Member.CHJ.Scripts.UI.Alert;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Managers;
using Member.PJM.Scripts.UI;
using Member.PJM.Scripts.UI.Indicators;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.Player
{
    public class RespawnController : MonoBehaviour
    {
        [SerializeField] private PlayerRespawnModule respawnModule;
        [UnityEngine.Serialization.FormerlySerializedAs("sceneLoadChannel")]
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField, Min(0f)] private float gameOverDuration = 2f;

        private void Start()
        {
            // DataManager가 저장을 복원한 뒤, 게임 시작 시 현재 씬의 체크포인트를 적용한다.
            if (SceneLoadManager.Instance is { IsLoading: true, HasSceneReadyCallback: true }) return;
            if (respawnModule.LastCheckpointScenePath == respawnModule.gameObject.scene.path)
                respawnModule.MoveToRespawnPoint();
        }

        private void OnEnable()
        {
            respawnModule.OnDeathAnimationEnded += HandleDeathAnimationEnded;
        }

        private void OnDisable()
        {
            respawnModule.OnDeathAnimationEnded -= HandleDeathAnimationEnded;
        }

        private void HandleDeathAnimationEnded()
        {
            StartCoroutine(ShowGameOver());
        }

        private IEnumerator ShowGameOver()
        {
            IndicatorEvents.YouDied();
            AlertEvents.Show(AlertType.YouDied);
            yield return new WaitForSecondsRealtime(gameOverDuration);

            string scenePath = respawnModule.LastCheckpointScenePath ?? respawnModule.gameObject.scene.path;
            uiChannel.RaiseEvent(SceneLoadEvents.LoadScene.InitData(
                scenePath, MovePlayerToRespawnPoint, cutCameraAfterLoad: true));
        }

        private static void MovePlayerToRespawnPoint(Scene scene)
        {
            var respawnModules = FindObjectsByType<PlayerRespawnModule>();
            foreach (PlayerRespawnModule module in respawnModules)
            {
                if (module.gameObject.scene != scene) continue;

                module.MoveToRespawnPoint();
                return;
            }

            Debug.LogError($"부활할 플레이어를 찾을 수 없습니다. {scene.path}");
        }
    }
}
