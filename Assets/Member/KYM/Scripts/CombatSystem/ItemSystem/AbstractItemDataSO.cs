using System.Text;
using GGMLib.DatabaseSystem.Runtime;
using UnityEngine;
using UnityEngine.Serialization;

namespace Member.KYM.Scripts.CombatSystem.ItemSystem
{
    public abstract class AbstractItemDataSO : IndexedAsset
    {
        [FormerlySerializedAs("icon")] public Sprite ItemIcon;
        public int maxStack;
        [FormerlySerializedAs("description"), TextArea] public string Description;

        [Range(0, 200f)] public float dropRate;
        
        protected StringBuilder _stringBuilder = new StringBuilder();

        public virtual string GetDescription() => Description;
    }
}
