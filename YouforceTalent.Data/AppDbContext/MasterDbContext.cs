using Microsoft.EntityFrameworkCore;
using System.Reflection;
using YouforceTalent.Data.Entities;

namespace YouforceTalent.Data.AppDbContext;

public class MasterDbContext : DbContext
{
    public MasterDbContext(DbContextOptions<MasterDbContext> contextOptions) : base(contextOptions) { }

    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
