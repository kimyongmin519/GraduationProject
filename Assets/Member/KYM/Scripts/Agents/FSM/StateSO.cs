using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Agents.FSM
{
    [CreateAssetMenu(fileName = "State data", menuName = "KymSO/Agent/StateData", order = 10)]
    public class StateSO : ScriptableObject
    {
        public string stateName;
        public string className;
        public int assetIndex;
        public AnimParamSO stateParam;
    }
}