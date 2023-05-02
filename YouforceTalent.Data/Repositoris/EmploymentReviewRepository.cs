using Microsoft.EntityFrameworkCore;
using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Entities;
using YouforceTalent.TenantData.Interfaces.Repositories;

namespace YouforceTalent.TenantData.Repositoris;

public class EmploymentReviewRepository : TenantGenericRepository<EmploymentReview>, IEmploymentReviewRepository
{
    public EmploymentReviewRepository(TenantDbContext context) : base(context) { }

    public async Task<IEnumerable<EmploymentReview>> GetAllEmploymentReview()
    {
        var allEmploymentReviews = await _context.EmploymentReviews
                                    .Include(es => es.Employment)
                                    .Include(es => es.Employment.Employee)
                                    .Include(t => t.Term)
                                    .Include(ers => ers.EmploymentReviewStatus).ToListAsync();

        return allEmploymentReviews;
    }
}
