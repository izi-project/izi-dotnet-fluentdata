using System.Text.RegularExpressions;

namespace Izi.FluentData.Validation.Rules.Extensions;

/// <summary>Builder extensions for <see cref="StringRules"/>.</summary>
public static class StringRuleExtensions
{
    /// <summary>Fails when the string is null, empty or whitespace.</summary>
    public static PropertyRuleBuilder<T, string> NotEmpty<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.NotEmpty(message));

    /// <summary>Fails when the string is null, empty or whitespace. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> NotEmpty<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.NotEmpty(message));

    /// <summary>Fails unless the string is null, empty or whitespace.</summary>
    public static PropertyRuleBuilder<T, string> Empty<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.Empty(message));

    /// <summary>Fails unless the string is null, empty or whitespace. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> Empty<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.Empty(message));

    /// <summary>Fails unless the string has exactly <paramref name="length"/> characters. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int length, string? message = null) =>
        builder.AddRule(StringRules.Length(length, message));

    /// <summary>Fails unless the string has exactly <paramref name="length"/> characters. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int length, Func<string, string> message) =>
        builder.AddRule(StringRules.Length(length, message));

    /// <summary>Fails unless the string has between <paramref name="min"/> and <paramref name="max"/> characters. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int min, int max, string? message = null) =>
        builder.AddRule(StringRules.Length(min, max, message));

    /// <summary>Fails unless the string has between <paramref name="min"/> and <paramref name="max"/> characters. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int min, int max, Func<string, string> message) =>
        builder.AddRule(StringRules.Length(min, max, message));

    /// <summary>Fails when the string has fewer than <paramref name="min"/> characters. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> MinLength<T>(this PropertyRuleBuilder<T, string> builder, int min, string? message = null) =>
        builder.AddRule(StringRules.MinLength(min, message));

    /// <summary>Fails when the string has fewer than <paramref name="min"/> characters. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> MinLength<T>(this PropertyRuleBuilder<T, string> builder, int min, Func<string, string> message) =>
        builder.AddRule(StringRules.MinLength(min, message));

    /// <summary>Fails when the string has more than <paramref name="max"/> characters. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> MaxLength<T>(this PropertyRuleBuilder<T, string> builder, int max, string? message = null) =>
        builder.AddRule(StringRules.MaxLength(max, message));

    /// <summary>Fails when the string has more than <paramref name="max"/> characters. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> MaxLength<T>(this PropertyRuleBuilder<T, string> builder, int max, Func<string, string> message) =>
        builder.AddRule(StringRules.MaxLength(max, message));

    /// <summary>Fails unless the string matches <paramref name="pattern"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, string? message = null) =>
        builder.AddRule(StringRules.Matches(pattern, message));

    /// <summary>Fails unless the string matches <paramref name="pattern"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, Func<string, string> message) =>
        builder.AddRule(StringRules.Matches(pattern, message));

    /// <summary>Fails unless the string matches <paramref name="regex"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, string? message = null) =>
        builder.AddRule(StringRules.Matches(regex, message));

    /// <summary>Fails unless the string matches <paramref name="regex"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, Func<string, string> message) =>
        builder.AddRule(StringRules.Matches(regex, message));

    /// <summary>Fails when the string matches <paramref name="pattern"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, string? message = null) =>
        builder.AddRule(StringRules.NotMatches(pattern, message));

    /// <summary>Fails when the string matches <paramref name="pattern"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, Func<string, string> message) =>
        builder.AddRule(StringRules.NotMatches(pattern, message));

    /// <summary>Fails when the string matches <paramref name="regex"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, string? message = null) =>
        builder.AddRule(StringRules.NotMatches(regex, message));

    /// <summary>Fails when the string matches <paramref name="regex"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, Func<string, string> message) =>
        builder.AddRule(StringRules.NotMatches(regex, message));

    /// <summary>Fails unless the string looks like an email address. Null passes.</summary>
    public static PropertyRuleBuilder<T, string> Email<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.Email(message));

    /// <summary>Fails unless the string looks like an email address. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> Email<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.Email(message));

    /// <summary>Fails unless the string is a valid card number (Luhn check; spaces and dashes allowed). Null passes.</summary>
    public static PropertyRuleBuilder<T, string> CreditCard<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.CreditCard(message));

    /// <summary>Fails unless the string is a valid card number (Luhn check; spaces and dashes allowed). Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, string> CreditCard<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.CreditCard(message));
}
