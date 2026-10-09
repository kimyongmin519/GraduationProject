using UnityEngine;

namespace Member.KYM.Scripts.Agents.FSM
{
    [CreateAssetMenu(fileName = "State list data", menuName = "KymSO/Agent/State list", order = 21)]
    public class StateListSO : ScriptableObject
    {
        [HideInInspector] public string generatePath;
        public string enumName;
        public StateSO[] states;
    }
}