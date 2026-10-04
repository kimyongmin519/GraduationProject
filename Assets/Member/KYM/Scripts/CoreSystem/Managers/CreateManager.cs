using System;
using CoreSystem.EffectSystem;
using CoreSystem.Events;
using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;

namespace CoreSystem.Managers
{
    public class CreateManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolManagerSO poolManager;

        private void Awake()
        {
            createChannel.AddListener<ShowPoolingEffect>(HandleShowPoolingEffect);
        }

        private void OnDestroy()
        {
            createChannel.RemoveListener<ShowPoolingEffect>(HandleShowPoolingEffect);
        }

        private void HandleShowPoolingEffect(ShowPoolingEffect evt)
        {
            PoolableVfx vfx = poolManager.Pop<PoolableVfx>(evt.ItemData);
            vfx.PlayVfx(evt.Position, evt.Rotation);
            vfx.OnVfxEnd += HandleVfxEnd;
        }

        private void HandleVfxEnd(PoolableVfx vfx)
        {
            vfx.OnVfxEnd -= HandleVfxEnd;
            poolManager.Push(vfx);
        }
    }
}