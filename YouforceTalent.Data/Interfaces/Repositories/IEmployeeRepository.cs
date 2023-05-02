using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.TenantData.Interfaces.Repositories;

public interface IEmployeeRepository : ITenantGenericRepository<Employee>
{
    Task<IEnumerable<Employee>> GetEmployeesWithEmployment();
}
