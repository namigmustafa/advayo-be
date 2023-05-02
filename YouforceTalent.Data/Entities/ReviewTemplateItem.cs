namespace YouforceTalent.TenantData.Entities;

public class ReviewTemplateItem : BaseEntity
{
    public int ReviewItemId { get; set; }
    public virtual ReviewItem ReviewItem { get; set; }
    public int ReviewTemplateId { get; set; }
    public virtual ReviewTemplate ReviewTemplate { get; set; }
}
