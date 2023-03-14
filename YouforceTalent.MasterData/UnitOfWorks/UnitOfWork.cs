using YouforceTalent.MasterData.AppDbContext;
using YouforceTalent.MasterData.Interfaces.UnitOfWorks;

namespace YouforceTalent.MasterData.UnitOfWorks;

internal class UnitOfWork : IUnitOfWork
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
