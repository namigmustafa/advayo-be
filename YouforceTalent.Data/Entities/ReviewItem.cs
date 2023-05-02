namespace YouforceTalent.TenantData.Entities;

public class ReviewItem : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public bool Active { get; set; }
    public int ReviewItemTypeId { get; set; }
    public ReviewItemType ReviewItemType { get; set; }
    public virtual ICollection<ReviewItemData> ReviewItemData { get; set; }
    public virtual ICollection<ReviewTemplateItem> ReviewTemplateItems { get; set; }
}
