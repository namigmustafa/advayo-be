using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Interfaces.UnitOfWorks;

namespace YouforceTalent.TenantData.UnitOfWorks;

public class TenantUnitOfWork : ITenantUnitOfWork
{
    private readonly TenantDbContext _context;
    public TenantUnitOfWork(TenantDbContext context)
    {
        _context = context;
    }

    public void Commit()
    {
        _context.SaveChanges();
    }

    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
    }
}
