using Member.KYM.Scripts.CoreSystem.EnvironmentSystem.InteractObjs;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Member.KYM.Tests
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavMeshLinkDebug : MonoBehaviour
    {
        private NavMeshAgent _agent;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            if (!_agent.isOnOffMeshLink) return;
        
            OffMeshLinkData linkData = _agent.currentOffMeshLinkData;
            if (linkData.owner is not NavMeshLink link) return;
        
            Ladder ladder = link.GetComponentInParent<Ladder>();
            if (ladder == null) return;
        
            bool climbUp = linkData.endPos.y > linkData.startPos.y;
        
            Transform enterPoint = climbUp ? ladder.BottomEnterPoint : ladder.TopEnterPoint;
            Transform exitPoint = climbUp ? ladder.TopExitPoint : ladder.BottomExitPoint;
        
            Debug.Log($"{ladder.name} / 진입: {enterPoint.name} / 이탈: {exitPoint.name}", this);
            enabled = false;
        }
    }
}
