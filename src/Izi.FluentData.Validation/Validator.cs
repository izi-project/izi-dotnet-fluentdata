using System.Linq.Expressions;

namespace Izi.FluentData.Validation;

/// <summary>Base class for object validators. Declare rules in the constructor with <c>RuleFor</c>.</summary>
public class Validator<T> : IValidator<T>
{
    private readonly List<IValidator<T>> _validators = [];

    /// <summary>Starts the rules for a property, such as <c>RuleFor(x =&gt; x.Age)</c>.</summary>
    public PropertyRuleBuilder<T, TProperty> RuleFor<TProperty>(Expression<Func<T, TProperty>> selector)
    {
        var property = new PropertyValidator<T, TProperty>(selector);
        _validators.Add(property);
        return new PropertyRuleBuilder<T, TProperty>(property.Rules, () => property.Dependent);
    }

    /// <summary>
    /// Starts the rules for a <see cref="string"/> property, nullable or not, so string rules apply to both.
    /// </summary>
    public PropertyRuleBuilder<T, string> RuleFor(Expression<Func<T, string?>> selector)
    {
        var property = new PropertyValidator<T, string?>(selector);
        _validators.Add(property);
        return new PropertyRuleBuilder<T, string>(property.Rules!, () => property.Dependent);
    }

    /// <summary>
    /// Validates a child object with its own rules. A <see langword="null"/> child passes; add <c>NotNull()</c> to require it.
    /// </summary>
    public PropertyRuleBuilder<T, TProperty?> RuleFor<TProperty>(Expression<Func<T, TProperty?>> selector, Action<Validator<TProperty>> configure)
        where TProperty : class
    {
        ArgumentNullException.ThrowIfNull(configure);

        var nested = new Validator<TProperty>();
        configure(nested);

        var property = new PropertyValidator<T, TProperty?>(selector);
        property.Rules.Add(nested!);
        _validators.Add(property);
        return new PropertyRuleBuilder<T, TProperty?>(property.Rules, () => property.Dependent);
    }

    /// <summary>
    /// Validates every property and collects all errors. A <see langword="null"/> instance is valid.
    /// </summary>
    public ValueTask<ValidationResult> ValidateAsync(T instance, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (instance is null)
        {
            return new ValueTask<ValidationResult>(ValidationResult.Success());
        }

        List<ValidationError>? errors = null;

        for (var i = 0; i < _validators.Count; i++)
        {
            var pending = _validators[i].ValidateAsync(instance, cancellationToken);

            if (!pending.IsCompletedSuccessfully)
            {
                return ValidateSlowAsync(instance, pending, i, errors, cancellationToken);
            }

            if (!pending.Result.IsValid)
            {
                (errors ??= []).AddRange(pending.Result.Errors);
            }
        }

        return new ValueTask<ValidationResult>(errors is null ? ValidationResult.Success() : ValidationResult.Failure(errors));
    }

    private async ValueTask<ValidationResult> ValidateSlowAsync(T instance, ValueTask<ValidationResult> pending, int index, List<ValidationError>? errors, CancellationToken cancellationToken)
    {
        var result = await pending.ConfigureAwait(false);

        if (!result.IsValid)
        {
            (errors ??= []).AddRange(result.Errors);
        }

        for (var i = index + 1; i < _validators.Count; i++)
        {
            result = await _validators[i].ValidateAsync(instance, cancellationToken).ConfigureAwait(false);

            if (!result.IsValid)
            {
                (errors ??= []).AddRange(result.Errors);
            }
        }

        return errors is null ? ValidationResult.Success() : ValidationResult.Failure(errors);
    }
}
