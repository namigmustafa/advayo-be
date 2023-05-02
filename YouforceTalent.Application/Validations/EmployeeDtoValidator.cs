using FluentValidation;
using YouforceTalent.Application.Dtos;

namespace YouforceTalent.Application.Validations;

public class EmployeeDtoValidator : AbstractValidator<EmployeeDto>
{
	public EmployeeDtoValidator()
	{
		RuleFor(x => x.Name)
			.NotNull().WithMessage("{PropertyName} is required.")
			.NotEmpty().WithMessage("{PropertyName} can not be empty.");

        RuleFor(x => x.Surname)
            .NotNull().WithMessage("{PropertyName} is required.")
            .NotEmpty().WithMessage("{PropertyName} can not be empty.");
    }
}
