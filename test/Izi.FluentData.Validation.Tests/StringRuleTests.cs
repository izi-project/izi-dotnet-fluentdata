using System.Text.RegularExpressions;
using Izi.FluentData.Validation.Rules;
using static Izi.FluentData.Validation.Tests.RuleTestHelpers;

namespace Izi.FluentData.Validation.Tests;

public class StringRuleTests
{
    [Theory]
    [InlineData("a", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void NotEmpty_and_Empty(string? value, bool notEmpty)
    {
        Assert.Equal(notEmpty, Passes(StringRules.NotEmpty(), value!));
        Assert.Equal(!notEmpty, Passes(StringRules.Empty(), value!));
    }

    [Fact]
    public void Length_rules()
    {
        Assert.True(Passes(StringRules.Length(3), "abc"));
        Assert.False(Passes(StringRules.Length(3), "ab"));
        Assert.True(Passes(StringRules.Length(2, 4), "abc"));
        Assert.False(Passes(StringRules.Length(2, 4), "abcde"));
        Assert.False(Passes(StringRules.Length(2, 4), "a"));
        Assert.True(Passes(StringRules.MinLength(2), "ab"));
        Assert.False(Passes(StringRules.MinLength(2), "a"));
        Assert.True(Passes(StringRules.MaxLength(2), "ab"));
        Assert.False(Passes(StringRules.MaxLength(2), "abc"));
    }

    [Fact]
    public void Length_rules_check_arguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StringRules.Length(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => StringRules.Length(5, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => StringRules.MinLength(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => StringRules.MaxLength(-1));
    }

    [Fact]
    public void Pattern_rules()
    {
        Assert.True(Passes(StringRules.Matches("^[A-Z]+$"), "ABC"));
        Assert.False(Passes(StringRules.Matches("^[A-Z]+$"), "abc"));
        Assert.True(Passes(StringRules.Matches(new Regex("^\\d+$")), "123"));
        Assert.True(Passes(StringRules.NotMatches("\\d"), "abc"));
        Assert.False(Passes(StringRules.NotMatches(new Regex("\\d")), "a1"));
        Assert.Equal("Value must match the pattern '^[A-Z]+$'.", Error(StringRules.Matches("^[A-Z]+$"), "a").Message);
    }

    [Theory]
    [InlineData("ana@example.com", true)]
    [InlineData("a.b+c@sub.example.pt", true)]
    [InlineData("ana@example", false)]
    [InlineData("ana example.com", false)]
    [InlineData("@example.com", false)]
    public void Email(string value, bool expected)
    {
        Assert.Equal(expected, Passes(StringRules.Email(), value));
    }

    [Theory]
    [InlineData("4111111111111111", true)]
    [InlineData("4111 1111 1111 1111", true)]
    [InlineData("5500-0000-0000-0004", true)]
    [InlineData("4111111111111112", false)]
    [InlineData("4111a11111111111", false)]
    [InlineData("1234", false)]
    public void CreditCard(string value, bool expected)
    {
        Assert.Equal(expected, Passes(StringRules.CreditCard(), value));
    }

    public static TheoryData<IValidator<string>> NullPassingRules => new()
    {
        StringRules.Length(3), StringRules.Length(1, 2), StringRules.MinLength(1), StringRules.MaxLength(1),
        StringRules.Matches("a"), StringRules.NotMatches("a"), StringRules.Email(), StringRules.CreditCard(),
    };

    [Theory]
    [MemberData(nameof(NullPassingRules))]
    public void Null_passes(IValidator<string> rule)
    {
        Assert.True(Passes(rule, null!));
    }
}
