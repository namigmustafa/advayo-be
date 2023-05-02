namespace YouforceTalent.TenantData.Entities;

public class ReviewTemplate : BaseEntity
{
    public string Name { get; set; }
    public int Cycle { get; set; }
    public bool Active { get; set; }
    public virtual ICollection<EmploymentReview> EmploymentReviews { get; set; }
    public virtual ICollection<ReviewTemplateItem> ReviewTemplateItems { get; set; }
}
