namespace Izi.FluentData.Validation;

/// <summary>
/// A single validation check built from a predicate. Exceptions from the predicate are not caught.
/// </summary>
public sealed class ValidatorRule<T> : IValidator<T>
{
    private readonly string? _ruleName;
    private readonly Func<T, CancellationToken, ValueTask<bool>> _predicate;
    private readonly Func<T, string> _message;

    /// <summary>The rule name shown in errors, such as <c>NOT_EMPTY</c>.</summary>
    public string? RuleName => _ruleName;

    /// <summary>Creates a rule with a fixed message.</summary>
    public ValidatorRule(string? ruleName, Func<T, CancellationToken, ValueTask<bool>> predicate, string message) : this(ruleName, predicate, _ => message)
    {
        ArgumentNullException.ThrowIfNull(message);
    }

    /// <summary>Creates a rule with a message built from the failing value.</summary>
    public ValidatorRule(string? ruleName, Func<T, CancellationToken, ValueTask<bool>> predicate, Func<T, string> message)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(message);
        _ruleName = ruleName;
        _predicate = predicate;
        _message = message;
    }

    /// <inheritdoc/>
    public ValueTask<ValidationResult> ValidateAsync(T value, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var pending = _predicate(value, cancellationToken);

        // Fast path: no async state machine when the predicate finished synchronously.
        if (pending.IsCompletedSuccessfully)
        {
            return new ValueTask<ValidationResult>(pending.Result ? ValidationResult.Success() : Fail(value));
        }

        return ValidateSlowAsync(value, pending);
    }

    private async ValueTask<ValidationResult> ValidateSlowAsync(T value, ValueTask<bool> pending)
    {
        return await pending.ConfigureAwait(false) ? ValidationResult.Success() : Fail(value);
    }

    private ValidationResult Fail(T value)
    {
        return ValidationResult.Failure(new ValidationError(null, _ruleName, _message(value)));
    }
}