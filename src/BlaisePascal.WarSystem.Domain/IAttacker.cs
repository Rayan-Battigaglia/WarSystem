namespace BlaisePascal.WarSystem.Domain
{
    public interface IAttacker
    {
        public bool CanAttack { get; }
        int Attack();
        string GetActionDescription();
    }

}