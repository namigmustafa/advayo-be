namespace YouforceTalent.TenantData.Entities;

public class Employment : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }
    public virtual ICollection<EmploymentReview> EmploymentReviews { get; set; }
}
