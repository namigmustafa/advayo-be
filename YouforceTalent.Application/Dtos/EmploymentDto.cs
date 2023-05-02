using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.Application.Dtos;

public class EmploymentDto
{
    public int EmployeeId { get; set; }
    public EmployeeDto Employee { get; set; }
    //public List<EmploymentReviewDto> EmploymentReviews { get; set; }
}
