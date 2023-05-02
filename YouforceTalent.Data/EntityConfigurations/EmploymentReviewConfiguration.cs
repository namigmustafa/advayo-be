using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.EntityConfigurations;

public class EmploymentReviewConfiguration : IEntityTypeConfiguration<EmploymentReview>
{
    public void Configure(EntityTypeBuilder<EmploymentReview> builder)
    {
        builder.HasOne(er => er.Employment).WithMany(e => e.EmploymentReviews).HasForeignKey(er => er.EmploymentId);
        builder.HasOne(er => er.ReviewTemplate).WithMany(rt => rt.EmploymentReviews).HasForeignKey(rt => rt.ReviewTemplateId);
        builder.HasOne(er => er.Employment).WithMany(rt => rt.EmploymentReviews).HasForeignKey(rt => rt.EmploymentId);
        builder.HasOne(er => er.EmploymentReviewStatus).WithMany(rt => rt.EmploymentReviews).HasForeignKey(rt => rt.EmploymentReviewStatusId);
    }
}