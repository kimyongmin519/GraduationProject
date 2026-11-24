using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.CoreSystem.EffectSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using Member.KYM.Scripts.Player;
using Member.KYM.Scripts.UI;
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
            createChannel.AddListener<ShowDamageText>(HandleShowDamageText);
        }

        private void OnDestroy()
        {
            createChannel.RemoveListener<ShowPoolingEffect>(HandleShowPoolingEffect);
            createChannel.RemoveListener<ShowDisintegrateEffect>(HandleDisintegrateEffect);
            createChannel.RemoveListener<ShowDamageText>(HandleShowDamageText);
        }

        private void HandleShowDamageText(ShowDamageText evt)
        {
            var itemData = evt.ItemData;
            Vector3 position = evt.Position;
            float damageAmount = evt.DamageAmount;
            bool isPlayer = evt.Attacker is PlayerController;
            FloatingDamageText text = poolManager.Pop<FloatingDamageText>(itemData);
            text.OnDisplayEnd += HandleDamageTextEnd;
            text.Play(position, damageAmount, isPlayer);
        }

        private void HandleDamageTextEnd(FloatingDamageText text)
        {
            text.OnDisplayEnd -= HandleDamageTextEnd;
            poolManager.Push(text);
        }

        private void HandleDisintegrateEffect(ShowDisintegrateEffect evt)
        {
            var itemData = evt.ItemData;
            Vector3 position = evt.Position;
            Quaternion rotation = evt.Rotation;
            Transform visual = evt.VisualTrm;
            SkinnedMeshRenderer meshRenderer = evt.MeshRenderer;
            PoolableVfx vfx = poolManager.Pop<PoolableVfx>(itemData);
            if (vfx.PlayableVfx is not DisintegrateVfx disintegrate)
            {
                Debug.LogError("사망 VFX 풀 프리팹에 DisintegrateVfx가 필요합니다.", vfx);
                poolManager.Push(vfx);
                return;
            }

            disintegrate.SetEffectData(visual, meshRenderer);
            vfx.OnVfxEnd += HandleVfxEnd;
            vfx.PlayVfx(position, rotation);
        }

        private void HandleShowPoolingEffect(ShowPoolingEffect evt)
        {
            var itemData = evt.ItemData;
            Vector3 position = evt.Position;
            Quaternion rotation = evt.Rotation;
            float scale = evt.Scale;
            PoolableVfx vfx = poolManager.Pop<PoolableVfx>(itemData);
            vfx.transform.localScale = Vector3.one * scale;
            vfx.OnVfxEnd += HandleVfxEnd;
            vfx.PlayVfx(position, rotation);
        }

        private void HandleVfxEnd(PoolableVfx vfx)
        {
            vfx.OnVfxEnd -= HandleVfxEnd;
            poolManager.Push(vfx);
        }
    }
}
