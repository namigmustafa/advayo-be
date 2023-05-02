using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.EntityConfigurations;

public class QuestionConfiguration : IEntityTypeConfiguration<ReviewItem>
{
    public void Configure(EntityTypeBuilder<ReviewItem> builder)
    {
        builder.HasMany(r => r.ReviewItemData).WithOne(rd => rd.ReviewItem).HasForeignKey(rt => rt.ReviewItemId);
    }
}

