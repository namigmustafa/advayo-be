using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YouforceTalent.Data.Entities;

namespace YouforceTalent.Data.Seeds;

public class EmployeeSeed : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasData(new Employee
        {
            Name = "Micha",
        });
    }
}
