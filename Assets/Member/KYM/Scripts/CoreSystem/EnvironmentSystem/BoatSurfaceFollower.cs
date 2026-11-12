using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    public class BoatSurfaceFollower : MonoBehaviour
    {
        [SerializeField] private Material waterMaterial;
        [SerializeField] private Transform waterSurface;
        [SerializeField] private float waterlineOffset;
        
        private static readonly int WaveHeight = Shader.PropertyToID("_WaveHeight");
        private static readonly int WaveSpeed = Shader.PropertyToID("_WaveSpeed");
        private static readonly int WaveScale = Shader.PropertyToID("_WaveScale");

        private void LateUpdate()
        {
            Vector3 position = transform.position;
            position.y = SampleSurfaceY(position, Time.time) + waterlineOffset;
            transform.position = position;
        }

        private float SampleSurfaceY(Vector3 worldPosition, float time)
        {
            float phase = time * waterMaterial.GetFloat(WaveSpeed);
            float scale = waterMaterial.GetFloat(WaveScale);
            float height = waterMaterial.GetFloat(WaveHeight);

            float localWave = Mathf.Sin(
                (worldPosition.x + worldPosition.z * 0.73f) * scale + phase);

            float swell = Mathf.Sin(phase * 0.57f);

            return waterSurface.position.y + height * (0.35f * localWave + 0.65f * swell);
        }
    }
}