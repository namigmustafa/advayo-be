using FluentValidation.Results;

namespace YouforceTalent.Application.Extensions;

public static class ValidationResultExtensions
{
    public static string JoinErrorMessages(this ValidationResult result)
    {
        return string.Join(';', result.Errors.Select(e => e.ErrorMessage).ToArray());
    }
}
