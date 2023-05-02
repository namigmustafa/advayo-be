using Microsoft.EntityFrameworkCore;
using YouforceTalent.TenantData.AppDbContext;
using YouforceTalent.TenantData.Entities;
using YouforceTalent.TenantData.Interfaces.Repositories;

namespace YouforceTalent.TenantData.Repositoris;

public class EmployeeRepository : TenantGenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(TenantDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Employee>> GetEmployeesWithEmployment()
    {
        return await _context.Employees.Include(em => em.Employment).ToListAsync();
    }
}
