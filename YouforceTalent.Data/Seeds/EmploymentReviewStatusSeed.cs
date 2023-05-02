using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Seeds;

public class EmploymentReviewStatusSeed : IEntityTypeConfiguration<EmploymentReviewStatus>
{
    public void Configure(EntityTypeBuilder<EmploymentReviewStatus> builder)
    {
        builder.HasData(
            new EmploymentReviewStatus { Id = 1, Description = "First review meeting started", Name = "First Review"},
            new EmploymentReviewStatus { Id = 2, Description = "First review meeting completed", Name = "First Review" },
            new EmploymentReviewStatus { Id = 3, Description = "Second review meeting started", Name = "Second Review" },
            new EmploymentReviewStatus { Id = 4, Description = "Second review meeting completed", Name = "Second Review" },
            new EmploymentReviewStatus { Id = 5, Description = "Third review meeting started", Name = "Third Review" },
            new EmploymentReviewStatus { Id = 6, Description = "Third review meeting completed" , Name = "Third Review" },
            new EmploymentReviewStatus { Id = 7, Description = "Fourth review meeting started", Name = "Forth Review" },
            new EmploymentReviewStatus { Id = 8, Description = "Fourth review meeting completed" , Name = "Forth Review" });
    }
}
