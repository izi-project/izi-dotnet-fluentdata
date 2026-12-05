namespace Izi.FluentData.Validation;

/// <summary>Validates a value of type <typeparamref name="T"/>.</summary>
public interface IValidator<in T>
{
    /// <summary>Validates <paramref name="value"/> and returns the result.</summary>
    ValueTask<ValidationResult> ValidateAsync(T value, CancellationToken cancellationToken = default);
}