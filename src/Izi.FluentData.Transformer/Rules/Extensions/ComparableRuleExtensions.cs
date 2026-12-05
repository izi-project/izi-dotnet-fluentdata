namespace Izi.FluentData.Transformer.Rules.Extensions;

public static class ComparableRuleExtensions
{
    public static PropertyRuleBuilder<T> Clamp<T>(this PropertyRuleBuilder<T> builder, T min, T max) where T : IComparable<T> =>
        builder.AddRule(ComparableRules.Clamp<T>(min, max));
}
