using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    [CreateAssetMenu(fileName = "Save id", menuName = "KymSO/System/Save id", order = 0)]
    public class SaveIdDataSO : ScriptableObject
    {
        [field:SerializeField] public int Id { get; private set; }
        [SerializeField, TextArea] private string description;
    }
}