using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

public static class NumericRules
{
    public static PropertyRuleBuilder<T> Add<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        RuleFactory.Add(builder, "ADD", v => v + value);

    public static PropertyRuleBuilder<T> Subtract<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        RuleFactory.Add(builder, "SUBTRACT", v => v - value);

    public static PropertyRuleBuilder<T> Multiply<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        RuleFactory.Add(builder, "MULTIPLY", v => v * value);

    public static PropertyRuleBuilder<T> Divide<T>(this PropertyRuleBuilder<T> builder, T value) where T : INumberBase<T> =>
        RuleFactory.Add(builder, "DIVIDE", v => v / value);

    public static PropertyRuleBuilder<T> Abs<T>(this PropertyRuleBuilder<T> builder) where T : INumberBase<T> =>
        RuleFactory.Add(builder, "ABS", T.Abs);

    public static PropertyRuleBuilder<T> Negate<T>(this PropertyRuleBuilder<T> builder) where T : INumberBase<T> =>
        RuleFactory.Add(builder, "NEGATE", v => -v);

    public static PropertyRuleBuilder<T> Round<T>(this PropertyRuleBuilder<T> builder, int digits = 0, MidpointRounding mode = MidpointRounding.ToEven) where T : IFloatingPoint<T> =>
        RuleFactory.Add(builder, "ROUND", v => T.Round(v, digits, mode));

    public static PropertyRuleBuilder<T> Floor<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        RuleFactory.Add(builder, "FLOOR", T.Floor);

    public static PropertyRuleBuilder<T> Ceiling<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        RuleFactory.Add(builder, "CEILING", T.Ceiling);

    public static PropertyRuleBuilder<T> Truncate<T>(this PropertyRuleBuilder<T> builder) where T : IFloatingPoint<T> =>
        RuleFactory.Add(builder, "TRUNCATE", T.Truncate);

    public static PropertyRuleBuilder<T> Normalize<T>(this PropertyRuleBuilder<T> builder, T min, T max) where T : INumber<T> =>
        RuleFactory.Add(builder, "NORMALIZE", v => (v - min) / (max - min));
}
