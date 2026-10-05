using GGMLib.EventSystem;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class CreateEvents
    {
        public static readonly ShowPoolingEffect ShowPoolingEffect = new();
    }

    public class ShowPoolingEffect : GameEvent
    {
        public PoolItemSO ItemData;
        public Vector3 Position;
        public Quaternion Rotation;

        public ShowPoolingEffect InitData(PoolItemSO itemData, Vector3 position, Quaternion rotation)
        {
            ItemData = itemData;
            Position = position;
            Rotation = rotation;
            return this;
        }
    }
}