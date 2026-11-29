using System.Collections;
using Member.KYM.Scripts.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Member.KDH._03.Scripts.Shop
{
    public class ShopStage : MonoBehaviour
    {
        public GameObject shopCamera;
        public Color darkColor = new Color(0.02f, 0.02f, 0.03f);
        public float sunPower = 0.05f;
        public float ambientPower = 0.15f;
        public float fogStart = 3f;
        public float fogEnd = 10f;

        private Light sun;
        private float sunIntensity;
        private float ambientIntensity;
        private bool fog;
        private FogMode fogMode;
        private Color fogColor;
        private float oldFogStart;
        private float oldFogEnd;
        private Renderer[] playerRenderers;
        private CinemachineBrain brain;
        private bool lensOverride;
        private CinemachineBlendDefinition oldBlend;
        private bool isCutting;
        private bool isShown;

        private void Awake()
        {
            if (shopCamera != null)
                shopCamera.SetActive(false);
        }

        public void Show()
        {
            if (isShown)
                return;

            isShown = true;
            brain = Camera.main.GetComponent<CinemachineBrain>();
            CutCamera();
            shopCamera.SetActive(true);

            sun = RenderSettings.sun;
            if (sun != null)
            {
                sunIntensity = sun.intensity;
                sun.intensity = sunPower;
            }

            ambientIntensity = RenderSettings.ambientIntensity;
            RenderSettings.ambientIntensity = ambientPower;

            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = darkColor;
            lensOverride = brain.LensModeOverride.Enabled;
            brain.LensModeOverride.Enabled = true;

            fog = RenderSettings.fog;
            fogMode = RenderSettings.fogMode;
            fogColor = RenderSettings.fogColor;
            oldFogStart = RenderSettings.fogStartDistance;
            oldFogEnd = RenderSettings.fogEndDistance;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = darkColor;
            RenderSettings.fogStartDistance = fogStart;
            RenderSettings.fogEndDistance = fogEnd;

            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
                playerRenderers = player.GetComponentsInChildren<Renderer>();
            SetPlayerVisible(false);
        }

        public void Hide()
        {
            if (!isShown)
                return;

            isShown = false;
            CutCamera();
            shopCamera.SetActive(false);

            if (sun != null)
                sun.intensity = sunIntensity;

            RenderSettings.ambientIntensity = ambientIntensity;
            Camera.main.clearFlags = CameraClearFlags.Skybox;
            brain.LensModeOverride.Enabled = lensOverride;
            Camera.main.usePhysicalProperties = false;

            RenderSettings.fog = fog;
            RenderSettings.fogMode = fogMode;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogStartDistance = oldFogStart;
            RenderSettings.fogEndDistance = oldFogEnd;

            SetPlayerVisible(true);
        }

        private void CutCamera()
        {
            if (isCutting)
                return;

            isCutting = true;
            oldBlend = brain.DefaultBlend;
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            StartCoroutine(RestoreBlend());
        }

        private IEnumerator RestoreBlend()
        {
            yield return null;
            yield return null;
            brain.DefaultBlend = oldBlend;
            isCutting = false;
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
