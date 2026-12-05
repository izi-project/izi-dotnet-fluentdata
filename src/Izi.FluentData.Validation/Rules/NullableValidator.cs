namespace Izi.FluentData.Validation.Rules;

internal sealed class NullableValidator<T>(IValidator<T> rule) : IValidator<T?> where T : struct
{
    public ValueTask<ValidationResult> ValidateAsync(T? value, CancellationToken cancellationToken = default) =>
        value.HasValue
            ? rule.ValidateAsync(value.GetValueOrDefault(), cancellationToken)
            : new ValueTask<ValidationResult>(ValidationResult.Success());
}
