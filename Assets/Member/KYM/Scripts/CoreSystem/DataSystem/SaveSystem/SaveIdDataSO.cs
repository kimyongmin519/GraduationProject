using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    public class SaveIdDataSO : ScriptableObject
    {
        [field:SerializeField] public int Id { get; private set; }
        [SerializeField, HideInInspector] private string saveKey;
        [SerializeField, HideInInspector] private int legacyId = -1;
        public string SaveKey => saveKey;
        public int LegacyId => legacyId >= 0 ? legacyId : Id;
        [SerializeField, TextArea] private string description;
    }
}
