namespace YouforceTalent.TenantData.Entities;

public class Term : BaseEntity
{
    public string Name { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool Active { get; set; }
    public bool Actual { get; set; }
    public virtual ICollection<EmploymentReview> EmploymentReviews { get; set; }

}
