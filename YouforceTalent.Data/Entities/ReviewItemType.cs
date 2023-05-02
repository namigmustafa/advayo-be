namespace YouforceTalent.TenantData.Entities;

public class ReviewItemType
{
    public int Id { get; set; }
    public string Text { get; set; }
    public virtual ICollection<ReviewItem> ReviewItem { get; set; }
}
