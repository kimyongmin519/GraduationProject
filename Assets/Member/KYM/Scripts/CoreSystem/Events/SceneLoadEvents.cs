using GGMLib.EventSystem;
using System;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class SceneLoadEvents
    {
        public static readonly SetLoadingUIEvent SetLoadingUI = new();
        public static readonly SceneLoadRequestEvent LoadScene = new();
        public static readonly FadeInEvent FadeIn = new();
        public static readonly FadeOutEvent FadeOut = new();
        public static readonly TimelineReturnFadeRequestEvent TimelineReturnFade = new();
    }

    public sealed class SetLoadingUIEvent : GameEvent
    {
        public bool Visible { get; private set; }
        public Action OnCompleted { get; private set; }
        public bool IsHandled { get; set; }

        public SetLoadingUIEvent InitData(bool visible, Action onCompleted = null)
        {
            Visible = visible;
            OnCompleted = onCompleted;
            IsHandled = false;
            return this;
        }
    }

    public sealed class SceneLoadRequestEvent : GameEvent
    {
        public string ScenePath { get; private set; }
        public Action<Scene> OnSceneReady { get; private set; }
        public bool CutCameraAfterLoad { get; private set; }

        public SceneLoadRequestEvent InitData(string scenePath, Action<Scene> onSceneReady = null, bool cutCameraAfterLoad = false)
        {
            ScenePath = scenePath;
            OnSceneReady = onSceneReady;
            CutCameraAfterLoad = cutCameraAfterLoad;
            return this;
        }
    }

    public sealed class FadeInEvent : GameEvent
    {
        public float Duration { get; private set; }
        public Action OnCovered { get; private set; }

        public FadeInEvent InitData(float duration, Action onCovered = null)
        {
            Duration = duration;
            OnCovered = onCovered;
            return this;
        }
    }

    public sealed class TimelineReturnFadeRequestEvent : GameEvent { }

    public sealed class FadeOutEvent : GameEvent
    {
        public float Duration { get; private set; }

        public FadeOutEvent InitData(float duration)
        {
            Duration = duration;
            return this;
        }
    }
}
