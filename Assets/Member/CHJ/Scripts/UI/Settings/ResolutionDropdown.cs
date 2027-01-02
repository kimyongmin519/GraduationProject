using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.CHJ.Scripts.UI.Settings
{
    // 펼친 목록의 그리는 순서와 처음 보이는 자리를 정하고, 여닫힘을 알린다.
    public class ResolutionDropdown : TMP_Dropdown
    {
        private GameObject _list;

        public event Action<bool> Toggled;

        // 부모 없이 복제하면 잠깐 최상위 캔버스가 되어 크기가 화면만큼 커진다.
        protected override GameObject CreateDropdownList(GameObject template) => _list = Instantiate(template, template.transform.parent);

        // 목록이 제자리에 놓인 뒤에 불린다.
        protected override GameObject CreateBlocker(Canvas rootCanvas)
        {
            // 원래 순서(30000)는 페이드와 로딩까지 덮는다. 바로 아래 숫자는 목록 밖의 클릭을 받는 판이 쓴다.
            _list.GetComponent<Canvas>().sortingOrder = rootCanvas.sortingOrder + 2;
            ScrollToValue();
            Toggled?.Invoke(true);
            return base.CreateBlocker(rootCanvas);
        }

        // 해상도가 많아도 지금 것이 보이게 한다. 줄이 반쯤 잘리지 않게 줄 단위로 옮긴다.
        private void ScrollToValue()
        {
            var scroll = _list.GetComponent<ScrollRect>();
            int visible = Mathf.RoundToInt(options.Count * scroll.viewport.rect.height / scroll.content.rect.height);
            int hidden = options.Count - visible;
            if (hidden > 0) scroll.verticalNormalizedPosition = 1f - Mathf.Clamp(value - visible / 2, 0, hidden) / (float)hidden;
        }

        // 목록이 접히기 시작할 때 불린다.
        protected override void DestroyBlocker(GameObject blocker)
        {
            base.DestroyBlocker(blocker);
            Toggled?.Invoke(false);
        }
    }
}
