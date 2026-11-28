using System;
using GGMLib.ModuleSystems;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    public class BossDodgeGuideTrigger : MonoBehaviour, IModule
    {
        public event Action OnGuideRequested;

        public void Initialize(ModuleOwner owner) { }

        private void DodgeGuideTrigger() => OnGuideRequested?.Invoke();
    }
}
