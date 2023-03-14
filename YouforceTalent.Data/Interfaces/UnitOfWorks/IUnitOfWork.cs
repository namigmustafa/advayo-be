namespace YouforceTalent.Data.Interfaces.UnitOfWorks;

public interface IUnitOfWork
{
    Task CommitAsync();
    void Commit();
}
