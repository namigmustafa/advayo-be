using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.EntityConfigurations;

public class ReviewItemTypeConfiguration : IEntityTypeConfiguration<ReviewItemType>
{
    public void Configure(EntityTypeBuilder<ReviewItemType> builder)
    {
        builder.HasMany(r => r.ReviewItem)
               .WithOne(rt => rt.ReviewItemType)
               .HasForeignKey(x => x.ReviewItemTypeId);
    }
}
