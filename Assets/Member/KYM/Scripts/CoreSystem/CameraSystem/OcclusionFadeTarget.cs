using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.CameraSystem
{
    public class OcclusionFadeTarget : MonoBehaviour
    {
        [Header("아무것도 넣지않으면 Awake에서 자기 포함 하위 자식을 모두 감지해서 넣는다.")]
        [SerializeField] private Renderer[] targetRenderers;

        private static readonly int FadeHash =
            Shader.PropertyToID("_OcclusionFade");

        private MaterialPropertyBlock _pb;

        private void Awake()
        {
            if (targetRenderers.Length <= 0)
                targetRenderers = GetComponentsInChildren<Renderer>(true);
            
            _pb = new MaterialPropertyBlock();
            SetFade(1);
        }

        private void SetFade(float value)
        {
            value = Mathf.Clamp01(value);

            foreach (Renderer renderer in targetRenderers)
            {
                renderer.GetPropertyBlock(_pb);
                _pb.SetFloat(FadeHash, value);
                renderer.SetPropertyBlock(_pb);
            }
        }
    }
}