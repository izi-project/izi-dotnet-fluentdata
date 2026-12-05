namespace Izi.FluentData.Transformer.Rules;

internal static class RuleFactory
{
    public static PropertyRuleBuilder<T> Add<T>(PropertyRuleBuilder<T> builder, string ruleName, Func<T, T> transform)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.AddRule(new TransformerRule<T>(ruleName, (value, _) => new ValueTask<T>(transform(value))));
    }
}
