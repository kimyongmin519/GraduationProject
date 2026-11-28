using System;

namespace Member.KYM.Scripts.CoreSystem.EffectSystem
{
    public interface ITransparencyFade
    {
        float Opacity { get; }
        void SetOpacityImmediate(float opacity);
        void FadeTo(float opacity, Action onComplete = null);
        void FadeTo(float opacity, float duration, Action onComplete = null);
    }
}
