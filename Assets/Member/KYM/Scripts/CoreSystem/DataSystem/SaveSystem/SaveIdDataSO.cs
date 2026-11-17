using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    public class SaveIdDataSO : ScriptableObject
    {
        [field:SerializeField] public int Id { get; private set; }
        [SerializeField, TextArea] private string description;
    }
}
