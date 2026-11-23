using GGMLib.EventSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public sealed class CameraImpulseEvent : GameEvent
    {
        public Vector3 Position { get; }

        public CameraImpulseEvent(Vector3 position) => Position = position;
    }
}
