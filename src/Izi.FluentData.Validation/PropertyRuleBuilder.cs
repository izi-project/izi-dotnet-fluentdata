namespace Izi.FluentData.Validation;

public sealed class PropertyRuleBuilder<T, TProperty>
{
    private readonly List<IValidator<TProperty>> _rules;
    private readonly IPropertyValidator<T> _property;

    internal PropertyRuleBuilder(List<IValidator<TProperty>> rules, IPropertyValidator<T> property)
    {
        _rules = rules;
        _property = property;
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
        configure(_property.Dependent);
        return this;
    }
}
