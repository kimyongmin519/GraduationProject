using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Member.KYM.Scripts.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayableDirector), typeof(SignalReceiver))]
    public class TitleTimelineController : MonoBehaviour
    {
        [Header("타이틀 연출")]
        [SerializeField] private TimelineAsset idleTimeline;
        [SerializeField] private TimelineAsset startTimeline;
        [SerializeField] private TimelineAsset exitTimeline;

        private TimelineAsset _currentTimeline;
        private PlayableDirector _director;
        private SignalReceiver _signalReceiver;
        private bool _started;

        private void Awake()
        {
            _director = GetComponent<PlayableDirector>();
            _signalReceiver = GetComponent<SignalReceiver>();
            _director.playOnAwake = false;
            _director.timeUpdateMode = DirectorUpdateMode.UnscaledGameTime;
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

        public void ShowIdle() => Play(idleTimeline, DirectorWrapMode.Loop);
        public void OnStartPointerEnter() => Play(startTimeline, DirectorWrapMode.Hold);
        public void OnExitPointerEnter() => Play(exitTimeline, DirectorWrapMode.Hold);

        public void OnStartPointerExit()
        {
            if (_currentTimeline == startTimeline) ShowIdle();
        }

        public void OnExitPointerExit()
        {
            if (_currentTimeline == exitTimeline) ShowIdle();
        }

        private void Play(TimelineAsset asset, DirectorWrapMode wrapMode)
        {
            if (asset == null || asset == _currentTimeline) return;

            _director.Stop();
            _currentTimeline = asset;
            _director.playableAsset = asset;
            _director.extrapolationMode = wrapMode;
            foreach (PlayableBinding output in asset.outputs)
                if (output.sourceObject is SignalTrack)
                    _director.SetGenericBinding(output.sourceObject, _signalReceiver);

            _director.time = 0d;
            _director.Play();
            _director.Evaluate();
        }

        private void OnDisable()
        {
            if (_director != null) _director.Stop();
            _currentTimeline = null;
        }
    }
}
