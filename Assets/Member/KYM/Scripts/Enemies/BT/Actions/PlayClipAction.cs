using System;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace Member.KYM.Scripts.Enemies.BT.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Play Clip", story: "[Enemy] play [Clip] at [Layer] and [Position]", category: "Action/Animation", id: "6ef655b035e00606d3eb3bc106c54ba8")]
    public partial class PlayClipAction : Action
    {
        [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
        [SerializeReference] public BlackboardVariable<AnimParamSO> Clip;
        [SerializeReference] public BlackboardVariable<int> Layer;
        [SerializeReference] public BlackboardVariable<float> Position;

        [SerializeReference] public BlackboardVariable<float> CrossDuration = new(0.2f);

        protected override Status OnStart()
        {
            if (Enemy.Value == null || Enemy.Value.Renderer == null || Clip.Value == null)
                return Status.Failure;

            Enemy.Value.Renderer.PlayClip(Clip.Value.ParamHash, crossFadeDuration: CrossDuration.Value, normalizedTime: Position.Value, layerIndex: Layer.Value);
            return Status.Success;
        }
    }
}

