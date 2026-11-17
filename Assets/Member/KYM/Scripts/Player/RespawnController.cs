using System.Collections;
using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.PJM.Scripts.UI;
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
            yield return new WaitForSecondsRealtime(gameOverDuration);

            string scenePath = respawnModule.LastCheckpointScenePath ?? respawnModule.gameObject.scene.path;
            uiChannel.RaiseEvent(new SceneLoadRequestEvent(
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
