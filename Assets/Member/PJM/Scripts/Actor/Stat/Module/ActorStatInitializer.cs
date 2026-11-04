using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat.Module
{
    public class ActorStatInitializer : MonoBehaviour
    {
        [SerializeField] private ActorSubStatSO targetStatDefinition;
        
        private void Start()
        {
            TryGetComponent<ActorStatModule>(out var statModule);
            statModule.TryGetSubStat(targetStatDefinition, out var target);
            target.ResetForSpawn(target.MaxValue);
        }
    }
}