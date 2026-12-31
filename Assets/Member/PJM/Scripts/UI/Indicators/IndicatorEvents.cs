using System;

namespace Member.PJM.Scripts.UI.Indicators
{
    public enum IndicatorType
    {
        EnemyFelled,
        GreatEnemyFelled,
        RegionFound,
        BonfireLit,
        YouDied
    }

    public readonly struct IndicatorRequest
    {
        public IndicatorType Type { get; }
        public string OverrideText { get; }

        public IndicatorRequest(IndicatorType type, string overrideText = null)
        {
            Type = type;
            OverrideText = overrideText;
        }
    }

    public static class IndicatorEvents
    {
        public static event Action<IndicatorRequest> OnRequest;

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            OnRequest = null;
        }

        public static void Show(IndicatorType type, string overrideText = null)
        {
            OnRequest?.Invoke(new IndicatorRequest(type, overrideText));
        }

        public static void EnemyFelled() => Show(IndicatorType.EnemyFelled);

        public static void GreatEnemyFelled() => Show(IndicatorType.GreatEnemyFelled);

        public static void RegionFound(string regionName) => Show(IndicatorType.RegionFound, regionName);

        public static void BonfireLit() => Show(IndicatorType.BonfireLit);

        public static void YouDied() => Show(IndicatorType.YouDied);
    }
}
