using UnityEngine;
using UnityEngine.Playables;

namespace Member.KYM.Scripts.UI
{
    public class TitleTimelineController : MonoBehaviour
    {
        [Header("타이틀 연출")]
        [SerializeField] private PlayableDirector idleTimeline;
        [SerializeField] private PlayableDirector startTimeline;
        [SerializeField] private PlayableDirector exitTimeline;

        private PlayableDirector _currentTimeline;
        private bool _started;

        private void Awake()
        {
            Configure(idleTimeline, DirectorWrapMode.Loop);
            Configure(startTimeline, DirectorWrapMode.Hold);
            Configure(exitTimeline, DirectorWrapMode.Hold);
        }

        private static void Configure(PlayableDirector director, DirectorWrapMode wrapMode)
        {
            if (director == null) return;
            director.playOnAwake = false;
            director.extrapolationMode = wrapMode;
            director.timeUpdateMode = DirectorUpdateMode.UnscaledGameTime;
        }

        private void Start()
        {
            _started = true;
            ShowIdle();
        }

        private void OnEnable()
        {
            if (_started) ShowIdle();
        }

        public void ShowIdle() => Play(idleTimeline);
        public void OnStartPointerEnter() => Play(startTimeline);
        public void OnExitPointerEnter() => Play(exitTimeline);

        public void OnStartPointerExit()
        {
            if (_currentTimeline == startTimeline) ShowIdle();
        }

        public void OnExitPointerExit()
        {
            if (_currentTimeline == exitTimeline) ShowIdle();
        }

        private void Play(PlayableDirector director)
        {
            if (director == null || director == _currentTimeline) return;

            if (_currentTimeline != null) _currentTimeline.Stop();
            _currentTimeline = director;
            director.time = 0d;
            director.Play();
            director.Evaluate();
        }

        private void OnDisable()
        {
            if (_currentTimeline != null) _currentTimeline.Stop();
            _currentTimeline = null;
        }
    }
}
