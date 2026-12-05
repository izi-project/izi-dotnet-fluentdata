using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

/// <summary>Math function rules (roots, powers, logarithms, trigonometry) for numbers.</summary>
public static class MathRules
{
    /// <summary>Returns the square root.</summary>
    public static TransformerRule<T> Sqrt<T>() where T : IRootFunctions<T> =>
        RuleFactory.Create<T>("SQRT", v => T.Sqrt(v));

    /// <summary>Returns the cube root.</summary>
    public static TransformerRule<T> Cbrt<T>() where T : IRootFunctions<T> =>
        RuleFactory.Create<T>("CBRT", v => T.Cbrt(v));

    /// <summary>Returns the <paramref name="n"/>th root.</summary>
    public static TransformerRule<T> RootN<T>(int n) where T : IRootFunctions<T> =>
        RuleFactory.Create<T>("ROOT_N", v => T.RootN(v, n));

    /// <summary>Raises the value to <paramref name="exponent"/>.</summary>
    public static TransformerRule<T> Pow<T>(T exponent) where T : IPowerFunctions<T> =>
        RuleFactory.Create<T>("POW", v => T.Pow(v, exponent));

    /// <summary>Returns e raised to the value.</summary>
    public static TransformerRule<T> Exp<T>() where T : IExponentialFunctions<T> =>
        RuleFactory.Create<T>("EXP", v => T.Exp(v));

    /// <summary>Returns 2 raised to the value.</summary>
    public static TransformerRule<T> Exp2<T>() where T : IExponentialFunctions<T> =>
        RuleFactory.Create<T>("EXP2", v => T.Exp2(v));

    /// <summary>Returns 10 raised to the value.</summary>
    public static TransformerRule<T> Exp10<T>() where T : IExponentialFunctions<T> =>
        RuleFactory.Create<T>("EXP10", v => T.Exp10(v));

    /// <summary>Returns the natural logarithm.</summary>
    public static TransformerRule<T> Log<T>() where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG", v => T.Log(v));

    /// <summary>Returns the logarithm in <paramref name="newBase"/>.</summary>
    public static TransformerRule<T> Log<T>(T newBase) where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG", v => T.Log(v, newBase));

    /// <summary>Returns the base 2 logarithm.</summary>
    public static TransformerRule<T> Log2<T>() where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG2", v => T.Log2(v));

    /// <summary>Returns the base 10 logarithm.</summary>
    public static TransformerRule<T> Log10<T>() where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG10", v => T.Log10(v));

    /// <summary>Returns the sine.</summary>
    public static TransformerRule<T> Sin<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("SIN", v => T.Sin(v));

    /// <summary>Returns the cosine.</summary>
    public static TransformerRule<T> Cos<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("COS", v => T.Cos(v));

    /// <summary>Returns the tangent.</summary>
    public static TransformerRule<T> Tan<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("TAN", v => T.Tan(v));

    /// <summary>Returns the arc sine.</summary>
    public static TransformerRule<T> Asin<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("ASIN", v => T.Asin(v));

    /// <summary>Returns the arc cosine.</summary>
    public static TransformerRule<T> Acos<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("ACOS", v => T.Acos(v));

    /// <summary>Returns the arc tangent.</summary>
    public static TransformerRule<T> Atan<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("ATAN", v => T.Atan(v));

    /// <summary>Converts degrees to radians.</summary>
    public static TransformerRule<T> DegreesToRadians<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("DEGREES_TO_RADIANS", v => T.DegreesToRadians(v));

    /// <summary>Converts radians to degrees.</summary>
    public static TransformerRule<T> RadiansToDegrees<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("RADIANS_TO_DEGREES", v => T.RadiansToDegrees(v));

    /// <summary>Returns the hyperbolic sine.</summary>
    public static TransformerRule<T> Sinh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("SINH", v => T.Sinh(v));

    /// <summary>Returns the hyperbolic cosine.</summary>
    public static TransformerRule<T> Cosh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("COSH", v => T.Cosh(v));

    /// <summary>Returns the hyperbolic tangent.</summary>
    public static TransformerRule<T> Tanh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("TANH", v => T.Tanh(v));

    /// <summary>Returns the hyperbolic arc sine.</summary>
    public static TransformerRule<T> Asinh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("ASINH", v => T.Asinh(v));

    /// <summary>Returns the hyperbolic arc cosine.</summary>
    public static TransformerRule<T> Acosh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("ACOSH", v => T.Acosh(v));

    /// <summary>Returns the hyperbolic arc tangent.</summary>
    public static TransformerRule<T> Atanh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("ATANH", v => T.Atanh(v));
}
