using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Member.KDH._03.Scripts.Shop
{
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public event Action OnHoldComplete;

        public Image fillImage;
        public float holdTime = 0.8f;

        private bool isHolding;
        private float timer;

        private void OnDisable()
        {
            ResetHold();
        }

        private void Update()
        {
            if (!isHolding)
                return;

            timer += Time.unscaledDeltaTime;
            fillImage.fillAmount = timer / holdTime;

            if (timer >= holdTime)
            {
                ResetHold();
                OnHoldComplete?.Invoke();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isHolding = true;
            timer = 0f;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetHold();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ResetHold();
        }

        private void ResetHold()
        {
            isHolding = false;
            timer = 0f;
            fillImage.fillAmount = 0f;
        }
    }
}
