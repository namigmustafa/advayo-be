using Microsoft.EntityFrameworkCore;
using System.Reflection;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.AppDbContext;

public class TenantDbContext : DbContext
{
    public TenantDbContext(DbContextOptions<TenantDbContext> contextOptions) : base(contextOptions) { }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Employment> Employments { get; set; }
    public DbSet<ReviewItem> ReviewItems { get; set; }
    public DbSet<ReviewItemData> ReviewItemData { get; set; }
    public DbSet<ReviewTemplate> ReviewTemplates { get; set; }
    public DbSet<ReviewTemplateItem> ReviewTemplateItems { get; set; }
    public DbSet<ReviewItemType> ReviewItemTypes { get; set; }
    public DbSet<EmploymentReview> EmploymentReviews { get; set; }
    public DbSet<EmploymentReviewStatus> EmploymentReviewStatus { get; set; }
    public DbSet<EmploymentReviewStatusHistory> EmploymentReviewStatusHistory { get; set; }
    public DbSet<Term> Terms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
