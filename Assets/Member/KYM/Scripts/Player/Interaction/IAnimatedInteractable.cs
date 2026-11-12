using Member.KDH._03.Scripts.Interaction;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using UnityEngine;

namespace Member.KYM.Scripts.Player.Interaction
{
    public struct Pose
    {
        public Vector3 Position;
        public Quaternion Rotation;

        public Pose(Vector3 position, Quaternion rotation)
        {
            Position = position;
            Rotation = rotation;
        }
    }
    public interface IAnimatedInteractable : IInteractable
    {
        Transform InteractionPoint { get; }
        AnimParamSO InteractAnimParam { get; }

        Pose GetInteractionPose(Vector3 playerPos);

        bool CanInteract();
    }
}