using System;
using Member.CHJ.Scripts.UI.Effects;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 끄는 동안 마우스를 따라오는 공용 아이콘
    public class DragIcon : MonoBehaviour
    {
        [SerializeField, Tooltip("집은 칸의 자리. 아이콘은 이 자식으로 둠")] private RectTransform home;
        [SerializeField] private Image icon;
        [SerializeField, Tooltip("끄는 동안 뒤의 칸과 버튼을 막음")] private Graphic blocker;

        [Header("연출")]
        [SerializeField, Tooltip("집거나, 놓을 자리에서 벗어날 때")] private UISequence grab;
        [SerializeField, Tooltip("놓을 자리에 올렸을 때")] private UISequence snap;
        [SerializeField, Tooltip("다른 곳에 놓아서 칸으로 돌아갈 때")] private UISequence back;

        private UISequence _current;

        public void Begin(Sprite sprite, Vector3 position)
        {
            Hide();
            gameObject.SetActive(true);
            blocker.raycastTarget = true;
            home.position = position;
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            _current = grab;
            grab.Play();
        }

        public void MoveTo(Vector2 position, bool canDrop)
        {
            icon.transform.position = position;
            UISequence next = canDrop ? snap : grab;
            if (next == _current) return;
            next.Continue(_current);
            _current = next;
        }

        public void Return(Action onComplete)
        {
            blocker.raycastTarget = false;
            back.Continue(_current, onComplete);
        }

        public void Hide()
        {
            if (!gameObject.activeSelf) return;
            grab.Restore();
            snap.Restore();
            back.Restore();
            gameObject.SetActive(false);
        }
    }
}
