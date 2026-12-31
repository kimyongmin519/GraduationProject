using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EffectSystem
{
    public sealed class VoxelRiftPortal : RendererOpacityFade
    {
        private void OnEnable()
        {
            PlayOpening();
        }

        [ContextMenu("포탈 열기 재생")]
        public void PlayOpening()
        {
            SetOpacityImmediate(0f);
            FadeTo(1f);
        }
    }
}
