using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

public static class DefaultRules
{
    public static PropertyRuleBuilder<T> DefaultIf<T>(this PropertyRuleBuilder<T> builder, Func<T, bool> predicate, T defaultValue)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return RuleFactory.Add(builder, "DEFAULT_IF", v => predicate(v) ? defaultValue : v);
    }

    public static PropertyRuleBuilder<T> DefaultIfNull<T>(this PropertyRuleBuilder<T> builder, T defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_NULL", v => v is null ? defaultValue : v);

    public static PropertyRuleBuilder<T> DefaultIfDefault<T>(this PropertyRuleBuilder<T> builder, T defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_DEFAULT", v => EqualityComparer<T>.Default.Equals(v, default!) ? defaultValue : v);

    public static PropertyRuleBuilder<T> DefaultIfMinValue<T>(this PropertyRuleBuilder<T> builder, T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        RuleFactory.Add(builder, "DEFAULT_IF_MIN_VALUE", v => v.Equals(T.MinValue) ? defaultValue : v);

    public static PropertyRuleBuilder<T> DefaultIfMaxValue<T>(this PropertyRuleBuilder<T> builder, T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        RuleFactory.Add(builder, "DEFAULT_IF_MAX_VALUE", v => v.Equals(T.MaxValue) ? defaultValue : v);
}
