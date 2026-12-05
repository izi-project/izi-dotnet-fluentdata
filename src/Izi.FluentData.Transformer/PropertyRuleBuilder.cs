namespace Izi.FluentData.Transformer;

/// <summary>
/// Adds rules to one property. Returned by <see cref="Transformer{T}.RuleFor{TProperty}(System.Linq.Expressions.Expression{System.Func{T, TProperty}})"/>.
/// </summary>
public sealed class PropertyRuleBuilder<TProperty>
{
    private readonly List<ITransformer<TProperty>> _rules;

    internal PropertyRuleBuilder(List<ITransformer<TProperty>> rules) => _rules = rules;

    /// <summary>Adds a rule. Rules run in the order they are added.</summary>
    public PropertyRuleBuilder<TProperty> AddRule(ITransformer<TProperty> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        _rules.Add(rule);
        return this;
    }
}