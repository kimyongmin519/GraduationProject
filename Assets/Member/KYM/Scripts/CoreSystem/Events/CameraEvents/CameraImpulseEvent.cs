using GGMLib.EventSystem;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.Events.CameraEvents
{
    public sealed class CameraImpulseEvent : GameEvent
    {
        public Vector3 Position { get; private set; }

        public CameraImpulseEvent InitData(Vector3 position)
        {
            Position = position;
            return this;
        }
    }
}
