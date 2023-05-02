using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Interfaces.Repositories;
using YouforceTalent.TenantData.Interfaces.UnitOfWorks;
using YouforceTalent.TenantData.Repositoris;

namespace YouforceTalent.TenantData.UnitOfWorks;

public class TenantUnitOfWork : ITenantUnitOfWork
{
    private readonly TenantDbContext _context;
    private IEmployeeRepository _employeeRepository;
    private IReviewItemRepository _questionRepository;
    private IEmploymentReviewRepository _employmentReviewRepository;

    public TenantUnitOfWork(TenantDbContext context)
    {
        _context = context;
    }

    public IEmployeeRepository EmployeeRepository => _employeeRepository ??= new EmployeeRepository(_context);

    public IReviewItemRepository ReviewItemRepository => _questionRepository ??= new ReviewItemRepository(_context);

    public IEmploymentReviewRepository EmploymentReviewRepository => _employmentReviewRepository ??= new EmploymentReviewRepository(_context);

    public void Commit()
    {
        _context.SaveChanges();
    }

    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
    }
}
