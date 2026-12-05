namespace Izi.FluentData.Validation;

public sealed class ValidationResult
{
    public static ValidationResult Success { get; } = new([]);

    public IReadOnlyList<ValidationError> Errors { get; }

    public bool IsValid => Errors.Count == 0;

    private ValidationResult(IReadOnlyList<ValidationError> errors) => Errors = errors;

    public static ValidationResult Failure(IReadOnlyList<ValidationError> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return errors.Count == 0 ? Success : new ValidationResult(errors);
    }

    public static ValidationResult Failure(ValidationError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ValidationResult([error]);
    }
}
