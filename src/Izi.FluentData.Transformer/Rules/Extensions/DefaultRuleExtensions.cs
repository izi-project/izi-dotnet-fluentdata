using System.Numerics;

namespace Izi.FluentData.Transformer.Rules.Extensions;

/// <summary>Builder extensions for <see cref="DefaultRules"/>.</summary>
public static class DefaultRuleExtensions
{
    /// <summary>Replaces the value with <paramref name="defaultValue"/> when <paramref name="predicate"/> returns true.</summary>
    public static PropertyRuleBuilder<T> DefaultIf<T>(this PropertyRuleBuilder<T> builder, Func<T, bool> predicate, T defaultValue) =>
        builder.AddRule(DefaultRules.DefaultIf<T>(predicate, defaultValue));

    /// <summary>Replaces null with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<T> DefaultIfNull<T>(this PropertyRuleBuilder<T> builder, T defaultValue) =>
        builder.AddRule(DefaultRules.DefaultIfNull<T>(defaultValue));

    /// <summary>Replaces the type default (such as 0 or Guid.Empty) with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<T> DefaultIfDefault<T>(this PropertyRuleBuilder<T> builder, T defaultValue) =>
        builder.AddRule(DefaultRules.DefaultIfDefault<T>(defaultValue));

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<T> DefaultIfMinValue<T>(this PropertyRuleBuilder<T> builder, T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        builder.AddRule(DefaultRules.DefaultIfMinValue<T>(defaultValue));

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<T> DefaultIfMaxValue<T>(this PropertyRuleBuilder<T> builder, T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        builder.AddRule(DefaultRules.DefaultIfMaxValue<T>(defaultValue));
}
