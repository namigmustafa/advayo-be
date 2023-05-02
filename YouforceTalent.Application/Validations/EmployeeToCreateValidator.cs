using FluentValidation;
using YouforceTalent.Application.Dtos;

namespace YouforceTalent.Application.Validations;

public class EmployeeToCreateValidator : AbstractValidator<EmployeeToCreate>
{
    public EmployeeToCreateValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
    }
}

