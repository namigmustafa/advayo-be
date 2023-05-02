using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.EntityConfigurations;

public class ReviewTemplateItemConfiguration : IEntityTypeConfiguration<ReviewTemplateItem>
{
    public void Configure(EntityTypeBuilder<ReviewTemplateItem> builder)
    {
        builder.HasOne(rti => rti.ReviewItem).WithMany(rt => rt.ReviewTemplateItems).HasForeignKey(rti => rti.ReviewItemId);
        builder.HasOne(rti => rti.ReviewTemplate).WithMany(rt => rt.ReviewTemplateItems).HasForeignKey(rti => rti.ReviewTemplateId);
    }
}
