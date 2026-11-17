using System.Text;
using GGMLib.DatabaseSystem.Runtime;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.ItemSystem
{
    public abstract class AbstractItemDataSO : IndexedAsset
    {
        public Sprite ItemIcon;
        public int maxStack;

        [Range(0, 200f)] public float dropRate;
        
        protected StringBuilder _stringBuilder = new StringBuilder();

        public virtual string GetDescription() => string.Empty;
    }
}