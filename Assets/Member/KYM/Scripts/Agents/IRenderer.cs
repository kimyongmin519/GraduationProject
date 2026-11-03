using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public interface IRenderer
    {
        Animator Animator { get; }
        void PlayClip(int clipHash, float crossFadeDuration = 0.2f, float normalizedTime = 1f, int layerIndex = 0);
    }
}