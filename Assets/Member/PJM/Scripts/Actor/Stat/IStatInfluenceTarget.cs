namespace Member.PJM.Scripts.Actor.Stat
{
    public interface IStatInfluenceTarget
    {
        StatInfluenceValueTarget DefaultValueTarget { get; }
        void SetInfluence(StatInfluenceInstance influence, float amount);
        void RemoveInfluence(StatInfluenceInstance influence);
    }
}
