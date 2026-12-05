namespace Izi.FluentData.Transformer;

public sealed class PropertyRuleBuilder<TProperty>
{
    private readonly List<ITransformer<TProperty>> _rules;

    internal PropertyRuleBuilder(List<ITransformer<TProperty>> rules) => _rules = rules;

    public PropertyRuleBuilder<TProperty> AddRule(ITransformer<TProperty> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        _rules.Add(rule);
        return this;
    }
}