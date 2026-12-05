using Izi.FluentData.Validation.Rules;
using static Izi.FluentData.Validation.Tests.RuleTestHelpers;

namespace Izi.FluentData.Validation.Tests;

public class ComparableRuleTests
{
    [Theory]
    [InlineData(4, true, true, false, false)]
    [InlineData(5, false, true, false, true)]
    [InlineData(6, false, false, true, true)]
    public void Comparisons(int value, bool lessThan, bool lessThanOrEqual, bool greaterThan, bool greaterThanOrEqual)
    {
        Assert.Equal(lessThan, Passes(ComparableRules.LessThan(5), value));
        Assert.Equal(lessThanOrEqual, Passes(ComparableRules.LessThanOrEqual(5), value));
        Assert.Equal(greaterThan, Passes(ComparableRules.GreaterThan(5), value));
        Assert.Equal(greaterThanOrEqual, Passes(ComparableRules.GreaterThanOrEqual(5), value));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(10, true)]
    [InlineData(-1, false)]
    [InlineData(11, false)]
    public void Range_is_inclusive(int value, bool expected)
    {
        Assert.Equal(expected, Passes(ComparableRules.Range(0, 10), value));
        Assert.Equal(!expected, Passes(ComparableRules.NotRange(0, 10), value));
    }

    [Fact]
    public void Range_rejects_inverted_bounds()
    {
        Assert.Throws<ArgumentException>(() => ComparableRules.Range(10, 0));
        Assert.Throws<ArgumentException>(() => ComparableRules.NotRange(10, 0));
    }

    [Fact]
    public void Works_with_other_comparable_types()
    {
        Assert.True(Passes(ComparableRules.GreaterThan(new DateOnly(2024, 1, 1)), new DateOnly(2024, 1, 2)));
        Assert.True(Passes(ComparableRules.LessThan(1.5m), 1.4m));
        Assert.True(Passes(ComparableRules.Range("b", "d"), "c"));
    }

    [Fact]
    public void Null_reference_passes()
    {
        Assert.True(Passes(ComparableRules.GreaterThan("b"), null!));
        Assert.True(Passes(ComparableRules.Range("b", "d"), null!));
    }

    [Fact]
    public void Default_messages()
    {
        Assert.Equal("Value must be greater than 5.", Error(ComparableRules.GreaterThan(5), 1).Message);
        Assert.Equal("Value must be between 0 and 10.", Error(ComparableRules.Range(0, 10), 11).Message);
        Assert.Equal("GREATER_THAN_OR_EQUAL", Error(ComparableRules.GreaterThanOrEqual(5), 1).RuleName);
    }
}
