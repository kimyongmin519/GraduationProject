using UnityEngine;

namespace Member.KYM.Scripts.UI
{
    public class TitleFlameOutlineFollow : MonoBehaviour
    {
        [SerializeField] private RectTransform textTransform;

        private Transform _transform;

        private void Awake() => _transform = transform;
        private void OnEnable() => LateUpdate();
        private void LateUpdate() => _transform.localScale = textTransform.localScale;
    }
}
