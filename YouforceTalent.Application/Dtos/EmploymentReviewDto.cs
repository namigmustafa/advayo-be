using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.Application.Dtos;

public class EmploymentReviewDto
{
    public int ReviewTemplateId { get; set; }
    public int EmploymentId { get; set; }
    public int TermId { get; set; }
    public int EmploymentReviewStatusId { get; set; }
    public ReviewTemplateDto ReviewTemplate { get; set; }
    public EmploymentDto Employment { get; set; }
    public TermDto Term { get; set; }
    public EmploymentReviewStatusDto EmploymentReviewStatus { get; set; }
}
