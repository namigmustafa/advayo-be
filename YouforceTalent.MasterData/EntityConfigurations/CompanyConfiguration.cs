using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using YouforceTalent.MasterData.Entities;

namespace YouforceTalent.MasterData.EntityConfigurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
    }
}