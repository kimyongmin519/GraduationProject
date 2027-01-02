using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    [DisallowMultipleComponent]
    public sealed class LastGameplayScene : MonoBehaviour, ISaveable
    {
        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        [Tooltip("플레이 씬에서만 켭니다. 타이틀에서는 복원된 경로를 유지합니다.")]
        [SerializeField] private bool recordCurrentScene;

        public string ScenePath { get; private set; } = string.Empty;

        public string GetSaveData() => recordCurrentScene ? gameObject.scene.path : ScenePath;

        public void RestoreData(string data) => ScenePath = data;
    }
}
