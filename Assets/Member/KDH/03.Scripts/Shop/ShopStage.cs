using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.Shop
{
    public class ShopStage : MonoBehaviour
    {
        public GameObject shopCamera;
        public Color darkColor = new Color(0.02f, 0.02f, 0.03f);
        public float sunPower = 0.05f;
        public float ambientPower = 0.15f;

        private Light sun;
        private float sunIntensity;
        private float ambientIntensity;
        private Material skybox;
        private Renderer[] playerRenderers;

        private void Awake()
        {
            if (shopCamera != null)
                shopCamera.SetActive(false);
        }

        public void Show()
        {
            shopCamera.SetActive(true);

            sun = RenderSettings.sun;
            if (sun != null)
            {
                sunIntensity = sun.intensity;
                sun.intensity = sunPower;
            }

            ambientIntensity = RenderSettings.ambientIntensity;
            RenderSettings.ambientIntensity = ambientPower;

            skybox = RenderSettings.skybox;
            RenderSettings.skybox = null;
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = darkColor;

            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
                playerRenderers = player.GetComponentsInChildren<Renderer>();
            SetPlayerVisible(false);
        }

        public void Hide()
        {
            shopCamera.SetActive(false);

            if (sun != null)
                sun.intensity = sunIntensity;

            RenderSettings.ambientIntensity = ambientIntensity;
            RenderSettings.skybox = skybox;
            Camera.main.clearFlags = CameraClearFlags.Skybox;

            SetPlayerVisible(true);
        }

        private void SetPlayerVisible(bool visible)
        {
            if (playerRenderers == null)
                return;

            for (int i = 0; i < playerRenderers.Length; i++)
                playerRenderers[i].enabled = visible;
        }
    }
}
