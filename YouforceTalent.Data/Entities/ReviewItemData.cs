namespace YouforceTalent.TenantData.Entities;

public class ReviewItemData : BaseEntity
{
    public int ReviewItemId { get; set; }
    public string Value { get; set; }
    public int OrderBy { get; set; }
    public bool Active { get; set; }
    public virtual ReviewItem ReviewItem { get; set; }
}
