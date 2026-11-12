using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    public class WaterRippleSurface : MonoBehaviour
    {
        private const int RippleCapacity = 16;

        private static readonly int RippleDataHash =
            Shader.PropertyToID("_RippleData");

        private static readonly int RippleCountHash =
            Shader.PropertyToID("_RippleCount");

        [SerializeField] private Renderer waterRenderer;

        private readonly Vector4[] _ripples = new Vector4[RippleCapacity];

        private MaterialPropertyBlock _propertyBlock;
        private int _nextIndex;
        private int _count;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();

            waterRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(RippleCountHash, 0f);
            waterRenderer.SetPropertyBlock(_propertyBlock);
        }

        public void AddRipple(Vector3 position)
        {
            _ripples[_nextIndex] = new Vector4(position.x, position.y, position.z, Time.time);

            _nextIndex = (_nextIndex + 1) % RippleCapacity;
            _count = Mathf.Min(_count + 1, RippleCapacity);

            waterRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetVectorArray(RippleDataHash, _ripples);
            _propertyBlock.SetFloat(RippleCountHash, _count);
            waterRenderer.SetPropertyBlock(_propertyBlock);
        }
    }
}