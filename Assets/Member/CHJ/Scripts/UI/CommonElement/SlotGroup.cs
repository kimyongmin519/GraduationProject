using System;
using System.Collections.Generic;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.CommonElement
{
    // 슬롯을 필요한 만큼 만들고 재사용한다.
    public class SlotGroup : MonoBehaviour
    {
        [SerializeField] private Slot prefab;

        private readonly List<Slot> _slots = new();

        public event Action<int> Clicked;
        public event Action<int> Hovered;

        public Slot this[int index] => _slots[index];

        public void SetCount(int count)
        {
            while (_slots.Count < count) Add();
            for (int i = 0; i < _slots.Count; i++)
                _slots[i].gameObject.SetActive(i < count);
        }

        private void Add()
        {
            int index = _slots.Count;
            Slot slot = Instantiate(prefab, transform);
            slot.Clicked += () => Clicked?.Invoke(index);
            slot.Hovered += () => Hovered?.Invoke(index);
            _slots.Add(slot);
        }
    }
}
