using System.Numerics;

namespace Izi.FluentData.Transformer.Rules;

public static class MathRules
{
    public static TransformerRule<T> Sqrt<T>() where T : IRootFunctions<T> =>
        RuleFactory.Create<T>("SQRT", v => T.Sqrt(v));

    public static TransformerRule<T> Cbrt<T>() where T : IRootFunctions<T> =>
        RuleFactory.Create<T>("CBRT", v => T.Cbrt(v));

    public static TransformerRule<T> RootN<T>(int n) where T : IRootFunctions<T> =>
        RuleFactory.Create<T>("ROOT_N", v => T.RootN(v, n));

    public static TransformerRule<T> Pow<T>(T exponent) where T : IPowerFunctions<T> =>
        RuleFactory.Create<T>("POW", v => T.Pow(v, exponent));

    public static TransformerRule<T> Exp<T>() where T : IExponentialFunctions<T> =>
        RuleFactory.Create<T>("EXP", v => T.Exp(v));

    public static TransformerRule<T> Exp2<T>() where T : IExponentialFunctions<T> =>
        RuleFactory.Create<T>("EXP2", v => T.Exp2(v));

    public static TransformerRule<T> Exp10<T>() where T : IExponentialFunctions<T> =>
        RuleFactory.Create<T>("EXP10", v => T.Exp10(v));

    public static TransformerRule<T> Log<T>() where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG", v => T.Log(v));

    public static TransformerRule<T> Log<T>(T newBase) where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG", v => T.Log(v, newBase));

    public static TransformerRule<T> Log2<T>() where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG2", v => T.Log2(v));

    public static TransformerRule<T> Log10<T>() where T : ILogarithmicFunctions<T> =>
        RuleFactory.Create<T>("LOG10", v => T.Log10(v));

    public static TransformerRule<T> Sin<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("SIN", v => T.Sin(v));

    public static TransformerRule<T> Cos<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("COS", v => T.Cos(v));

    public static TransformerRule<T> Tan<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("TAN", v => T.Tan(v));

    public static TransformerRule<T> Asin<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("ASIN", v => T.Asin(v));

    public static TransformerRule<T> Acos<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("ACOS", v => T.Acos(v));

    public static TransformerRule<T> Atan<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("ATAN", v => T.Atan(v));

    public static TransformerRule<T> DegreesToRadians<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("DEGREES_TO_RADIANS", v => T.DegreesToRadians(v));

    public static TransformerRule<T> RadiansToDegrees<T>() where T : ITrigonometricFunctions<T> =>
        RuleFactory.Create<T>("RADIANS_TO_DEGREES", v => T.RadiansToDegrees(v));

    public static TransformerRule<T> Sinh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("SINH", v => T.Sinh(v));

    public static TransformerRule<T> Cosh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("COSH", v => T.Cosh(v));

    public static TransformerRule<T> Tanh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("TANH", v => T.Tanh(v));

    public static TransformerRule<T> Asinh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("ASINH", v => T.Asinh(v));

    public static TransformerRule<T> Acosh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("ACOSH", v => T.Acosh(v));

    public static TransformerRule<T> Atanh<T>() where T : IHyperbolicFunctions<T> =>
        RuleFactory.Create<T>("ATANH", v => T.Atanh(v));
}
