namespace YouforceTalent.Application.Dtos;

public class ReviewItemDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool Active { get; set; }
    public ReviewItemTypeDto ReviewItemType { get; set; }
    public int ReviewItemTypeId { get; set; }
    public List<ReviewItemDataDto> ReviewItemData { get; set; }
}
