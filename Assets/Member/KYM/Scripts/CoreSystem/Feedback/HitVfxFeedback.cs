using GGMLib.CoreLibrary;
using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using Member.KYM.Scripts.CoreSystem.Events;
using Member.KYM.Scripts.CoreSystem.Events.CameraEvents;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Feedback
{
    public class HitVfxFeedback : AbstractFeedback
    {
        [SerializeField] private Agent agent;
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolItemSO[] vfxItems;
        
        private float _minScale = 0.9f; //일단 하드코딩으로 두고 후에 수정.
        private float _maxScale = 1.1f;

        public override void CreateFeedback()
        {
            ActionDataModule data = agent.ActionData;
            // HitNormal은 피해 대상에서 공격자를 향하는 수평 방향이다.
            Quaternion rotation = data.HitNormal.sqrMagnitude > 0f
                ? Quaternion.LookRotation(data.HitNormal)
                : Quaternion.identity;

            float randScale = Random.Range(_minScale, _maxScale);
            
            foreach (PoolItemSO item in vfxItems)
            {
                createChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                    item, data.HitPoint, rotation, randScale));
            }
        }
    }
}
