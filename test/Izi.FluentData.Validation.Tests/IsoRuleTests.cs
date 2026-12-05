using Izi.FluentData.Validation.Rules;
using static Izi.FluentData.Validation.Tests.RuleTestHelpers;

namespace Izi.FluentData.Validation.Tests;

public class IsoRuleTests
{
    [Theory]
    [InlineData("PT", true)]
    [InlineData("pt", true)]
    [InlineData("XX", false)]
    [InlineData("PRT", false)]
    public void CountryIso2(string value, bool expected) => Assert.Equal(expected, Passes(IsoRules.CountryIso2(), value));

    [Theory]
    [InlineData("PRT", true)]
    [InlineData("prt", true)]
    [InlineData("PT", false)]
    public void CountryIso3(string value, bool expected) => Assert.Equal(expected, Passes(IsoRules.CountryIso3(), value));

    [Theory]
    [InlineData("620", true)]
    [InlineData("004", true)]
    [InlineData("4", false)]
    [InlineData("999", false)]
    public void CountryIsoNumeric(string value, bool expected) => Assert.Equal(expected, Passes(IsoRules.CountryIsoNumeric(), value));

    [Theory]
    [InlineData("EUR", true)]
    [InlineData("usd", true)]
    [InlineData("EURO", false)]
    [InlineData("ABC", false)]
    public void CurrencyIso(string value, bool expected) => Assert.Equal(expected, Passes(IsoRules.CurrencyIso(), value));

    [Fact]
    public void Null_passes()
    {
        Assert.True(Passes(IsoRules.CountryIso2(), null!));
        Assert.True(Passes(IsoRules.CurrencyIso(), null!));
    }
}
