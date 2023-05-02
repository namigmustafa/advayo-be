using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Utils;

namespace YouforceTalent.Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<Result<List<EmployeeDto>>> GetEmployeeWithEmployment();
    Task<Result<EmployeeDto>> GetByIdAsync(int id);
    Task<Result> CreateEmployee(EmployeeToCreate employeeToCreate);
}
