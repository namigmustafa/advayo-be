using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using YouforceTalent.MasterData.Entities;

namespace YouforceTalent.MasterData.Seeds;

internal class CompanySeed : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasData(new Company
        {
            Name = "Visma",
        });
    }
}
