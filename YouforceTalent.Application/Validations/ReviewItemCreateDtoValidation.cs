using FluentValidation;
using YouforceTalent.Application.Dtos;

namespace YouforceTalent.Application.Validations;

public class ReviewItemCreateDtoValidation : AbstractValidator<ReviewItemCreateDto>
{
    public ReviewItemCreateDtoValidation()
    {
        RuleFor(x => x.Title).NotEmpty().NotNull();
        RuleFor(x => x.Description).NotEmpty().NotNull();
        RuleFor(x => x.ReviewItemTypeId).NotEmpty().NotNull().GreaterThan(0);
    }
}
