using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Seeds;

public class EmployeeSeed : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasData(new Employee
        {
            Id= 1,
            Name = "Micha",
        });
    }
}
