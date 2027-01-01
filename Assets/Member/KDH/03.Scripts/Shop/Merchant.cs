using System;
using Member.KDH._03.Scripts.NpcTalk;
using UnityEngine;

namespace Member.KDH._03.Scripts.Shop
{
    public class Merchant : MonoBehaviour
    {
        public static event Action<Merchant> OnShopOpened;

        public ShopDataSO shop;
        public ShopStage stage;
        public TalkNpc talkNpc;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            OnShopOpened = null;
        }

        private void OnEnable()
        {
            talkNpc.OnChoice += Choose;
        }

        private void OnDisable()
        {
            talkNpc.OnChoice -= Choose;
        }

        private void Choose(int index)
        {
            if (index != 0)
                return;

            talkNpc.talkCamera.SetActive(true);
            OnShopOpened?.Invoke(this);
        }
    }
}
