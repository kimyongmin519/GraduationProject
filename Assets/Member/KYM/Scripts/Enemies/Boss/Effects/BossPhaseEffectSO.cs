using System;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Boss.Effects
{
    public abstract class BossPhaseEffectSO : ScriptableObject
    {
        //public abstract BossPhaseEffect CreateEffect(AbstractEnemy owner);
    }

    public abstract class BossPhaseEffect : IDisposable
    {
        /*public abstract void Enter();
        public virtual void Tick(float deltaTime) { }
        */
        public abstract void Dispose();
    }
}
