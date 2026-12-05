using System.Text.RegularExpressions;

namespace Izi.FluentData.Validation.Rules.Extensions;

public static class StringRuleExtensions
{
    public static PropertyRuleBuilder<T, string> NotEmpty<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.NotEmpty(message));

    public static PropertyRuleBuilder<T, string> NotEmpty<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.NotEmpty(message));

    public static PropertyRuleBuilder<T, string> Empty<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.Empty(message));

    public static PropertyRuleBuilder<T, string> Empty<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.Empty(message));

    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int length, string? message = null) =>
        builder.AddRule(StringRules.Length(length, message));

    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int length, Func<string, string> message) =>
        builder.AddRule(StringRules.Length(length, message));

    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int min, int max, string? message = null) =>
        builder.AddRule(StringRules.Length(min, max, message));

    public static PropertyRuleBuilder<T, string> Length<T>(this PropertyRuleBuilder<T, string> builder, int min, int max, Func<string, string> message) =>
        builder.AddRule(StringRules.Length(min, max, message));

    public static PropertyRuleBuilder<T, string> MinLength<T>(this PropertyRuleBuilder<T, string> builder, int min, string? message = null) =>
        builder.AddRule(StringRules.MinLength(min, message));

    public static PropertyRuleBuilder<T, string> MinLength<T>(this PropertyRuleBuilder<T, string> builder, int min, Func<string, string> message) =>
        builder.AddRule(StringRules.MinLength(min, message));

    public static PropertyRuleBuilder<T, string> MaxLength<T>(this PropertyRuleBuilder<T, string> builder, int max, string? message = null) =>
        builder.AddRule(StringRules.MaxLength(max, message));

    public static PropertyRuleBuilder<T, string> MaxLength<T>(this PropertyRuleBuilder<T, string> builder, int max, Func<string, string> message) =>
        builder.AddRule(StringRules.MaxLength(max, message));

    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, string? message = null) =>
        builder.AddRule(StringRules.Matches(pattern, message));

    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, Func<string, string> message) =>
        builder.AddRule(StringRules.Matches(pattern, message));

    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, string? message = null) =>
        builder.AddRule(StringRules.Matches(regex, message));

    public static PropertyRuleBuilder<T, string> Matches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, Func<string, string> message) =>
        builder.AddRule(StringRules.Matches(regex, message));

    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, string? message = null) =>
        builder.AddRule(StringRules.NotMatches(pattern, message));

    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, string pattern, Func<string, string> message) =>
        builder.AddRule(StringRules.NotMatches(pattern, message));

    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, string? message = null) =>
        builder.AddRule(StringRules.NotMatches(regex, message));

    public static PropertyRuleBuilder<T, string> NotMatches<T>(this PropertyRuleBuilder<T, string> builder, Regex regex, Func<string, string> message) =>
        builder.AddRule(StringRules.NotMatches(regex, message));

    public static PropertyRuleBuilder<T, string> Email<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.Email(message));

    public static PropertyRuleBuilder<T, string> Email<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.Email(message));

    public static PropertyRuleBuilder<T, string> CreditCard<T>(this PropertyRuleBuilder<T, string> builder, string? message = null) =>
        builder.AddRule(StringRules.CreditCard(message));

    public static PropertyRuleBuilder<T, string> CreditCard<T>(this PropertyRuleBuilder<T, string> builder, Func<string, string> message) =>
        builder.AddRule(StringRules.CreditCard(message));
}
