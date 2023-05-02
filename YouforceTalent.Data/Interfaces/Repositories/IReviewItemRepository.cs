using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Interfaces.Repositories;

public interface IReviewItemRepository : ITenantGenericRepository<ReviewItem>
{
    Task<IEnumerable<ReviewItem>> GetAllReviewItemsByEmploymentId(int employmentId);
}
