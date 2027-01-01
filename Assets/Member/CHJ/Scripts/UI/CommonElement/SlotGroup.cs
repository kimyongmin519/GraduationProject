using System;
using System.Collections.Generic;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 슬롯을 필요한 만큼 만들고 재사용한다.
    public class SlotGroup : MonoBehaviour
    {
        [SerializeField] private Slot prefab;
        [SerializeField, Tooltip("비어 있어도 보여줄 칸 수")] private int minCount;

        private readonly List<Slot> _slots = new();

        public event Action<int> Clicked;
        public event Action<int> RightClicked;
        public event Action<int> DragStarted;
        public event Action<Vector2> Dragged; // 화면 위치
        public event Action<Vector2> DragEnded;

        public Slot this[int index] => _slots[index];

        public void SetCount(int count)
        {
            int visible = Mathf.Max(count, minCount);
            while (_slots.Count < visible) Add();
            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].gameObject.SetActive(i < visible);
                if (i >= count) _slots[i].Clear();
            }
        }

        private void Add()
        {
            int index = _slots.Count;
            Slot slot = Instantiate(prefab, transform);
            slot.Clicked += () => Clicked?.Invoke(index);
            slot.RightClicked += () => RightClicked?.Invoke(index);
            slot.DragStarted += () => DragStarted?.Invoke(index);
            slot.Dragged += position => Dragged?.Invoke(position);
            slot.DragEnded += position => DragEnded?.Invoke(position);
            _slots.Add(slot);
        }
    }
}
