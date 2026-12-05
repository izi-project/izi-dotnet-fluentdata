namespace Izi.FluentData.Transformer.Rules;

internal static class RuleFactory
{
    public static TransformerRule<T> Create<T>(string ruleName, Func<T, T> transform) =>
        new(ruleName, (value, _) => new ValueTask<T>(transform(value)));
}
