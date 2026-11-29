using System.Collections.Generic;
using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.SoundSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AnimationSoundModule : MonoBehaviour, IModule, IAfterInitModule
    {
        public const string EventFunctionName = "AnimationSoundTrigger";

        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField, Range(0f, 1f)] private float minimumClipWeight = 0.5f;

        private ModuleOwner _owner;
        private IRenderer _renderer;
        private Animator _animator;
        private int _eventFrame = -1;
        private readonly HashSet<(AnimationClip Clip, SoundClipSO Sound, float Time)> _frameEvents = new();

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _renderer = owner.GetModule<IRenderer>();
        }

        public void AfterInit()
        {
            _animator = _renderer.Animator;
            Debug.Assert(_animator.gameObject == gameObject, "사운드 모듈은 Agent의 Animator와 같은 오브젝트에 붙여 주세요.", this);
        }

        private void AnimationSoundTrigger(AnimationEvent animationEvent)
        {
            if (!Application.isPlaying || _owner == null || soundChannel == null) return;
            if (animationEvent.objectReferenceParameter is not SoundClipSO sound
                || !sound.HasClip || sound.IsLooping) return;

            AnimationClip clip = null;
            if (animationEvent.isFiredByAnimator)
            {
                AnimatorClipInfo clipInfo = animationEvent.animatorClipInfo;
                if (clipInfo.weight < minimumClipWeight) return;
                clip = clipInfo.clip;
                int stateHash = animationEvent.animatorStateInfo.fullPathHash;
                bool activeLayer = false;
                for (int layer = 0; layer < _animator.layerCount; layer++)
                {
                    if (layer > 0 && _animator.GetLayerWeight(layer) <= 0f) continue;
                    if (_animator.GetCurrentAnimatorStateInfo(layer).fullPathHash == stateHash
                        || (_animator.IsInTransition(layer)
                            && _animator.GetNextAnimatorStateInfo(layer).fullPathHash == stateHash))
                    {
                        activeLayer = true;
                        break;
                    }
                }
                if (!activeLayer) return;
            }

            if (_eventFrame != Time.frameCount)
            {
                _eventFrame = Time.frameCount;
                _frameEvents.Clear();
            }
            if (!_frameEvents.Add((clip, sound, animationEvent.time))) return;

            soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(_owner.transform.position, sound, followTarget: _owner.transform));
        }

        private void OnDisable() => _frameEvents.Clear();
    }
}
