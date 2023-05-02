using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Interfaces.Repositories;

public interface IEmploymentReviewRepository : ITenantGenericRepository<EmploymentReview>
{
    Task<IEnumerable<EmploymentReview>> GetAllEmploymentReview();
}
