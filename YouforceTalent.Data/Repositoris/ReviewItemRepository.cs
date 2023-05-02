using Microsoft.EntityFrameworkCore;
using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Entities;
using YouforceTalent.TenantData.Interfaces.Repositories;

namespace YouforceTalent.TenantData.Repositoris;

public class ReviewItemRepository : TenantGenericRepository<ReviewItem>, IReviewItemRepository
{
    public ReviewItemRepository(TenantDbContext context) : base(context){}

    public async Task<IEnumerable<ReviewItem>> GetAllReviewItemsByEmploymentId(int employmentId)
    {
        var reviewItemsByEmployment = from ri in _context.ReviewItems
                                    join rit in _context.ReviewItemTypes on ri.ReviewItemTypeId equals rit.Id
                                    join rti in _context.ReviewTemplateItems on ri.Id equals rti.ReviewItemId
                                    join rt in _context.ReviewTemplates on rti.ReviewTemplateId equals rt.Id
                                    join er in _context.EmploymentReviews on rt.Id equals er.ReviewTemplateId
                                    where er.EmploymentId == employmentId & ri.Active == true
                                    select new ReviewItem
                                    {
                                        Id = ri.Id,
                                        Title= ri.Title,
                                        Description = ri.Description,
                                        ReviewItemType = ri.ReviewItemType
                                    };

        var reviewItemsByEmploymentList = await reviewItemsByEmployment.ToListAsync();

        return reviewItemsByEmploymentList;
    }
}
