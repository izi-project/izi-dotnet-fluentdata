using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

public static class MathRules
{
    public static PropertyRuleBuilder<T> Sqrt<T>(this PropertyRuleBuilder<T> builder) where T : IRootFunctions<T> =>
        RuleFactory.Add(builder, "SQRT", T.Sqrt);

    public static PropertyRuleBuilder<T> Cbrt<T>(this PropertyRuleBuilder<T> builder) where T : IRootFunctions<T> =>
        RuleFactory.Add(builder, "CBRT", T.Cbrt);

    public static PropertyRuleBuilder<T> RootN<T>(this PropertyRuleBuilder<T> builder, int n) where T : IRootFunctions<T> =>
        RuleFactory.Add(builder, "ROOT_N", v => T.RootN(v, n));

    public static PropertyRuleBuilder<T> Pow<T>(this PropertyRuleBuilder<T> builder, T exponent) where T : IPowerFunctions<T> =>
        RuleFactory.Add(builder, "POW", v => T.Pow(v, exponent));

    public static PropertyRuleBuilder<T> Exp<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        RuleFactory.Add(builder, "EXP", T.Exp);

    public static PropertyRuleBuilder<T> Exp2<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        RuleFactory.Add(builder, "EXP2", T.Exp2);

    public static PropertyRuleBuilder<T> Exp10<T>(this PropertyRuleBuilder<T> builder) where T : IExponentialFunctions<T> =>
        RuleFactory.Add(builder, "EXP10", T.Exp10);

    public static PropertyRuleBuilder<T> Log<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        RuleFactory.Add(builder, "LOG", T.Log);

    public static PropertyRuleBuilder<T> Log<T>(this PropertyRuleBuilder<T> builder, T newBase) where T : ILogarithmicFunctions<T> =>
        RuleFactory.Add(builder, "LOG", v => T.Log(v, newBase));

    public static PropertyRuleBuilder<T> Log2<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        RuleFactory.Add(builder, "LOG2", T.Log2);

    public static PropertyRuleBuilder<T> Log10<T>(this PropertyRuleBuilder<T> builder) where T : ILogarithmicFunctions<T> =>
        RuleFactory.Add(builder, "LOG10", T.Log10);

    public static PropertyRuleBuilder<T> Sin<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "SIN", T.Sin);

    public static PropertyRuleBuilder<T> Cos<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "COS", T.Cos);

    public static PropertyRuleBuilder<T> Tan<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "TAN", T.Tan);

    public static PropertyRuleBuilder<T> Asin<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "ASIN", T.Asin);

    public static PropertyRuleBuilder<T> Acos<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "ACOS", T.Acos);

    public static PropertyRuleBuilder<T> Atan<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "ATAN", T.Atan);

    public static PropertyRuleBuilder<T> DegreesToRadians<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "DEGREES_TO_RADIANS", T.DegreesToRadians);

    public static PropertyRuleBuilder<T> RadiansToDegrees<T>(this PropertyRuleBuilder<T> builder) where T : ITrigonometricFunctions<T> =>
        RuleFactory.Add(builder, "RADIANS_TO_DEGREES", T.RadiansToDegrees);

    public static PropertyRuleBuilder<T> Sinh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        RuleFactory.Add(builder, "SINH", T.Sinh);

    public static PropertyRuleBuilder<T> Cosh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        RuleFactory.Add(builder, "COSH", T.Cosh);

    public static PropertyRuleBuilder<T> Tanh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        RuleFactory.Add(builder, "TANH", T.Tanh);

    public static PropertyRuleBuilder<T> Asinh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        RuleFactory.Add(builder, "ASINH", T.Asinh);

    public static PropertyRuleBuilder<T> Acosh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        RuleFactory.Add(builder, "ACOSH", T.Acosh);

    public static PropertyRuleBuilder<T> Atanh<T>(this PropertyRuleBuilder<T> builder) where T : IHyperbolicFunctions<T> =>
        RuleFactory.Add(builder, "ATANH", T.Atanh);
}
