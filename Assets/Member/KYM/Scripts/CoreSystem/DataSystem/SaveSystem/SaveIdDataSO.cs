using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    public class SaveIdDataSO : ScriptableObject
    {
        [field:SerializeField] public int Id { get; private set; }
        [field:SerializeField] public SaveCategoryEnum Category { get; private set; }
        [SerializeField, HideInInspector] private string saveKey;
        public string SaveKey => saveKey;
        [SerializeField, TextArea] private string description;
    }
}
