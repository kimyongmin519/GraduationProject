using GGMLib.ModuleSystems;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public class EnemyBowVisual : MonoBehaviour, IModule
    {
        [SerializeField] private Transform arrow;
        [SerializeField] private Transform drawHand;
        [SerializeField] private Transform arrowRest;
        [SerializeField] private Transform bowString;
        [SerializeField] private Transform upperString;
        [SerializeField] private Transform lowerString;

        private AgentTrigger _trigger;
        private AbstractSkillModule _skills;
        private bool _subscribed;

        public void Initialize(ModuleOwner owner)
        {
            _trigger = owner.GetModule<AgentTrigger>();
            _skills = owner.GetModule<AbstractSkillModule>();
            if (enabled) Subscribe();
        }

        private void OnEnable()
        {
            if (_trigger != null) Subscribe();
        }

        private void Subscribe()
        {
            if (_subscribed) return;
            _subscribed = true;
            _trigger.OnDamageCastStart += Draw;
            _trigger.OnDamageCast += ResetBow;
            _skills.OnCurrentSkillEnd += ResetBow;
        }

        private void OnDisable()
        {
            if (!_subscribed) return;
            _subscribed = false;
            _trigger.OnDamageCastStart -= Draw;
            _trigger.OnDamageCast -= ResetBow;
            _skills.OnCurrentSkillEnd -= ResetBow;
            ResetBow();
        }

        private void Draw(AnimationEvent animationEvent)
        {
            if (!_skills.IsUsingSkill) return;
            arrow.gameObject.SetActive(true);
            bowString.gameObject.SetActive(false);
            upperString.gameObject.SetActive(true);
            lowerString.gameObject.SetActive(true);
        }

        private void ResetBow()
        {
            arrow.gameObject.SetActive(false);
            bowString.gameObject.SetActive(true);
            upperString.gameObject.SetActive(false);
            lowerString.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (!arrow.gameObject.activeSelf) return;

            Vector3 nock = drawHand.position;
            arrow.position = nock;
            arrow.up = arrowRest.position - nock;
            Stretch(upperString, bowString.position + bowString.up * 0.71f, nock);
            Stretch(lowerString, bowString.position - bowString.up * 0.71f, nock);
        }

        private static void Stretch(Transform segment, Vector3 tip, Vector3 nock)
        {
            segment.position = (tip + nock) * 0.5f;
            segment.up = tip - nock;
            Vector3 scale = segment.localScale;
            scale.y = Vector3.Distance(tip, nock) / 1.42f;
            segment.localScale = scale;
        }
    }
}
