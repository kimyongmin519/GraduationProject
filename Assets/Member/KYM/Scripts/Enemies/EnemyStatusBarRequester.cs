using System;
using Member.KYM.Scripts.Agents;
using GGMLib.ObjectPool.Runtime;
using Member.KYM.Scripts.UI;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemyStatusBarRequester : MonoBehaviour
    {
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO barItem;
        [SerializeField] private float heightOffset = 2.3f; //자동측정 실패시 사용할 값

        private void Start()
        {
            Agent agent = GetComponent<Agent>();

            float offset = heightOffset;
            if (TryGetComponent(out CapsuleCollider cc))
            {
                offset = cc.center.y + cc.height * 0.5f + 0.4f;
            }

            WorldStatusBar bar = poolManager.Pop<WorldStatusBar>(barItem);
            if (bar != null)
                bar.Bind(agent, offset);
        }
    }
}