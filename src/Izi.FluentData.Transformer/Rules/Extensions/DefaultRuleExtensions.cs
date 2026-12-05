using System.Numerics;

namespace Izi.FluentData.Transformer.Rules.Extensions;

public static class DefaultRuleExtensions
{
    public static PropertyRuleBuilder<T> DefaultIf<T>(this PropertyRuleBuilder<T> builder, Func<T, bool> predicate, T defaultValue) =>
        builder.AddRule(DefaultRules.DefaultIf<T>(predicate, defaultValue));

    public static PropertyRuleBuilder<T> DefaultIfNull<T>(this PropertyRuleBuilder<T> builder, T defaultValue) =>
        builder.AddRule(DefaultRules.DefaultIfNull<T>(defaultValue));

    public static PropertyRuleBuilder<T> DefaultIfDefault<T>(this PropertyRuleBuilder<T> builder, T defaultValue) =>
        builder.AddRule(DefaultRules.DefaultIfDefault<T>(defaultValue));

    public static PropertyRuleBuilder<T> DefaultIfMinValue<T>(this PropertyRuleBuilder<T> builder, T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        builder.AddRule(DefaultRules.DefaultIfMinValue<T>(defaultValue));

    public static PropertyRuleBuilder<T> DefaultIfMaxValue<T>(this PropertyRuleBuilder<T> builder, T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        builder.AddRule(DefaultRules.DefaultIfMaxValue<T>(defaultValue));
}
