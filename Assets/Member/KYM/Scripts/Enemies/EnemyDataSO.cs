using System;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies
{
    public enum EnemyDataField
    {
        DetectRadius,
        ViewAngle,
        StopDistance,
    }

    [CreateAssetMenu(fileName = "Enemy data", menuName = "KymSO/Agent/Enemy data", order = 35)]
    public class EnemyDataSO : ScriptableObject
    {
        [SerializeField] private string displayName;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;

        [field: SerializeField] public float DetectRadius { get; private set; } = 5f;
        [field: SerializeField] public float ViewAngle { get; private set; } = 160f;
        [field: SerializeField] public float StopDistance { get; private set; } = 1f;
        [field: SerializeField, Min(0)] public int CoinReward { get; private set; } = 10;
        [field: Header("사망 연출")]
        [field: Tooltip("켜면 사망 시 마지막 공격자를 바라봅니다. 끄면 죽기 직전 방향을 유지합니다.")]
        [field: SerializeField] public bool FaceAttackerOnDeath { get; private set; }

        //이걸 만든 이유가 BT에서는 리플렉션을 쓰기 까다로워서 이렇게 만들었어.
        public float GetFieldValue(EnemyDataField fieldEnum) => fieldEnum switch
        {
            EnemyDataField.DetectRadius => DetectRadius,
            EnemyDataField.ViewAngle => ViewAngle,
            EnemyDataField.StopDistance => StopDistance,
            _ => 0
        };
    }
}
