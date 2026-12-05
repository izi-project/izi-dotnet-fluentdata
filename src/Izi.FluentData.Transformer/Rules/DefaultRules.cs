using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

/// <summary>Rules that replace a value with a default.</summary>
public static class DefaultRules
{
    /// <summary>Replaces the value with <paramref name="defaultValue"/> when <paramref name="predicate"/> returns true.</summary>
    public static TransformerRule<T> DefaultIf<T>(Func<T, bool> predicate, T defaultValue)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return RuleFactory.Create<T>("DEFAULT_IF", v => predicate(v) ? defaultValue : v);
    }

    /// <summary>Replaces null with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<T> DefaultIfNull<T>(T defaultValue) =>
        RuleFactory.Create<T>("DEFAULT_IF_NULL", v => v is null ? defaultValue : v);

    /// <summary>Replaces the type default (such as 0 or Guid.Empty) with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<T> DefaultIfDefault<T>(T defaultValue) =>
        RuleFactory.Create<T>("DEFAULT_IF_DEFAULT", v => EqualityComparer<T>.Default.Equals(v, default!) ? defaultValue : v);

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<T> DefaultIfMinValue<T>(T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        RuleFactory.Create<T>("DEFAULT_IF_MIN_VALUE", v => v.Equals(T.MinValue) ? defaultValue : v);

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<T> DefaultIfMaxValue<T>(T defaultValue) where T : IMinMaxValue<T>, IEquatable<T> =>
        RuleFactory.Create<T>("DEFAULT_IF_MAX_VALUE", v => v.Equals(T.MaxValue) ? defaultValue : v);
}
