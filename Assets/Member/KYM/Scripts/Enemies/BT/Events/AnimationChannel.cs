using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.BT.Events
{
#if UNITY_EDITOR
    [CreateAssetMenu(menuName = "Behavior/Event Channels/AnimationChannel")]
#endif
    [Serializable, GeneratePropertyBag]
    [EventChannelDescription(name: "AnimationChannel", message: "Play [Clip]", category: "Events", id: "91f95b2038d89927378c9d65962b890e")]
    public sealed partial class AnimationChannel : EventChannel<AnimParamSO> { }
}

