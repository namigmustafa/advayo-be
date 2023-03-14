using Microsoft.EntityFrameworkCore;
using System.Reflection;
using YouforceTalent.MasterData.Entities;

namespace YouforceTalent.MasterData.AppDbContext;
public class MasterDbContext : DbContext
{
    public MasterDbContext(DbContextOptions<MasterDbContext> contextOptions) : base(contextOptions) { }
    public DbSet<Company> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
