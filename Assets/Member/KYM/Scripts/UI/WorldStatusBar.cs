using System;
using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.CombatSystem;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.UIElements;

namespace Member.KYM.Scripts.UI
{
    [RequireComponent(typeof(UIDocument))]
    public class WorldStatusBar : AbstractMonoPoolable
    {
        [SerializeField] private UIDocument barDocument;
        [SerializeField] private PoolManagerSO poolManager;

        [Header("Viewmodel Template")]
        [SerializeField] private HealthViewModelSO healthTemplate;

        [Header("Element names")]
        [SerializeField] private string healthBarName = "health-bar";
        [SerializeField] private float lagSpeed = 40f; //추격바가 따라오는 속도 (health/sec)

        private HealthViewModelSO _realHealthVm;
        private Agent _target;
        private HealthModule _health;
        private float _heightOffset;
        private float _displayLag;
        private bool _isBound;

        private void Awake()
        {
            if (barDocument == null)
                barDocument = GetComponent<UIDocument>();
            _realHealthVm = Instantiate(healthTemplate);
        }

        //타겟 적에데가 바를 붙이는 Bind 메서드
        public void Bind(Agent target, float heightOffset)
        {
            if (_isBound)
                UnBind();

            _target = target;
            _heightOffset = heightOffset;
            _health = target.Health;

            if (_health != null)
            {
                _health.OnHealthChanged += HandleHealthChanged;
                _health.OnDeath += HandleTargetDied;
                _realHealthVm.Set(_health.CurrentHealth, _health.MaxHealth);
                _displayLag = _health.CurrentHealth;
                _realHealthVm.SetLag(_displayLag);
            }

            BindDataSource(); //UIDocument는 enable시마다 새로 만들기 때문에 바인드를 매번 걸어줘야해
            FollowTarget(); //타겟 오브젝트를 따라다니도록

            ApplyVisibility(_health.CurrentHealth, _health.MaxHealth);

            _isBound = true; //바운드 되었음을 알림
        }

        private void ApplyVisibility(float current, float max)
        {
            VisualElement root = barDocument.rootVisualElement;
            root.style.display = current < max - 0.0001f ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void FollowTarget()
            => transform.position = _target.transform.position + Vector3.up * _heightOffset;

        private void LateUpdate()
        {
            if (!_isBound) return;
            if (_target == null)
            {
                ReturnToPool();
                return;
            }

            FollowTarget();

            float current = _health.CurrentHealth;
            float newLag = current > _displayLag
                ? current
                : Mathf.MoveTowards(_displayLag, current, lagSpeed * Time.deltaTime);

            if (!Mathf.Approximately(newLag, _displayLag))
            {
                _displayLag = newLag;
                _realHealthVm.SetLag(_displayLag);
            }
;        }
        private void BindDataSource()
        {
            var root = barDocument.rootVisualElement;

            var hpBar = root.Q<VisualElement>(healthBarName);
            hpBar.dataSource = _realHealthVm; //복제된 ViewModel을 바인드시켜서 그걸로 움직이게 한다.
        }

        private void UnBind()
        {
            if (_health != null)
            {
                _health.OnHealthChanged -= HandleHealthChanged;
                _health.OnDeath -= HandleTargetDied;
            }

            _target = null;
            _health = null;
            _isBound = false;
        }

        private void HandleHealthChanged(float current, float max)
        {
            _realHealthVm.Set(current, max);
            ApplyVisibility(current, max);
        }

        private void HandleTargetDied() => ReturnToPool();

        private void ReturnToPool()
        {
            UnBind();
            poolManager.Push(this);
        }

        public override void ResetItem()
        {
            if (_isBound)
                UnBind();
        }

        private void OnDestroy()
        {
            if (_realHealthVm != null)
                Destroy(_realHealthVm);
        }
    }
}