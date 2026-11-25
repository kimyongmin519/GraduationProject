using GGMLib.EventSystem;
using GGMLib.ModuleSystems;
using GGMLib.ObjectPool.Runtime;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Events.CameraEvents
{
    public static class CreateEvents
    {
        public static readonly ShowPoolingEffect ShowPoolingEffect = new();
        public static readonly ShowDisintegrateEffect ShowDisintegrate = new();
        public static readonly ShowDamageText ShowDamageText = new();
    }

    public class ShowDamageText : GameEvent
    {
        public PoolItemSO ItemData;
        public Vector3 Position;
        public float DamageAmount;
        public ModuleOwner Attacker;

        public ShowDamageText InitData(PoolItemSO itemData, Vector3 position, float damageAmount, ModuleOwner attacker)
        {
            ItemData = itemData;
            Position = position;
            DamageAmount = damageAmount;
            Attacker = attacker;
            return this;
        }
    }

    public class ShowPoolingEffect : GameEvent
    {
        public PoolItemSO ItemData;
        public Vector3 Position;
        public Quaternion Rotation;
        public float Scale;

        public ShowPoolingEffect InitData(PoolItemSO itemData, Vector3 position, Quaternion rotation, float scale = 1f)
        {
            ItemData = itemData;
            Position = position;
            Rotation = rotation;
            Scale = scale;
            return this;
        }
    }

    public class ShowDisintegrateEffect : GameEvent
    {
        public PoolItemSO ItemData;
        public Vector3 Position;
        public Quaternion Rotation;
        public SkinnedMeshRenderer MeshRenderer;
        public Transform VisualTrm;

        public ShowDisintegrateEffect InitData(PoolItemSO itemData, Vector3 position,
            Quaternion rotation, SkinnedMeshRenderer meshRenderer, Transform visualTrm)
        {
            ItemData = itemData;
            Position = position;
            Rotation = rotation;
            MeshRenderer = meshRenderer;
            VisualTrm = visualTrm;
            return this;
        }
    }
}
