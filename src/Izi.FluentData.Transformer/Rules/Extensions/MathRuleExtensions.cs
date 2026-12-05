using System.Numerics;

namespace Izi.FluentData.Transformer.Rules.Extensions;

/// <summary>Builder extensions for <see cref="MathRules"/>.</summary>
public static class MathRuleExtensions
{
    /// <summary>Returns the square root.</summary>
    public static PropertyRuleBuilder<T> Sqrt<T>(this PropertyRuleBuilder<T> builder) where T : IRootFunctions<T> =>
        builder.AddRule(MathRules.Sqrt<T>());

    /// <summary>Returns the cube root.</summary>
    public static PropertyRuleBuilder<T> Cbrt<T>(this PropertyRuleBuilder<T> builder) where T : IRootFunctions<T> =>
        builder.AddRule(MathRules.Cbrt<T>());

    /// <summary>Returns the <paramref name="n"/>th root.</summary>
    public static PropertyRuleBuilder<T> RootN<T>(this PropertyRuleBuilder<T> builder, int n) where T : IRootFunctions<T> =>
        builder.AddRule(MathRules.RootN<T>(n));

    /// <summary>Raises the value to <paramref name="exponent"/>.</summary>
    public static PropertyRuleBuilder<T> Pow<T>(this PropertyRuleBuilder<T> builder, T exponent) where T : IPowerFunctions<T> =>
        builder.AddRule(MathRules.Pow<T>(exponent));

    /// <summary>Returns e raised to the value.</summary>
    public static PropertyRuleBuilder<T> Exp<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        builder.AddRule(MathRules.Exp<T>());

    /// <summary>Returns 2 raised to the value.</summary>
    public static PropertyRuleBuilder<T> Exp2<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        builder.AddRule(MathRules.Exp2<T>());

    /// <summary>Returns 10 raised to the value.</summary>
    public static PropertyRuleBuilder<T> Exp10<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        builder.AddRule(MathRules.Exp10<T>());

    /// <summary>Returns the natural logarithm.</summary>
    public static PropertyRuleBuilder<T> Log<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log<T>());

    /// <summary>Returns the logarithm in <paramref name="newBase"/>.</summary>
    public static PropertyRuleBuilder<T> Log<T>(this PropertyRuleBuilder<T> builder, T newBase) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log<T>(newBase));

    /// <summary>Returns the base 2 logarithm.</summary>
    public static PropertyRuleBuilder<T> Log2<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log2<T>());

    /// <summary>Returns the base 10 logarithm.</summary>
    public static PropertyRuleBuilder<T> Log10<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log10<T>());

    /// <summary>Returns the sine.</summary>
    public static PropertyRuleBuilder<T> Sin<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Sin<T>());

    /// <summary>Returns the cosine.</summary>
    public static PropertyRuleBuilder<T> Cos<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Cos<T>());

    /// <summary>Returns the tangent.</summary>
    public static PropertyRuleBuilder<T> Tan<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Tan<T>());

    /// <summary>Returns the arc sine.</summary>
    public static PropertyRuleBuilder<T> Asin<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Asin<T>());

    /// <summary>Returns the arc cosine.</summary>
    public static PropertyRuleBuilder<T> Acos<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Acos<T>());

    /// <summary>Returns the arc tangent.</summary>
    public static PropertyRuleBuilder<T> Atan<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Atan<T>());

    /// <summary>Converts degrees to radians.</summary>
    public static PropertyRuleBuilder<T> DegreesToRadians<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.DegreesToRadians<T>());

    /// <summary>Converts radians to degrees.</summary>
    public static PropertyRuleBuilder<T> RadiansToDegrees<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.RadiansToDegrees<T>());

    /// <summary>Returns the hyperbolic sine.</summary>
    public static PropertyRuleBuilder<T> Sinh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Sinh<T>());

    /// <summary>Returns the hyperbolic cosine.</summary>
    public static PropertyRuleBuilder<T> Cosh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Cosh<T>());

    /// <summary>Returns the hyperbolic tangent.</summary>
    public static PropertyRuleBuilder<T> Tanh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Tanh<T>());

    /// <summary>Returns the hyperbolic arc sine.</summary>
    public static PropertyRuleBuilder<T> Asinh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Asinh<T>());

    /// <summary>Returns the hyperbolic arc cosine.</summary>
    public static PropertyRuleBuilder<T> Acosh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Acosh<T>());

    /// <summary>Returns the hyperbolic arc tangent.</summary>
    public static PropertyRuleBuilder<T> Atanh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Atanh<T>());
}
