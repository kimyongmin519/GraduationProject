using GGMLib.CoreLibrary;
using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CoreSystem.Events;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.Feedback
{
    public class HitVfxFeedback : AbstractFeedback
    {
        [SerializeField] private Agent agent;
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolItemSO[] vfxItems;

        public override void CreateFeedback()
        {
            ActionDataModule data = agent.ActionData;
            // HitNormal은 피해 대상에서 공격자를 향하는 수평 방향이다.
            Quaternion rotation = data.HitNormal.sqrMagnitude > 0f
                ? Quaternion.LookRotation(data.HitNormal)
                : Quaternion.identity;

            foreach (PoolItemSO item in vfxItems)
            {
                createChannel.RaiseEvent(CreateEvents.ShowPoolingEffect.InitData(
                    item, data.HitPoint, rotation));
            }
        }
    }
}
