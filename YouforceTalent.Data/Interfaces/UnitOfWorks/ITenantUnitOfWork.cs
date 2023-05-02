using YouforceTalent.TenantData.Interfaces.Repositories;

namespace YouforceTalent.TenantData.Interfaces.UnitOfWorks;
public interface ITenantUnitOfWork
{
    IEmployeeRepository EmployeeRepository { get; }
    IReviewItemRepository ReviewItemRepository { get; }
    IEmploymentReviewRepository EmploymentReviewRepository { get; }

    Task CommitAsync();
    void Commit();
}