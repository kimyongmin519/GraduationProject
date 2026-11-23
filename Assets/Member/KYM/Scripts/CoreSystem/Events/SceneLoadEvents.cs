using GGMLib.EventSystem;
using System;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public sealed class SetLoadingUIEvent : GameEvent
    {
        public bool Visible { get; }
        public Action OnCompleted { get; }
        public bool IsHandled { get; set; }

        public SetLoadingUIEvent(bool visible, Action onCompleted = null)
        {
            Visible = visible;
            OnCompleted = onCompleted;
        }
    }

    public sealed class SceneLoadRequestEvent : GameEvent
    {
        public string ScenePath { get; }
        public Action<Scene> OnSceneReady { get; }
        public bool CutCameraAfterLoad { get; }

        public SceneLoadRequestEvent(string scenePath, Action<Scene> onSceneReady = null, bool cutCameraAfterLoad = false)
        {
            ScenePath = scenePath;
            OnSceneReady = onSceneReady;
            CutCameraAfterLoad = cutCameraAfterLoad;
        }
    }

    public sealed class FadeInEvent : GameEvent
    {
        public float Duration { get; }
        public Action OnCovered { get; }

        public FadeInEvent(float duration, Action onCovered = null)
        {
            Duration = duration;
            OnCovered = onCovered;
        }
    }

    public sealed class TimelineReturnFadeRequestEvent : GameEvent { }

    public sealed class FadeOutEvent : GameEvent
    {
        public float Duration { get; }

        public FadeOutEvent(float duration) => Duration = duration;
    }
}
