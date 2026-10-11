using System;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Boss.Effects
{
    // SO stores configuration only. Every activation creates an independent runtime instance.
    public abstract class BossPhaseEffectSO : ScriptableObject
    {
        public abstract BossPhaseEffect CreateEffect(AbstractEnemy owner);
    }

    public abstract class BossPhaseEffect : IDisposable
    {
        public abstract void Enter();
        public virtual void Tick(float deltaTime) { }
        // Must be safe after a partially failed Enter and after repeated disposal.
        public abstract void Dispose();
    }
}
