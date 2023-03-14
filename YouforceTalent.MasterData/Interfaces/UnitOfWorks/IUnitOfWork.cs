namespace YouforceTalent.MasterData.Interfaces.UnitOfWorks;

public interface IUnitOfWork
{
    Task CommitAsync();
    void Commit();
}
