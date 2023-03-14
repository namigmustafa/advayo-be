using YouforceTalent.Data.AppDbContext;
using YouforceTalent.Data.Interfaces.UnitOfWorks;

namespace YouforceTalent.Data.UnitOfWorks;

public class UnitOfWork : IUnitOfWork
{
    private readonly MasterDbContext _context;
    public UnitOfWork(MasterDbContext context)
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
