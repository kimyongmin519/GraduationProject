using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.SoundSystem;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Agents
{
    public class AgentRandomSoundModule : MonoBehaviour, IModule
    {
        [SerializeField] private GameEventChannelSO soundChannel;
        [SerializeField] private SoundClipSO sound;
        [Tooltip("재생 확률을 검사하는 최소·최대 간격(초)")]
        [SerializeField] private Vector2 interval = new(5f, 10f);
        [SerializeField, Range(0f, 1f)] private float playChance = 0.3f;

        private Agent _agent;
        private AbstractSkillModule _skills;
        private float _timer;

        public void Initialize(ModuleOwner owner)
        {
            _agent = (Agent)owner;
            _skills = owner.GetModule<AbstractSkillModule>();
            if (sound != null && sound.IsLooping)
                Debug.LogWarning("에이전트의 간헐 사운드는 Loop를 꺼 주세요.", this);
        }

        private void OnEnable() => ResetTimer();

        private void Update()
        {
            if (_agent == null || _agent.IsDead) return;
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;

            ResetTimer();
            if (_skills != null && _skills.IsUsingSkill) return;
            if (soundChannel == null || sound == null || !sound.HasClip || sound.IsLooping) return;
            if (Random.value >= playChance) return;

            soundChannel.RaiseEvent(SoundEvent.PlaySoundEvent.InitData(_agent.transform.position, sound, followTarget: _agent.transform));
        }

        private void ResetTimer()
        {
            float minimum = Mathf.Max(0.1f, interval.x);
            _timer = Random.Range(minimum, Mathf.Max(minimum, interval.y));
        }
    }
}
