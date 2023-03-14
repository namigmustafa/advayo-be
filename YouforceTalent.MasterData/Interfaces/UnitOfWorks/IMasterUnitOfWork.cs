namespace YouforceTalent.MasterData.Interfaces.UnitOfWorks;

public interface IMasterUnitOfWork
{
    Task CommitAsync();
    void Commit();
}
