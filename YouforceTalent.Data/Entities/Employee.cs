namespace YouforceTalent.TenantData.Entities;

public class Employee : BaseEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public bool Active { get; set; }
    public ICollection<Employment> Employment { get; set; }
}
