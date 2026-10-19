using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.AnimationSystem
{
    public class AnimationTrailTrigger : MonoBehaviour, IModule
    {
        private ModuleOwner _owner;
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
        }
        
        public event Action OnTrailStart;
        public event Action OnTrailEnd;

        public void StartTrail() => OnTrailStart?.Invoke();
        public void StopTrail() => OnTrailEnd?.Invoke();
    }
}
