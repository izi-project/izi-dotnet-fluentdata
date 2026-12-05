using System.Numerics;

namespace Izi.FluentData.Transformer.Rules.Extensions;

public static class NumericRuleExtensions
{
    public static PropertyRuleBuilder<T> Add<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Add<T>(value));

    public static PropertyRuleBuilder<T> Subtract<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Subtract<T>(value));

    public static PropertyRuleBuilder<T> Multiply<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Multiply<T>(value));

    public static PropertyRuleBuilder<T> Divide<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Divide<T>(value));

    public static PropertyRuleBuilder<T> Abs<T>(this PropertyRuleBuilder<T> builder) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Abs<T>());

    public static PropertyRuleBuilder<T> Negate<T>(this PropertyRuleBuilder<T> builder) where T : INumberBase<T> =>
        builder.AddRule(NumericRules.Negate<T>());

    public static PropertyRuleBuilder<T> Round<T>(this PropertyRuleBuilder<T> builder, int digits = 0, MidpointRounding mode = MidpointRounding.ToEven) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Round<T>(digits, mode));

    public static PropertyRuleBuilder<T> Floor<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Floor<T>());

    public static PropertyRuleBuilder<T> Ceiling<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Ceiling<T>());

    public static PropertyRuleBuilder<T> Truncate<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        builder.AddRule(NumericRules.Truncate<T>());

    public static PropertyRuleBuilder<T> Normalize<T>(this PropertyRuleBuilder<T> builder, T min, T max) where T : INumber<T> =>
        builder.AddRule(NumericRules.Normalize<T>(min, max));
}
