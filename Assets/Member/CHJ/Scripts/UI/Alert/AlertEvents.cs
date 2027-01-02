using System;

namespace Member.CHJ.Scripts.UI.Alert
{
    // 어디서든 알림을 부른다. 씬에 AlertUI가 없으면 아무 일도 없다.
    public static class AlertEvents
    {
        public static event Action<AlertType, string> Requested;
        public static bool IsPlaying { get; internal set; }

        // text는 지역 이름처럼 부르는 쪽만 아는 글자
        public static void Show(AlertType type, string text = null) => Requested?.Invoke(type, text);
    }
}
