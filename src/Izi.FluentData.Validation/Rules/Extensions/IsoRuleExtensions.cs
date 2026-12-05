namespace Izi.FluentData.Validation.Rules.Extensions;

/// <summary>Builder extensions for <see cref="IsoRules"/>.</summary>
public static class IsoRuleExtensions
{
    /// <summary>Fails unless the string is an ISO 3166-1 alpha-2 country code, such as PT. Case-insensitive. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> CountryIso2<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CountryIso2(message));

    /// <summary>Fails unless the string is an ISO 3166-1 alpha-2 country code, such as PT. Case-insensitive. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> CountryIso2<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CountryIso2(message));

    /// <summary>Fails unless the string is an ISO 3166-1 alpha-3 country code, such as PRT. Case-insensitive. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> CountryIso3<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CountryIso3(message));

    /// <summary>Fails unless the string is an ISO 3166-1 alpha-3 country code, such as PRT. Case-insensitive. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> CountryIso3<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CountryIso3(message));

    /// <summary>Fails unless the string is an ISO 3166-1 numeric country code, such as 620. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> CountryIsoNumeric<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CountryIsoNumeric(message));

    /// <summary>Fails unless the string is an ISO 3166-1 numeric country code, such as 620. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> CountryIsoNumeric<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CountryIsoNumeric(message));

    /// <summary>Fails unless the string is an ISO 4217 currency code, such as EUR. Case-insensitive. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> CurrencyIso<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(IsoRules.CurrencyIso(message));

    /// <summary>Fails unless the string is an ISO 4217 currency code, such as EUR. Case-insensitive. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> CurrencyIso<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(IsoRules.CurrencyIso(message));
}
