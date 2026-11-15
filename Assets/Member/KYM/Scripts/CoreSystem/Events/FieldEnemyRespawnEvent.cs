using GGMLib.EventSystem;
using UnityEngine.SceneManagement;

namespace Member.KYM.Scripts.CoreSystem.Events
{
    public sealed class FieldEnemyRespawnEvent : GameEvent
    {
        public Scene Scene { get; }

        public FieldEnemyRespawnEvent(Scene scene) => Scene = scene;
    }
}
