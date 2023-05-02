namespace YouforceTalent.TenantData.Entities;

public class EmploymentReview : BaseEntity
{
    public int ReviewTemplateId { get; set; }
    public int EmploymentId { get; set; }
    public int TermId { get; set; }
    public int EmploymentReviewStatusId { get; set; }
    public virtual ReviewTemplate ReviewTemplate { get; set; }
    public virtual Employment Employment { get; set; }
    public virtual Term Term { get; set; }
    public virtual EmploymentReviewStatus EmploymentReviewStatus { get; set; }
}
