using YouforceTalent.MasterData.AppDbContext;
using YouforceTalent.MasterData.Interfaces.UnitOfWorks;

namespace YouforceTalent.MasterData.UnitOfWorks;

internal class MasterUnitOfWork : IMasterUnitOfWork
{
    private readonly MasterDbContext _context;
    public MasterUnitOfWork(MasterDbContext context)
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
