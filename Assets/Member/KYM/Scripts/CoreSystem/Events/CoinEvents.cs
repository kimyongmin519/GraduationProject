using GGMLib.EventSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class CoinEvents
    {
        public static readonly DropCoinsEvent Drop = new();
        public static readonly CollectCoinsEvent Collected = new();
    }

    public sealed class DropCoinsEvent : GameEvent
    {
        public int Amount { get; private set; }
        public Vector3 Position { get; private set; }

        public DropCoinsEvent InitData(int amount, Vector3 position)
        {
            Amount = amount;
            Position = position;
            return this;
        }
    }
    
    public sealed class CollectCoinsEvent : GameEvent
    {
        public int Amount { get; private set; }

        public CollectCoinsEvent InitData(int amount)
        {
            Amount = amount;
            return this;
        }
    }
}
