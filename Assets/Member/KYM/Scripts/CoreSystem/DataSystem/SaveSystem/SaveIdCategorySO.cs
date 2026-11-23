using System;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    [CreateAssetMenu(fileName = "Save Id Catalog", menuName = "KymSO/System/Save Id Catalog")]
    public class SaveIdCategorySO : ScriptableObject
    {
        [SerializeField] private SaveIdDataSO[] saveIds = Array.Empty<SaveIdDataSO>();

        public bool TryGetCategory(string saveKey, out SaveCategoryEnum category)
        {
            category = default;
            if (string.IsNullOrEmpty(saveKey)) return false;

            foreach (SaveIdDataSO saveId in saveIds)
            {
                if (saveId == null) continue;

                if (saveId.SaveKey != saveKey) continue;

                category = saveId.Category;
                return true;
            }

            return false;
        }
    }
}
