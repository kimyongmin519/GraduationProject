using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.SoundSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem
{
    public class AttackSoundModule : MonoBehaviour, IModule
    {
        [SerializeField] private GameEventChannelSO soundChannel;
        private Transform _source;

        public void Initialize(ModuleOwner owner)
        {
            _source = owner.transform;
        }

        public void PlayHitSound(SoundClipSO sound, Vector3 hitPoint)
        {
            if (sound == null) return;

            soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(hitPoint, sound, followTarget: _source));
        }
    }
}
