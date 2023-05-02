using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.Application.Dtos;

public class ReviewTemplateItemDto
{
    public int ReviewItemId { get; set; }
    public virtual ReviewItemDto ReviewItem { get; set; }
    public int ReviewTemplateId { get; set; }
    public virtual ReviewTemplateDto ReviewTemplate { get; set; }
}
