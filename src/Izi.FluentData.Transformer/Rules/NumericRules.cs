using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

public static class NumericRules
{
    public static TransformerRule<T> Add<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("ADD", v => v + value);

    public static TransformerRule<T> Subtract<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("SUBTRACT", v => v - value);

    public static TransformerRule<T> Multiply<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("MULTIPLY", v => v * value);

    public static TransformerRule<T> Divide<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("DIVIDE", v => v / value);

    public static TransformerRule<T> Abs<T>() where T : INumberBase<T> =>
        RuleFactory.Create<T>("ABS", v => T.Abs(v));

    public static TransformerRule<T> Negate<T>() where T : INumberBase<T> =>
        RuleFactory.Create<T>("NEGATE", v => -v);

    public static TransformerRule<T> Round<T>(int digits = 0, MidpointRounding mode = MidpointRounding.ToEven) where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("ROUND", v => T.Round(v, digits, mode));

    public static TransformerRule<T> Floor<T>() where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("FLOOR", v => T.Floor(v));

    public static TransformerRule<T> Ceiling<T>() where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("CEILING", v => T.Ceiling(v));

    public static TransformerRule<T> Truncate<T>() where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("TRUNCATE", v => T.Truncate(v));

    public static TransformerRule<T> Normalize<T>(T min, T max) where T : INumber<T> =>
        RuleFactory.Create<T>("NORMALIZE", v => (v - min) / (max - min));
}
