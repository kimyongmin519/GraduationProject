using GGMLib.EventSystem;
using GGMLib.SoundSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.KYM.Scripts.UI.Buttons
{
    [DisallowMultipleComponent]
    public class UIHoverSound : MonoBehaviour, IPointerEnterHandler
    {
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO hoverSound;
        private Selectable _selectable;

        private void Awake() => _selectable = GetComponent<Selectable>();

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_selectable != null && !_selectable.IsInteractable()) return;
            if (soundChannel != null && hoverSound != null)
                soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(Vector3.zero, hoverSound));
        }
    }
}
