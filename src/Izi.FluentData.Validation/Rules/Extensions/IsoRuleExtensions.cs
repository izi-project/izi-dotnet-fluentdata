namespace Izi.FluentData.Validation.Rules.Extensions;

public static class IsoRuleExtensions
{
    public static PropertyRuleBuilder<T, string> CountryIso2<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CountryIso2(message));

    public static PropertyRuleBuilder<T, string> CountryIso2<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CountryIso2(message));

    public static PropertyRuleBuilder<T, string> CountryIso3<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CountryIso3(message));

    public static PropertyRuleBuilder<T, string> CountryIso3<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CountryIso3(message));

    public static PropertyRuleBuilder<T, string> CountryIsoNumeric<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CountryIsoNumeric(message));

    public static PropertyRuleBuilder<T, string> CountryIsoNumeric<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CountryIsoNumeric(message));

    public static PropertyRuleBuilder<T, string> CurrencyIso<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CurrencyIso(message));

    public static PropertyRuleBuilder<T, string> CurrencyIso<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CurrencyIso(message));
}
