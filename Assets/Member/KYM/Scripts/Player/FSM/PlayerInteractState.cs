using Member.KYM.Scripts.Agents;
using Member.KYM.Scripts.Player.Interaction;

namespace Member.KYM.Scripts.Player.FSM
{
    public class PlayerInteractState : AbstractPlayerState
    {
        IAnimatedInteractable interactable;
        
        public PlayerInteractState(Agent agent, int stateClipHash) : base(agent, stateClipHash)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            
            
        }
    }
}