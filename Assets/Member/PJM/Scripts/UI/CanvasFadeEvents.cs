using System;

namespace Member.PJM.Scripts.UI
{
    public enum CanvasType
    {
        Main,
        Popup,
        Debug,
        Swap,
        ElementSwapper,
        Indicator,
        Settings,
        Subtitle,
        Button,
        Fader
    }

    public enum CanvasFadeAction
    {
        Show,
        Hide,
        Toggle,
        ShowExclusive
    }

    public readonly struct CanvasFadeRequest
    {
        public CanvasType Type { get; }
        public CanvasFadeAction Action { get; }
        public bool Immediate { get; }

        public CanvasFadeRequest(
            CanvasType type,
            CanvasFadeAction action,
            bool immediate = false)
        {
            Type = type;
            Action = action;
            Immediate = immediate;
        }
    }

    /// <summary>
    /// UI 전환 요청의 단일 진입점.
    /// </summary>
    public static class CanvasFadeEvents
    {
        public static event Action<CanvasFadeRequest> Requested;

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayState()
        {
            Requested = null;
        }

        public static void Request(
            CanvasType type,
            CanvasFadeAction action,
            bool immediate = false)
        {
            Requested?.Invoke(new CanvasFadeRequest(type, action, immediate));
        }

        public static void Show(CanvasType type, bool immediate = false) =>
            Request(type, CanvasFadeAction.Show, immediate);

        public static void Hide(CanvasType type, bool immediate = false) =>
            Request(type, CanvasFadeAction.Hide, immediate);

        public static void Toggle(CanvasType type, bool immediate = false) =>
            Request(type, CanvasFadeAction.Toggle, immediate);

        public static void ShowExclusive(CanvasType type, bool immediate = false) =>
            Request(type, CanvasFadeAction.ShowExclusive, immediate);
    }
}
