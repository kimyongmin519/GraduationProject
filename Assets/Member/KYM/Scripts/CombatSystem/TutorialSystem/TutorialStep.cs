using System;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public abstract class TutorialStep : MonoBehaviour
    {
        
        
        public event Action OnCompleted;

        public abstract void Begin();
        public abstract void End();

        protected void Complete()
        {
            OnCompleted?.Invoke();
        }
    }
}