using Member.PJM.Scripts.Actor.Stat.SO;
using Member.PJM.Scripts.Actor.Stat;
using Member.PJM.Scripts.Actor.Stat.Module;
using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    /// <summary>
    /// 메인 스탯 변경이 연결된 서브 스탯에 반영되는지 확인하는 플레이 모드 테스트 컴포넌트입니다.
    /// </summary>
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "Member.PJM.Scripts.Actor.Stat.Module", null, null)]
    public class ActorStatModuleTest : MonoBehaviour
    {
        [SerializeField] private ActorStatModule statModule;
        [SerializeField] private ActorMainStatSO mainStatDefinition;
        [SerializeField] private int testModifier = 1;
        [SerializeField] private bool runOnStart;

        private readonly StatInfluenceCollection _testInfluences = new();

        private void Start()
        {
            if (runOnStart)
                RunTest();
        }

        [ContextMenu("Run Main To Sub Stat Test")]
        public void RunTest()
        {
            if (statModule == null)
            {
                Debug.LogError("ActorStatModuleTest: statModule 참조를 지정하세요.", this);
                return;
            }

            if (!statModule.IsInitialized)
            {
                Debug.LogError("ActorStatModuleTest: ActorStatModule이 초기화되지 않았습니다.", this);
                return;
            }

            if (!statModule.TryGetMainStat(mainStatDefinition, out ActorMainStatSO mainStat))
            {
                Debug.LogError("ActorStatModuleTest: 선택한 메인 스탯이 ActorStatModule의 Main Stat Definitions 목록에 없습니다.", this);
                return;
            }

            int previousMainValue = mainStat.Value;

            _testInfluences.Add(new StatInfluenceInstance(mainStat, StatInfluenceType.Add, testModifier));

            bool mainStatChanged = mainStat.Value != previousMainValue;
            int changedMainValue = mainStat.Value;

            if (mainStatChanged)
            {
                Debug.Log($"ActorStatModuleTest 성공: {mainStat.name} {previousMainValue} → {changedMainValue}, ", this);
                return;
            }

            Debug.LogError("ActorStatModuleTest 실패: 선택한 메인 스탯이 서브 스탯 influences에 연결되어 있는지, " +
                           "testModifier가 메인 스탯 값을 실제로 바꾸는지 확인하세요.", this);
        }

        [ContextMenu("Remove Test Modifiers")]
        public void RemoveTestModifiers()
        {
            _testInfluences.Clear();
        }

        private void OnDestroy()
        {
            RemoveTestModifiers();
        }
    }
}
