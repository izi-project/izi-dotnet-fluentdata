namespace Izi.FluentData.Transformer.Rules.Extensions;

/// <summary>Builder extensions for <see cref="ComparableRules"/>.</summary>
public static class ComparableRuleExtensions
{
    /// <summary>Keeps the value between <paramref name="min"/> and <paramref name="max"/>. Null stays null.</summary>
    public static PropertyRuleBuilder<T> Clamp<T>(this PropertyRuleBuilder<T> builder, T min, T max) where T : IComparable<T> =>
        builder.AddRule(ComparableRules.Clamp<T>(min, max));
}
