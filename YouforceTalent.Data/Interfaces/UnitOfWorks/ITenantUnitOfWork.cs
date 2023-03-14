namespace YouforceTalent.TenantData.Interfaces.UnitOfWorks;
public interface ITenantUnitOfWork
{
    Task CommitAsync();
    void Commit();
}