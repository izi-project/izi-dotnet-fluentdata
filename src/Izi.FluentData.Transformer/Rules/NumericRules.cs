using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

/// <summary>Arithmetic and rounding rules for numbers.</summary>
public static class NumericRules
{
    /// <summary>Adds <paramref name="value"/>.</summary>
    public static TransformerRule<T> Add<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("ADD", v => v + value);

    /// <summary>Subtracts <paramref name="value"/>.</summary>
    public static TransformerRule<T> Subtract<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("SUBTRACT", v => v - value);

    /// <summary>Multiplies by <paramref name="value"/>.</summary>
    public static TransformerRule<T> Multiply<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("MULTIPLY", v => v * value);

    /// <summary>Divides by <paramref name="value"/>.</summary>
    public static TransformerRule<T> Divide<T>(T value) where T : INumberBase<T> =>
        RuleFactory.Create<T>("DIVIDE", v => v / value);

    /// <summary>Returns the absolute value.</summary>
    public static TransformerRule<T> Abs<T>() where T : INumberBase<T> =>
        RuleFactory.Create<T>("ABS", v => T.Abs(v));

    /// <summary>Negates the value.</summary>
    public static TransformerRule<T> Negate<T>() where T : INumberBase<T> =>
        RuleFactory.Create<T>("NEGATE", v => -v);

    /// <summary>Rounds to <paramref name="digits"/> decimal places using <paramref name="mode"/>.</summary>
    public static TransformerRule<T> Round<T>(int digits = 0, MidpointRounding mode = MidpointRounding.ToEven) where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("ROUND", v => T.Round(v, digits, mode));

    /// <summary>Rounds down to the nearest whole number.</summary>
    public static TransformerRule<T> Floor<T>() where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("FLOOR", v => T.Floor(v));

    /// <summary>Rounds up to the nearest whole number.</summary>
    public static TransformerRule<T> Ceiling<T>() where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("CEILING", v => T.Ceiling(v));

    /// <summary>Removes the fractional part.</summary>
    public static TransformerRule<T> Truncate<T>() where T : IFloatingPoint<T> =>
        RuleFactory.Create<T>("TRUNCATE", v => T.Truncate(v));

    /// <summary>Maps the value from [<paramref name="min"/>, <paramref name="max"/>] to [0, 1].</summary>
    public static TransformerRule<T> Normalize<T>(T min, T max) where T : INumber<T> =>
        RuleFactory.Create<T>("NORMALIZE", v => (v - min) / (max - min));
}
