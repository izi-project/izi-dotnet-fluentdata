namespace Izi.FluentData.Validation;

public interface IValidator<in T>
{
    ValueTask<ValidationResult> ValidateAsync(T value, CancellationToken cancellationToken = default);
}
