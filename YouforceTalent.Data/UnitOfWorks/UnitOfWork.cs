using YouforceTalent.Data.AppDbContext;
using YouforceTalent.Data.Interfaces.UnitOfWorks;

namespace YouforceTalent.Data.UnitOfWorks;

public class UnitOfWork : IUnitOfWork
{
    private readonly TenantDbContext _context;
    public UnitOfWork(TenantDbContext context)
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
