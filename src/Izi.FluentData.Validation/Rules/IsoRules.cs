namespace Izi.FluentData.Validation.Rules;

/// <summary>ISO country and currency code rules for strings.</summary>
public static class IsoRules
{
    /// <summary>Fails unless the string is an ISO 3166-1 alpha-2 country code, such as PT. Case-insensitive. Null passes.</summary>
    public static ValidatorRule<string> CountryIso2(string? message = null) =>
        CountryIso2(RuleFactory.Message<string>(message ?? "Value must be a valid ISO 3166-1 alpha-2 country code."));

    /// <summary>Fails unless the string is an ISO 3166-1 alpha-2 country code, such as PT. Case-insensitive. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> CountryIso2(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("COUNTRY_ISO2", v => v is null || IsoCodes.CountryAlpha2.Contains(v), message);
    }

    /// <summary>Fails unless the string is an ISO 3166-1 alpha-3 country code, such as PRT. Case-insensitive. Null passes.</summary>
    public static ValidatorRule<string> CountryIso3(string? message = null) =>
        CountryIso3(RuleFactory.Message<string>(message ?? "Value must be a valid ISO 3166-1 alpha-3 country code."));

    /// <summary>Fails unless the string is an ISO 3166-1 alpha-3 country code, such as PRT. Case-insensitive. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> CountryIso3(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("COUNTRY_ISO3", v => v is null || IsoCodes.CountryAlpha3.Contains(v), message);
    }

    /// <summary>Fails unless the string is an ISO 3166-1 numeric country code, such as 620. Null passes.</summary>
    public static ValidatorRule<string> CountryIsoNumeric(string? message = null) =>
        CountryIsoNumeric(RuleFactory.Message<string>(message ?? "Value must be a valid ISO 3166-1 numeric country code."));

    /// <summary>Fails unless the string is an ISO 3166-1 numeric country code, such as 620. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> CountryIsoNumeric(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("COUNTRY_ISO_NUMERIC", v => v is null || IsoCodes.CountryNumeric.Contains(v), message);
    }

    /// <summary>Fails unless the string is an ISO 4217 currency code, such as EUR. Case-insensitive. Null passes.</summary>
    public static ValidatorRule<string> CurrencyIso(string? message = null) =>
        CurrencyIso(RuleFactory.Message<string>(message ?? "Value must be a valid ISO 4217 currency code."));

    /// <summary>Fails unless the string is an ISO 4217 currency code, such as EUR. Case-insensitive. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> CurrencyIso(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("CURRENCY_ISO", v => v is null || IsoCodes.Currency.Contains(v), message);
    }
}
