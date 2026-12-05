using System.Linq.Expressions;
using System.Reflection;

namespace Izi.FluentData.Validation;

internal interface IPropertyValidator<T>
{
    Validator<T> Dependent { get; }
}

internal sealed class PropertyValidator<T, TProperty> : IValidator<T>, IPropertyValidator<T>
{
    private readonly string _propertyName;
    private readonly Func<T, TProperty> _getter;
    private Validator<T>? _dependent;

    internal List<IValidator<TProperty>> Rules { get; } = [];

    public Validator<T> Dependent => _dependent ??= new Validator<T>();

    public PropertyValidator(Expression<Func<T, TProperty>> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);

        if (selector.Body is not MemberExpression { Member: PropertyInfo or FieldInfo } member || member.Expression != selector.Parameters[0])
        {
            throw new ArgumentException($"'{selector}' must be a direct property or field access, such as x => x.Name.", nameof(selector));
        }

        _propertyName = member.Member.Name;
        _getter = CreateGetter(selector, member);
    }

    public ValueTask<ValidationResult> ValidateAsync(T instance, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var value = _getter(instance);

        for (var i = 0; i < Rules.Count; i++)
        {
            var pending = Rules[i].ValidateAsync(value, cancellationToken);

            if (!pending.IsCompletedSuccessfully)
            {
                return ValidateSlowAsync(instance, value, pending, i, cancellationToken);
            }

            if (!pending.Result.IsValid)
            {
                return new ValueTask<ValidationResult>(AddPropertyName(pending.Result));
            }
        }

        return _dependent is null
            ? new ValueTask<ValidationResult>(ValidationResult.Success())
            : _dependent.ValidateAsync(instance, cancellationToken);
    }

    private async ValueTask<ValidationResult> ValidateSlowAsync(T instance, TProperty value, ValueTask<ValidationResult> pending, int index, CancellationToken cancellationToken)
    {
        var result = await pending.ConfigureAwait(false);

        for (var i = index + 1; result.IsValid && i < Rules.Count; i++)
        {
            result = await Rules[i].ValidateAsync(value, cancellationToken).ConfigureAwait(false);
        }

        if (!result.IsValid)
        {
            return AddPropertyName(result);
        }

        return _dependent is null
            ? result
            : await _dependent.ValidateAsync(instance, cancellationToken).ConfigureAwait(false);
    }

    private ValidationResult AddPropertyName(ValidationResult result)
    {
        var errors = new ValidationError[result.Errors.Count];

        for (var i = 0; i < errors.Length; i++)
        {
            var error = result.Errors[i];
            errors[i] = error with { PropertyName = string.IsNullOrEmpty(error.PropertyName) ? _propertyName : $"{_propertyName}.{error.PropertyName}" };
        }

        return ValidationResult.Failure(errors);
    }

    private static Func<T, TProperty> CreateGetter(Expression<Func<T, TProperty>> selector, MemberExpression member)
    {
        if (!typeof(T).IsValueType && member.Member is PropertyInfo { GetMethod: { } getMethod })
        {
            return getMethod.CreateDelegate<Func<T, TProperty>>();
        }

        return selector.Compile();
    }
}
