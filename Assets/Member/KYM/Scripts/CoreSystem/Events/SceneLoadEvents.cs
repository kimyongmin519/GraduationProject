using GGMLib.EventSystem;
using System;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public sealed class SetLoadingUIEvent : GameEvent
    {
        public bool Visible { get; }

        public SetLoadingUIEvent(bool visible) => Visible = visible;
    }

    public sealed class SceneLoadRequestEvent : GameEvent
    {
        public string ScenePath { get; }
        public Action<Scene> OnSceneReady { get; }

        public SceneLoadRequestEvent(string scenePath, Action<Scene> onSceneReady = null)
        {
            ScenePath = scenePath;
            OnSceneReady = onSceneReady;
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
