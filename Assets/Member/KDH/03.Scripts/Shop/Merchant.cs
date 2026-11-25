using System;
using Member.KDH._03.Scripts.Interaction;
using UnityEngine;

namespace Member.KDH._03.Scripts.Shop
{
    public class Merchant : MonoBehaviour, IInteractable
    {
        public static event Action<Merchant> OnShopOpened;

        public ShopDataSO shop;
        public ShopStage stage;

        public void Interact()
        {
            OnShopOpened?.Invoke(this);
        }

        public string GetInteractText()
        {
            return "상점 열기";
        }

        public Transform GetTransform()
        {
            return transform;
        }
    }
}
