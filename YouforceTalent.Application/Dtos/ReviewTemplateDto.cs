using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.Application.Dtos;

public class ReviewTemplateDto
{
    public string Name { get; set; }
    public int Cycle { get; set; }
    public bool Active { get; set; }
    public List<EmploymentReviewDto> EmploymentReviews { get; set; }
    public List<ReviewTemplateItemDto> ReviewTemplateItems { get; set; }
}
