using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Managers
{
    public class CreateManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolManagerSO poolManager;

        private void Awake()
        {
            createChannel.AddListener<ShowPoolingEffect>(HandleShowPoolingEffect);
            createChannel.AddListener<ShowDisintegrateEffect>(HandleDisintegrateEffect);
        }

        private void OnDestroy()
        {
            createChannel.RemoveListener<ShowPoolingEffect>(HandleShowPoolingEffect);
            createChannel.RemoveListener<ShowDisintegrateEffect>(HandleDisintegrateEffect);
        }

        private void HandleDisintegrateEffect(ShowDisintegrateEffect evt)
        {
            PoolableVfx vfx = poolManager.Pop<PoolableVfx>(evt.ItemData);
            if (vfx.PlayableVfx is not DisintegrateVfx disintegrate)
            {
                Debug.LogError("사망 VFX 풀 프리팹에 DisintegrateVfx가 필요합니다.", vfx);
                poolManager.Push(vfx);
                return;
            }

            disintegrate.SetEffectData(evt.VisualTrm, evt.MeshRenderer);
            vfx.OnVfxEnd += HandleVfxEnd;
            vfx.PlayVfx(evt.Position, evt.Rotation);
        }

        private void HandleShowPoolingEffect(ShowPoolingEffect evt)
        {
            PoolableVfx vfx = poolManager.Pop<PoolableVfx>(evt.ItemData);
            vfx.OnVfxEnd += HandleVfxEnd;
            vfx.PlayVfx(evt.Position, evt.Rotation);
        }

        private void HandleVfxEnd(PoolableVfx vfx)
        {
            vfx.OnVfxEnd -= HandleVfxEnd;
            poolManager.Push(vfx);
        }
    }
}
