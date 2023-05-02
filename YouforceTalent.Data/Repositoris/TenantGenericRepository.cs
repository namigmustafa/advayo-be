using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Interfaces.Repositories;

namespace YouforceTalent.TenantData.Repositoris;

public class TenantGenericRepository<T> : ITenantGenericRepository<T> where T : class
{
    protected readonly TenantDbContext _context;
    private readonly DbSet<T> _dbSet;

    public TenantGenericRepository(TenantDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _dbSet.AddRangeAsync(entities);
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression)
    {
        return await _dbSet.AnyAsync(expression);
    }

    public async Task<IEnumerable<T>> GetAll()
    {
        return await _dbSet.AsNoTracking().ToArrayAsync();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    public void RemoveRange(IEnumerable<T> entities)
    {
        _dbSet.RemoveRange(entities);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    internal IQueryable<T> Select(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Where(expression);
    }
}
