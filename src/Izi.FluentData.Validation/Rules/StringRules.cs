using System.Text.RegularExpressions;

namespace Izi.FluentData.Validation.Rules;

/// <summary>Validation rules for strings.</summary>
public static partial class StringRules
{
    /// <summary>Fails when the string is null, empty or whitespace.</summary>
    public static ValidatorRule<string> NotEmpty(string? message = null) =>
        NotEmpty(RuleFactory.Message<string>(message ?? "Value cannot be empty."));

    /// <summary>Fails when the string is null, empty or whitespace. The message is built from the failing value.</summary>
    public static ValidatorRule<string> NotEmpty(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("NOT_EMPTY", v => !string.IsNullOrWhiteSpace(v), message);
    }

    /// <summary>Fails unless the string is null, empty or whitespace.</summary>
    public static ValidatorRule<string> Empty(string? message = null) =>
        Empty(RuleFactory.Message<string>(message ?? "Value must be empty."));

    /// <summary>Fails unless the string is null, empty or whitespace. The message is built from the failing value.</summary>
    public static ValidatorRule<string> Empty(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("EMPTY", v => string.IsNullOrWhiteSpace(v), message);
    }

    /// <summary>Fails unless the string has exactly <paramref name="length"/> characters. Null passes.</summary>
    public static ValidatorRule<string> Length(int length, string? message = null) =>
        Length(length, RuleFactory.Message<string>(message ?? $"Value must have a length of {length}."));

    /// <summary>Fails unless the string has exactly <paramref name="length"/> characters. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> Length(int length, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        return RuleFactory.Create<string>("LENGTH", v => v is null || v.Length == length, message);
    }

    /// <summary>Fails unless the string has between <paramref name="min"/> and <paramref name="max"/> characters. Null passes.</summary>
    public static ValidatorRule<string> Length(int min, int max, string? message = null) =>
        Length(min, max, RuleFactory.Message<string>(message ?? $"Value must have a length between {min} and {max}."));

    /// <summary>Fails unless the string has between <paramref name="min"/> and <paramref name="max"/> characters. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> Length(int min, int max, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(min);
        ArgumentOutOfRangeException.ThrowIfLessThan(max, min);

        return RuleFactory.Create<string>("LENGTH", v => v is null || (v.Length >= min && v.Length <= max), message);
    }

    /// <summary>Fails when the string has fewer than <paramref name="min"/> characters. Null passes.</summary>
    public static ValidatorRule<string> MinLength(int min, string? message = null) =>
        MinLength(min, RuleFactory.Message<string>(message ?? $"Value must have a minimum length of {min}."));

    /// <summary>Fails when the string has fewer than <paramref name="min"/> characters. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> MinLength(int min, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(min);

        return RuleFactory.Create<string>("MIN_LENGTH", v => v is null || v.Length >= min, message);
    }

    /// <summary>Fails when the string has more than <paramref name="max"/> characters. Null passes.</summary>
    public static ValidatorRule<string> MaxLength(int max, string? message = null) =>
        MaxLength(max, RuleFactory.Message<string>(message ?? $"Value must have a maximum length of {max}."));

    /// <summary>Fails when the string has more than <paramref name="max"/> characters. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> MaxLength(int max, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(max);

        return RuleFactory.Create<string>("MAX_LENGTH", v => v is null || v.Length <= max, message);
    }

    /// <summary>Fails unless the string matches <paramref name="pattern"/>. Null passes.</summary>
    public static ValidatorRule<string> Matches(string pattern, string? message = null) =>
        Matches(pattern, RuleFactory.Message<string>(message ?? $"Value must match the pattern '{pattern}'."));

    /// <summary>Fails unless the string matches <paramref name="pattern"/>. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> Matches(string pattern, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(pattern);
        var regex = new Regex(pattern, RegexOptions.CultureInvariant, RegexTimeout);

        return RuleFactory.Create<string>("MATCHES", v => v is null || regex.IsMatch(v), message);
    }

    /// <summary>Fails unless the string matches <paramref name="regex"/>. Null passes.</summary>
    public static ValidatorRule<string> Matches(Regex regex, string? message = null) =>
        Matches(regex, RuleFactory.Message<string>(message ?? $"Value must match the pattern '{regex}'."));

    /// <summary>Fails unless the string matches <paramref name="regex"/>. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> Matches(Regex regex, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(regex);

        return RuleFactory.Create<string>("MATCHES", v => v is null || regex.IsMatch(v), message);
    }

    /// <summary>Fails when the string matches <paramref name="pattern"/>. Null passes.</summary>
    public static ValidatorRule<string> NotMatches(string pattern, string? message = null) =>
        NotMatches(pattern, RuleFactory.Message<string>(message ?? $"Value must not match the pattern '{pattern}'."));

    /// <summary>Fails when the string matches <paramref name="pattern"/>. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> NotMatches(string pattern, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(pattern);
        var regex = new Regex(pattern, RegexOptions.CultureInvariant, RegexTimeout);

        return RuleFactory.Create<string>("NOT_MATCHES", v => v is null || !regex.IsMatch(v), message);
    }

    /// <summary>Fails when the string matches <paramref name="regex"/>. Null passes.</summary>
    public static ValidatorRule<string> NotMatches(Regex regex, string? message = null) =>
        NotMatches(regex, RuleFactory.Message<string>(message ?? $"Value must not match the pattern '{regex}'."));

    /// <summary>Fails when the string matches <paramref name="regex"/>. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> NotMatches(Regex regex, Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(regex);

        return RuleFactory.Create<string>("NOT_MATCHES", v => v is null || !regex.IsMatch(v), message);
    }

    /// <summary>Fails unless the string looks like an email address. Null passes.</summary>
    public static ValidatorRule<string> Email(string? message = null) =>
        Email(RuleFactory.Message<string>(message ?? "Value must be a valid email address."));

    /// <summary>Fails unless the string looks like an email address. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> Email(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("EMAIL", v => v is null || EmailRegex().IsMatch(v), message);
    }

    /// <summary>Fails unless the string is a valid card number (Luhn check; spaces and dashes allowed). Null passes.</summary>
    public static ValidatorRule<string> CreditCard(string? message = null) =>
        CreditCard(RuleFactory.Message<string>(message ?? "Value must be a valid credit card number."));

    /// <summary>Fails unless the string is a valid card number (Luhn check; spaces and dashes allowed). Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<string> CreditCard(Func<string, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<string>("CREDIT_CARD", v => v is null || IsCreditCard(v), message);
    }

    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant, 100)]
    private static partial Regex EmailRegex();

    private static bool IsCreditCard(string value)
    {
        var sum = 0;
        var digits = 0;
        var doubleDigit = false;

        for (var i = value.Length - 1; i >= 0; i--)
        {
            var c = value[i];

            if (c is ' ' or '-')
            {
                continue;
            }

            if (!char.IsAsciiDigit(c))
            {
                return false;
            }

            var digit = c - '0';

            if (doubleDigit && (digit *= 2) > 9)
            {
                digit -= 9;
            }

            sum += digit;
            digits++;
            doubleDigit = !doubleDigit;
        }

        return digits is >= 12 and <= 19 && sum % 10 == 0;
    }
}
