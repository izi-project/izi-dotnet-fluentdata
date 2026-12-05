namespace Izi.FluentData.Validation;

public sealed class ValidatorRule<T> : IValidator<T>
{
    private readonly string? _ruleName;
    private readonly Func<T, CancellationToken, ValueTask<bool>> _predicate;
    private readonly Func<T, string> _message;

    public string? RuleName => _ruleName;

    public ValidatorRule(string? ruleName, Func<T, CancellationToken, ValueTask<bool>> predicate, string message)
        : this(ruleName, predicate, _ => message)
    {
        ArgumentNullException.ThrowIfNull(message);
    }

    public ValidatorRule(string? ruleName, Func<T, CancellationToken, ValueTask<bool>> predicate, Func<T, string> message)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(message);
        _ruleName = ruleName;
        _predicate = predicate;
        _message = message;
    }

    public ValueTask<ValidationResult> ValidateAsync(T value, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var pending = _predicate(value, cancellationToken);

        if (pending.IsCompletedSuccessfully)
        {
            return new ValueTask<ValidationResult>(pending.Result ? ValidationResult.Success : Fail(value));
        }

        return ValidateSlowAsync(value, pending);
    }

    private async ValueTask<ValidationResult> ValidateSlowAsync(T value, ValueTask<bool> pending) =>
        await pending.ConfigureAwait(false) ? ValidationResult.Success : Fail(value);

    private ValidationResult Fail(T value) =>
        ValidationResult.Failure(new ValidationError(null, _ruleName, _message(value)) { AttemptedValue = value });
}
