using Member.KYM.Scripts.CoreSystem.EffectSystem;

namespace Member.KYM.Scripts.CombatSystem.CombatFields
{
    public class CombatBarrier : RendererOpacityFade
    {
        protected override float InitialOpacity => InitialActive ? 1f : 0f;

        public void Fade(bool visible, float duration)
        {
            if (!gameObject.activeSelf)
                SetOpacityImmediate(0f);

            if (visible)
                gameObject.SetActive(true);

            FadeTo(visible ? 1f : 0f, duration, () =>
            {
                if (!visible) gameObject.SetActive(false);
            });
        }

        public void Restore(float duration)
        {
            Initialize();
            Fade(InitialActive, duration);
        }
    }
}
