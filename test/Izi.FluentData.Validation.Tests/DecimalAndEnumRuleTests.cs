using Izi.FluentData.Validation.Rules;
using static Izi.FluentData.Validation.Tests.RuleTestHelpers;

namespace Izi.FluentData.Validation.Tests;

public class DecimalAndEnumRuleTests
{
    public enum Status
    {
        Open,
        Closed,
    }

    [Theory]
    [InlineData("123.45", true)]
    [InlineData("-123.45", true)]
    [InlineData("0", true)]
    [InlineData("0.01", true)]
    [InlineData("123.40", true)]
    [InlineData("999.99", true)]
    [InlineData("1000", false)]
    [InlineData("1.234", false)]
    [InlineData("-1000.5", false)]
    public void PrecisionScale(string value, bool expected)
    {
        Assert.Equal(expected, Passes(DecimalRules.PrecisionScale(5, 2), decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void PrecisionScale_checks_arguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DecimalRules.PrecisionScale(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => DecimalRules.PrecisionScale(5, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => DecimalRules.PrecisionScale(2, 3));
    }

    [Fact]
    public void IsInEnum()
    {
        Assert.True(Passes(EnumRules.IsInEnum<Status>(), Status.Closed));
        Assert.False(Passes(EnumRules.IsInEnum<Status>(), (Status)9));
        Assert.Equal("Value must be a valid Status value.", Error(EnumRules.IsInEnum<Status>(), (Status)9).Message);
    }
}
