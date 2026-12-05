namespace Izi.FluentData.Validation;

public sealed class PropertyRuleBuilder<T, TProperty>
{
    private readonly List<IValidator<TProperty>> _rules;
    private readonly Func<Validator<T>> _dependent;

    internal PropertyRuleBuilder(List<IValidator<TProperty>> rules, Func<Validator<T>> dependent)
    {
        _rules = rules;
        _dependent = dependent;
    }

    public PropertyRuleBuilder<T, TProperty> AddRule(IValidator<TProperty> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        _rules.Add(rule);
        return this;
    }

    public PropertyRuleBuilder<T, TProperty> WithDependent(Action<Validator<T>> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(_dependent());
        return this;
    }
}
