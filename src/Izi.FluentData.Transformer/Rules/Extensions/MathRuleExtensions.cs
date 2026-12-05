using System.Numerics;

namespace Izi.FluentData.Transformer.Rules.Extensions;

public static class MathRuleExtensions
{
    public static PropertyRuleBuilder<T> Sqrt<T>(this PropertyRuleBuilder<T> builder) where T : IRootFunctions<T> =>
        builder.AddRule(MathRules.Sqrt<T>());

    public static PropertyRuleBuilder<T> Cbrt<T>(this PropertyRuleBuilder<T> builder) where T : IRootFunctions<T> =>
        builder.AddRule(MathRules.Cbrt<T>());

    public static PropertyRuleBuilder<T> RootN<T>(this PropertyRuleBuilder<T> builder, int n) where T : IRootFunctions<T> =>
        builder.AddRule(MathRules.RootN<T>(n));

    public static PropertyRuleBuilder<T> Pow<T>(this PropertyRuleBuilder<T> builder, T exponent) where T : IPowerFunctions<T> =>
        builder.AddRule(MathRules.Pow<T>(exponent));

    public static PropertyRuleBuilder<T> Exp<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        builder.AddRule(MathRules.Exp<T>());

    public static PropertyRuleBuilder<T> Exp2<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        builder.AddRule(MathRules.Exp2<T>());

    public static PropertyRuleBuilder<T> Exp10<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        builder.AddRule(MathRules.Exp10<T>());

    public static PropertyRuleBuilder<T> Log<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log<T>());

    public static PropertyRuleBuilder<T> Log<T>(this PropertyRuleBuilder<T> builder, T newBase) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log<T>(newBase));

    public static PropertyRuleBuilder<T> Log2<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log2<T>());

    public static PropertyRuleBuilder<T> Log10<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        builder.AddRule(MathRules.Log10<T>());

    public static PropertyRuleBuilder<T> Sin<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Sin<T>());

    public static PropertyRuleBuilder<T> Cos<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Cos<T>());

    public static PropertyRuleBuilder<T> Tan<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Tan<T>());

    public static PropertyRuleBuilder<T> Asin<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Asin<T>());

    public static PropertyRuleBuilder<T> Acos<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Acos<T>());

    public static PropertyRuleBuilder<T> Atan<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.Atan<T>());

    public static PropertyRuleBuilder<T> DegreesToRadians<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.DegreesToRadians<T>());

    public static PropertyRuleBuilder<T> RadiansToDegrees<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        builder.AddRule(MathRules.RadiansToDegrees<T>());

    public static PropertyRuleBuilder<T> Sinh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Sinh<T>());

    public static PropertyRuleBuilder<T> Cosh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Cosh<T>());

    public static PropertyRuleBuilder<T> Tanh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Tanh<T>());

    public static PropertyRuleBuilder<T> Asinh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Asinh<T>());

    public static PropertyRuleBuilder<T> Acosh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Acosh<T>());

    public static PropertyRuleBuilder<T> Atanh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        builder.AddRule(MathRules.Atanh<T>());
}
