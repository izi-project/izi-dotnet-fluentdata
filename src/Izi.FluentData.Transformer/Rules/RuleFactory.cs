namespace Izi.FluentData.Transformer.Rules;

/// <summary>Creates rules from simple synchronous functions.</summary>
internal static class RuleFactory
{
    /// <summary>Creates a named synchronous rule from <paramref name="transform"/>.</summary>
    public static TransformerRule<T> Create<T>(string ruleName, Func<T, T> transform) =>
        new(ruleName, (value, _) => new ValueTask<T>(transform(value)));
}
