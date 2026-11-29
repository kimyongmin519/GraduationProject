using GGMLib.EventSystem;
using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem.InteractObjs
{
    public class SceneLoadInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [Tooltip("Build Profiles에 등록된 씬의 이름 또는 전체 경로를 입력합니다.")]
        [SerializeField] private string scenePath;
        [SerializeField] private string interactText = "이동하기";

        public void Interact()
        {
            if (uiChannel == null || string.IsNullOrWhiteSpace(scenePath))
            {
                Debug.LogError("UI 이벤트 채널과 이동할 씬을 설정해 주세요.", this);
                return;
            }

            uiChannel.RaiseEvent(SceneLoadEvents.LoadScene.InitData(scenePath, cutCameraAfterLoad: true));
        }

        public string GetInteractText() => interactText;
        public Transform GetTransform() => transform;
    }
}
