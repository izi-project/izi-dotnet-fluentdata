using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

public static class DefaultRules
{
    public static TransformerRule<T> DefaultIf<T>(Func<T, bool> predicate, T defaultValue)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return RuleFactory.Create<T>("DEFAULT_IF", v => predicate(v) ? defaultValue : v);
    }

    public static TransformerRule<T> DefaultIfNull<T>(T defaultValue) =>
        RuleFactory.Create<T>("DEFAULT_IF_NULL", v => v is null ? defaultValue : v);

    public static TransformerRule<T> DefaultIfDefault<T>(T defaultValue) =>
        RuleFactory.Create<T>("DEFAULT_IF_DEFAULT", v => EqualityComparer<T>.Default.Equals(v, default!) ? defaultValue : v);

    public static TransformerRule<T> DefaultIfMinValue<T>(T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        RuleFactory.Create<T>("DEFAULT_IF_MIN_VALUE", v => v.Equals(T.MinValue) ? defaultValue : v);

    public static TransformerRule<T> DefaultIfMaxValue<T>(T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        RuleFactory.Create<T>("DEFAULT_IF_MAX_VALUE", v => v.Equals(T.MaxValue) ? defaultValue : v);
}
