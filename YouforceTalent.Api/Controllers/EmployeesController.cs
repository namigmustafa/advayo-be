using Microsoft.AspNetCore.Mvc;
using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Interfaces.Services;

namespace YouforceTalent.API.Controllers;

public class EmployeesController : BaseController
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);

        return FromResult(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeToCreate employeeDto)
    {
        var result = await _employeeService.CreateEmployee(employeeDto);

        return FromResult(result);
    }

    [HttpGet("employees-with-employment")]
    public async Task<IActionResult> EmployeesWithEmployment()
    {
        var employeesWithEmployment = await _employeeService.GetEmployeeWithEmployment();

        return FromResult(employeesWithEmployment);
    }
}
