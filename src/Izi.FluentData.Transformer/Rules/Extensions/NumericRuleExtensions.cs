using System.Numerics;

namespace Izi.FluentData.Transformer.Rules.Extensions;

/// <summary>Builder extensions for <see cref="NumericRules"/>.</summary>
public static class NumericRuleExtensions
{
    /// <summary>Adds <paramref name="value"/>.</summary>
    public static PropertyRuleBuilder<T> Add<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Add<T>(value));

    /// <summary>Subtracts <paramref name="value"/>.</summary>
    public static PropertyRuleBuilder<T> Subtract<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Subtract<T>(value));

    /// <summary>Multiplies by <paramref name="value"/>.</summary>
    public static PropertyRuleBuilder<T> Multiply<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Multiply<T>(value));

    /// <summary>Divides by <paramref name="value"/>.</summary>
    public static PropertyRuleBuilder<T> Divide<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Divide<T>(value));

    /// <summary>Returns the absolute value.</summary>
    public static PropertyRuleBuilder<T> Abs<T>(this PropertyRuleBuilder<T> builder) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Abs<T>());

    /// <summary>Negates the value.</summary>
    public static PropertyRuleBuilder<T> Negate<T>(this PropertyRuleBuilder<T> builder) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Negate<T>());

    /// <summary>Rounds to <paramref name="digits"/> decimal places using <paramref name="mode"/>.</summary>
    public static PropertyRuleBuilder<T> Round<T>(this PropertyRuleBuilder<T> builder, int digits = 0, MidpointRounding mode = MidpointRounding.ToEven) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Round<T>(digits, mode));

    /// <summary>Rounds down to the nearest whole number.</summary>
    public static PropertyRuleBuilder<T> Floor<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Floor<T>());

    /// <summary>Rounds up to the nearest whole number.</summary>
    public static PropertyRuleBuilder<T> Ceiling<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Ceiling<T>());

    /// <summary>Removes the fractional part.</summary>
    public static PropertyRuleBuilder<T> Truncate<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Truncate<T>());

    /// <summary>Maps the value from [<paramref name="min"/>, <paramref name="max"/>] to [0, 1].</summary>
    public static PropertyRuleBuilder<T> Normalize<T>(this PropertyRuleBuilder<T> builder, T min, T max) where T : INumber<T> =>
        builder.AddRule(NumericRules.Normalize<T>(min, max));
}
