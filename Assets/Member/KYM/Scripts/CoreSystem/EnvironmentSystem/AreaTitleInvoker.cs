using System;
using Member.PJM.Scripts.UI;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    public class AreaTitleInvoker : MonoBehaviour
    {
        [SerializeField] private float delay;
        [SerializeField] private string areaName;
        private async void Start()
        {
            await Awaitable.WaitForSecondsAsync(delay);
            IndicatorEvents.RegionFound(areaName);
        }
    }
}