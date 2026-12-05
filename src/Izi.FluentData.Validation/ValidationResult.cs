namespace Izi.FluentData.Validation;

public sealed record ValidationError(string? PropertyName, string? RuleName, string Message)
{
    public override string ToString()
    {
        var prefix = (string.IsNullOrEmpty(PropertyName) ? "" : $"[{PropertyName}]")
                   + (string.IsNullOrEmpty(RuleName) ? "" : $"[{RuleName}]");
        return prefix.Length == 0 ? Message : $"{prefix}: {Message}";
    }
}

public sealed class ValidationResult
{
    private static readonly ValidationResult SuccessResult = new([]);

    public IReadOnlyList<ValidationError> Errors { get; }

    public bool IsValid => Errors.Count == 0;

    private ValidationResult(IReadOnlyList<ValidationError> errors) => Errors = errors;

    public static ValidationResult Success()
    {
        return SuccessResult;
    }

    public static ValidationResult Failure(IReadOnlyList<ValidationError> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return errors.Count == 0 ? Success() : new ValidationResult(errors);
    }

    public static ValidationResult Failure(ValidationError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ValidationResult([error]);
    }
}