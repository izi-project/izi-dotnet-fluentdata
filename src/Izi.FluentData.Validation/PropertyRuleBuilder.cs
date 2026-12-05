namespace Izi.FluentData.Validation;

/// <summary>
/// Adds rules to one property. <typeparamref name="T"/> is the root type and <typeparamref name="TProperty"/> the property type.
/// </summary>
public sealed class PropertyRuleBuilder<T, TProperty>
{
    private readonly List<IValidator<TProperty>> _rules;
    private readonly Func<Validator<T>> _dependent;

    internal PropertyRuleBuilder(List<IValidator<TProperty>> rules, Func<Validator<T>> dependent)
    {
        _rules = rules;
        _dependent = dependent;
    }

    /// <summary>Adds a rule. Rules run in order and stop at the first failure.</summary>
    public PropertyRuleBuilder<T, TProperty> AddRule(IValidator<TProperty> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        _rules.Add(rule);
        return this;
    }

    /// <summary>Adds rules on the root object that only run when every rule of this property passed.</summary>
    public PropertyRuleBuilder<T, TProperty> WithDependent(Action<Validator<T>> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(_dependent());
        return this;
    }
}
