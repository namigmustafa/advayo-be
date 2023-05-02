namespace YouforceTalent.TenantData.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; }
    public int Parent { get; set; }
    public bool Active { get; set; }
}
