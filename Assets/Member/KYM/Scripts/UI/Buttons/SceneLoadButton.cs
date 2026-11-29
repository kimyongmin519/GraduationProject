using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.UI.Buttons
{
    public class SceneLoadButton : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [Tooltip("Build Profiles에 등록된 씬의 이름 또는 전체 경로를 입력합니다.")]
        [SerializeField] private string scenePath;

        public void LoadScene()
        {
            if (uiChannel == null || string.IsNullOrWhiteSpace(scenePath))
            {
                Debug.LogError("UI 이벤트 채널과 이동할 씬을 설정해 주세요.", this);
                return;
            }

            uiChannel.RaiseEvent(SceneLoadEvents.LoadScene.InitData(scenePath, cutCameraAfterLoad: true));
        }
    }
}
