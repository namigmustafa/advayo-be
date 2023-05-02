namespace YouforceTalent.TenantData.Entities;

public class EmploymentReviewStatus
{
    public int Id { get; set; }
    public string Name { get; set;}
    public string Description { get; set; }
    public virtual ICollection<EmploymentReview> EmploymentReviews { get; set; }

}
