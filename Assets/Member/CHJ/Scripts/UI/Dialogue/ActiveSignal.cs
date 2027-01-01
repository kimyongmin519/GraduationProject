using System;
using UnityEngine;

namespace Member.CHJ.Scripts.UI.Dialogue
{
    // 다른 코드가 이 오브젝트를 켜고 끄는 것을 알려준다.
    public class ActiveSignal : MonoBehaviour
    {
        public event Action<bool> Changed;

        private void OnEnable() => Changed?.Invoke(true);
        private void OnDisable() => Changed?.Invoke(false);
    }
}
