using Izi.FluentData.Transformer.Rules;

namespace Izi.FluentData.Transformer.Tests;

public class NumericRuleTests
{
    private static T Run<T>(TransformerRule<T> rule, T value) => rule.TransformAsync(value).Result;

    [Fact]
    public void Arithmetic()
    {
        Assert.Equal(7, Run(NumericRules.Add(2), 5));
        Assert.Equal(3, Run(NumericRules.Subtract(2), 5));
        Assert.Equal(10, Run(NumericRules.Multiply(2), 5));
        Assert.Equal(2.5m, Run(NumericRules.Divide(2m), 5m));
        Assert.Equal(5, Run(NumericRules.Abs<int>(), -5));
        Assert.Equal(-5, Run(NumericRules.Negate<int>(), 5));
    }

    [Fact]
    public void Rounding()
    {
        Assert.Equal(1.23m, Run(NumericRules.Round<decimal>(2), 1.234m));
        Assert.Equal(2m, Run(NumericRules.Round<decimal>(), 2.5m));
        Assert.Equal(3m, Run(NumericRules.Round<decimal>(0, MidpointRounding.AwayFromZero), 2.5m));
        Assert.Equal(1.0, Run(NumericRules.Floor<double>(), 1.9));
        Assert.Equal(2.0, Run(NumericRules.Ceiling<double>(), 1.1));
        Assert.Equal(-1.0, Run(NumericRules.Truncate<double>(), -1.9));
    }

    [Fact]
    public void Normalize_maps_into_zero_to_one()
    {
        Assert.Equal(0.5, Run(NumericRules.Normalize(0.0, 10.0), 5.0));
    }

    [Fact]
    public void Integer_division_by_zero_throws()
    {
        var e = Assert.Throws<TransformationException>(() => Run(NumericRules.Divide(0), 1));

        Assert.Equal("DIVIDE", e.RuleName);
    }

    [Fact]
    public void Clamp_limits_the_value()
    {
        Assert.Equal(0, Run(ComparableRules.Clamp(0, 10), -5));
        Assert.Equal(10, Run(ComparableRules.Clamp(0, 10), 50));
        Assert.Equal(5, Run(ComparableRules.Clamp(0, 10), 5));
        Assert.Equal("b", Run(ComparableRules.Clamp("b", "d"), "a"));
        Assert.Null(Run(ComparableRules.Clamp("b", "d"), null!));
    }

    [Fact]
    public void Clamp_rejects_inverted_bounds()
    {
        Assert.Throws<ArgumentException>(() => ComparableRules.Clamp(10, 0));
    }

    [Fact]
    public void Math_functions()
    {
        Assert.Equal(3.0, Run(MathRules.Sqrt<double>(), 9.0), 10);
        Assert.Equal(2.0, Run(MathRules.Cbrt<double>(), 8.0), 10);
        Assert.Equal(2.0, Run(MathRules.RootN<double>(4), 16.0), 10);
        Assert.Equal(8.0, Run(MathRules.Pow(3.0), 2.0), 10);
        Assert.Equal(Math.E, Run(MathRules.Exp<double>(), 1.0), 10);
        Assert.Equal(8.0, Run(MathRules.Exp2<double>(), 3.0), 10);
        Assert.Equal(100.0, Run(MathRules.Exp10<double>(), 2.0), 10);
        Assert.Equal(1.0, Run(MathRules.Log<double>(), Math.E), 10);
        Assert.Equal(3.0, Run(MathRules.Log(2.0), 8.0), 10);
        Assert.Equal(3.0, Run(MathRules.Log2<double>(), 8.0), 10);
        Assert.Equal(2.0, Run(MathRules.Log10<double>(), 100.0), 10);
    }

    [Fact]
    public void Trigonometric_functions()
    {
        Assert.Equal(1.0, Run(MathRules.Sin<double>(), Math.PI / 2), 10);
        Assert.Equal(1.0, Run(MathRules.Cos<double>(), 0.0), 10);
        Assert.Equal(1.0, Run(MathRules.Tan<double>(), Math.PI / 4), 10);
        Assert.Equal(Math.PI / 2, Run(MathRules.Asin<double>(), 1.0), 10);
        Assert.Equal(0.0, Run(MathRules.Acos<double>(), 1.0), 10);
        Assert.Equal(Math.PI / 4, Run(MathRules.Atan<double>(), 1.0), 10);
        Assert.Equal(Math.PI, Run(MathRules.DegreesToRadians<double>(), 180.0), 10);
        Assert.Equal(180.0, Run(MathRules.RadiansToDegrees<double>(), Math.PI), 10);
    }

    [Fact]
    public void Hyperbolic_functions()
    {
        Assert.Equal(Math.Sinh(1.0), Run(MathRules.Sinh<double>(), 1.0), 10);
        Assert.Equal(Math.Cosh(1.0), Run(MathRules.Cosh<double>(), 1.0), 10);
        Assert.Equal(Math.Tanh(1.0), Run(MathRules.Tanh<double>(), 1.0), 10);
        Assert.Equal(1.0, Run(MathRules.Asinh<double>(), Math.Sinh(1.0)), 10);
        Assert.Equal(1.0, Run(MathRules.Acosh<double>(), Math.Cosh(1.0)), 10);
        Assert.Equal(0.5, Run(MathRules.Atanh<double>(), Math.Tanh(0.5)), 10);
    }
}
