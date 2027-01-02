using System;
using Member.KYM.Scripts.CombatSystem.TutorialSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

namespace Member.CHJ.Scripts.UI.Tutorial
{
    // 단계 하나에서 가르칠 행동
    [Serializable]
    public class TutorialLesson
    {
        [field: SerializeField] public TutorialStepDataSO Step { get; private set; }
        [field: SerializeField] public string Title { get; private set; }
        [field: SerializeField, Tooltip("비우면 큰 창 없이 안내판에만 나온다")] public VideoClip Clip { get; private set; }

        [field: Header("조작")]
        [field: SerializeField] public TutorialKey[] Keys { get; private set; }
        [field: SerializeField, Tooltip("키를 함께 누르면 켠다. 사이에 +가 나온다")] public bool IsCombo { get; private set; }
        [field: SerializeField, Tooltip("키 옆에 적는 조작 방법")] public string Action { get; private set; }

        [field: Header("설명")]
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField, Tooltip("아래에 작게 적는 말")] public string Tip { get; private set; }
    }

    [Serializable]
    public class TutorialKey
    {
        [field: SerializeField] public string Label { get; private set; }
        [field: SerializeField, Tooltip("안내판에서 이것을 누르면 키가 금색이 된다")] public InputAction Input { get; private set; }
        [SerializeField, Tooltip("영상에서 눌려 있는 시간(초). X부터 Y까지")] private Vector2[] presses;

        public bool IsPressedAt(double time)
        {
            foreach (Vector2 press in presses)
                if (time >= press.x && time < press.y) return true;
            return false;
        }
    }
}
