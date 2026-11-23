using System;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KYM.Scripts.Agents
{
    public class AgentEventTrigger : MonoBehaviour
    {
        [SerializeField] private UnityEvent[] events;


        public void InvokeEvent(int arrIndex) => events[arrIndex].Invoke();
    }
}