using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Seeds;

public class ReviewTemplateSeed : IEntityTypeConfiguration<ReviewTemplate>
{
    public void Configure(EntityTypeBuilder<ReviewTemplate> builder)
    {
        builder.HasData(new ReviewTemplate
        {
            Id = 1,
            Name = "DEFAULT",
            Cycle = 4,
            Active = true,
            CreateDate= DateTime.UtcNow,
            UpdateDate= DateTime.UtcNow
        });
    }
}
