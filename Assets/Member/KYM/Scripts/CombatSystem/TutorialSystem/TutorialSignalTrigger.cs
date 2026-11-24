using GGMLib.EventSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem;
using Member.KYM.Scripts.CoreSystem.Events.TutorialEvents;
using UnityEngine;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public class TutorialSignalTrigger : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO tutorialChannel;
        [SerializeField] private AssetNameSO signal;

        public void SendSignal()
        {
            tutorialChannel.RaiseEvent(TutorialGameEvents.Signal.InitData(signal));
        }
    }
}