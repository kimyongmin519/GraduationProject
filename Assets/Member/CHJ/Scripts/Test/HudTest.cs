using GGMLib.ModuleSystems;
using Member.KDH._03.Scripts.Money;
using Member.PJM.Scripts.Actor;
using Member.PJM.Scripts.Actor.Stat;
using Member.PJM.Scripts.Actor.Stat.Module;
using Member.PJM.Scripts.Actor.Stat.SO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Member.CHJ.Scripts.Test
{
    // JW 씬에서 HUD를 시험한다. F1 피해, F2 회복, F3 마나와 스태미나 쓰기, F4 최대 체력 늘리기, F5 다음 원소, F6 돈 얻기
    public class HudTest : MonoBehaviour, IModule
    {
        [SerializeField] private ActorSubStatSO healthStat;
        [SerializeField] private ActorSubStatSO manaStat;
        [SerializeField] private ActorSubStatSO staminaStat;
        [SerializeField] private ElementDataSO[] elements;

        private IActorStatModule _stats;
        private ElementModule _element;
        private int _index;

        public void Initialize(ModuleOwner owner)
        {
            _stats = owner.GetModule<IActorStatModule>();
            _element = owner.GetModule<ElementModule>();
        }

        private void Update()
        {
            Keyboard keys = Keyboard.current;
            if (keys == null) return;

            if (keys.f1Key.wasPressedThisFrame) Change(healthStat, -22f);
            if (keys.f2Key.wasPressedThisFrame) Change(healthStat, 1000f);
            if (keys.f3Key.wasPressedThisFrame)
            {
                Change(manaStat, -30f);
                Change(staminaStat, -30f);
            }
            if (keys.f4Key.wasPressedThisFrame)
                _stats.GetSubStat(healthStat).AddInfluence(StatInfluenceType.Add, 20f, StatInfluenceValueTarget.MaxValue);
            if (keys.f5Key.wasPressedThisFrame)
            {
                _index = (_index + 1) % elements.Length;
                _element.SelectElement(elements[_index]);
            }
            if (keys.f6Key.wasPressedThisFrame) FindAnyObjectByType<MoneyManager>().Add(120);
        }

        private void Change(ActorSubStatSO stat, float amount) => _stats.GetSubStat(stat).ChangeCurrentValue(amount);
    }
}
