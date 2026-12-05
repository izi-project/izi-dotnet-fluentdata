namespace Izi.FluentData.Validation;

/// <summary>A single validation failure.</summary>
/// <param name="PropertyName">The full property path, such as <c>Address.City</c>.</param>
/// <param name="RuleName">The rule that failed, such as <c>NOT_EMPTY</c>.</param>
/// <param name="Message">The error message.</param>
public sealed record ValidationError(string? PropertyName, string? RuleName, string Message)
{
    /// <summary>Formats the error as <c>[PropertyName][RuleName]: Message</c>.</summary>
    public override string ToString()
    {
        var prefix = (string.IsNullOrEmpty(PropertyName) ? "" : $"[{PropertyName}]")
                   + (string.IsNullOrEmpty(RuleName) ? "" : $"[{RuleName}]");
        return prefix.Length == 0 ? Message : $"{prefix}: {Message}";
    }
}

/// <summary>The result of a validation: valid, or a list of errors.</summary>
public sealed class ValidationResult
{
    private static readonly ValidationResult SuccessResult = new([]);

    /// <summary>The errors. Empty when the value is valid.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary><see langword="true"/> when there are no errors.</summary>
    public bool IsValid => Errors.Count == 0;

    private ValidationResult(IReadOnlyList<ValidationError> errors) => Errors = errors;

    /// <summary>Returns the shared valid result. It does not allocate.</summary>
    public static ValidationResult Success()
    {
        return SuccessResult;
    }

    /// <summary>
    /// Creates a result with <paramref name="errors"/>. An empty list returns <see cref="Success"/>.
    /// </summary>
    public static ValidationResult Failure(IReadOnlyList<ValidationError> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return errors.Count == 0 ? Success() : new ValidationResult(errors);
    }

    /// <summary>Creates a result with a single error.</summary>
    public static ValidationResult Failure(ValidationError error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ValidationResult([error]);
    }
}