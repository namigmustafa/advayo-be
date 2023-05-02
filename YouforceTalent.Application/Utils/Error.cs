namespace YouforceTalent.Application.Utils;

public sealed class Error
{
    public string Code { get; }
    public string Message { get; }

    internal Error(string code, string message)
    {
        Code = code;
        Message = message;
    }
}

public static class Errors
{
    public const string NOT_FOUND_ERROR = "entity.not.found";
    public const string VALIDATION_ERROR = "validation.error";
    public const string GENERAL_ERROR = "general.error";

    public static class General
    {
        public static Error NotFound(string entityName, int id) => new(NOT_FOUND_ERROR, $"{entityName} not found({id}).");
        public static Error ValidationError(string entityName, string validationErrorMessages) => new(VALIDATION_ERROR, validationErrorMessages);
        public static Error GeneralError(string errorMessage) => new(GENERAL_ERROR, "Something went wrong!");
    }
}
