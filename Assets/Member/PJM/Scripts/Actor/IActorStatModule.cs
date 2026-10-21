namespace Member.PJM.Scripts.Actor
{
    public interface IActorStatModule
    {
        ActorMainStatSO GetMainStat(ActorMainStatSO definition);
        bool TryGetMainStat(ActorMainStatSO definition, out ActorMainStatSO stat);
        ActorSubStatSO GetSubStat(ActorSubStatSO definition);
        bool TryGetSubStat(ActorSubStatSO definition, out ActorSubStatSO stat);
    }
}
