using AutoMapper;
using FluentValidation;
using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Extensions;
using YouforceTalent.Application.Interfaces.Services;
using YouforceTalent.Application.Utils;
using YouforceTalent.TenantData.Entities;
using YouforceTalent.TenantData.Interfaces.UnitOfWorks;

namespace YouforceTalent.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IMapper _mapper;
    private readonly ITenantUnitOfWork _tenantUnitOfWork;
    private readonly IValidator<EmployeeToCreate> _employeeToCreateValidator;

    public EmployeeService(ITenantUnitOfWork tenantUnitOfWork, IMapper mapper, IValidator<EmployeeToCreate> employeeToCreateValidator)
    {
        _mapper = mapper;
        _tenantUnitOfWork = tenantUnitOfWork;
        _employeeToCreateValidator = employeeToCreateValidator;
    }

    public async Task<Result<List<EmployeeDto>>> GetEmployeeWithEmployment()
    {
        var employeesWithEmployment = await _tenantUnitOfWork.EmployeeRepository.GetEmployeesWithEmployment();

        var employeesWithEmploymentDto = _mapper.Map<List<EmployeeDto>>(employeesWithEmployment);

        return Result.Success(employeesWithEmploymentDto);
    }

    public async Task<Result<EmployeeDto>> GetByIdAsync(int id)
    {
        var employee = await _tenantUnitOfWork.EmployeeRepository.GetByIdAsync(id);

        if(employee == null)
            return Result.Fail<EmployeeDto>(Errors.General.NotFound(nameof(Employee), id));

        var employeeDto = _mapper.Map<EmployeeDto>(employee);

        return Result.Success(employeeDto);
    }

    public async Task<Result> CreateEmployee(EmployeeToCreate employeeToCreate)
    {
        var validationResult = await _employeeToCreateValidator.ValidateAsync(employeeToCreate);
        if(!validationResult.IsValid)
        {
            return Result.Fail(Errors.General.ValidationError(nameof(EmployeeToCreate), validationResult.JoinErrorMessages()));
        }

        //This is just example

        return Result.Success();
    }
}
