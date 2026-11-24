using GGMLib.EventSystem;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public static class FieldEnemyEvents
    {
        public static readonly FieldEnemyRespawnEvent Respawn = new();
    }

    public sealed class FieldEnemyRespawnEvent : GameEvent
    {
        public Scene Scene { get; private set; }

        public FieldEnemyRespawnEvent InitData(Scene scene)
        {
            Scene = scene;
            return this;
        }
    }
}
