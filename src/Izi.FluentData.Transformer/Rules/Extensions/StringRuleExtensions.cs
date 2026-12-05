using System.Globalization;
using System.Text.RegularExpressions;

namespace Izi.FluentData.Transformer.Rules.Extensions;

public static class StringRuleExtensions
{
    public static PropertyRuleBuilder<string> Trim(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.Trim());

    public static PropertyRuleBuilder<string> Trim(this PropertyRuleBuilder<string> builder, params char[] trimChars) =>
        builder.AddRule(StringRules.Trim(trimChars));

    public static PropertyRuleBuilder<string> TrimStart(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.TrimStart());

    public static PropertyRuleBuilder<string> TrimEnd(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.TrimEnd());

    public static PropertyRuleBuilder<string> ToUpper(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        builder.AddRule(StringRules.ToUpper(culture));

    public static PropertyRuleBuilder<string> ToLower(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        builder.AddRule(StringRules.ToLower(culture));

    public static PropertyRuleBuilder<string> ToTitleCase(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        builder.AddRule(StringRules.ToTitleCase(culture));

    public static PropertyRuleBuilder<string> Replace(this PropertyRuleBuilder<string> builder, string oldValue, string? newValue) =>
        builder.AddRule(StringRules.Replace(oldValue, newValue));

    public static PropertyRuleBuilder<string> ReplaceRegex(this PropertyRuleBuilder<string> builder, Regex regex, string replacement) =>
        builder.AddRule(StringRules.ReplaceRegex(regex, replacement));

    public static PropertyRuleBuilder<string> ReplaceRegex(this PropertyRuleBuilder<string> builder, string pattern, string replacement, RegexOptions options = RegexOptions.None) =>
        builder.AddRule(StringRules.ReplaceRegex(pattern, replacement, options));

    public static PropertyRuleBuilder<string> RemoveWhitespace(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.RemoveWhitespace());

    public static PropertyRuleBuilder<string> CollapseWhitespace(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.CollapseWhitespace());

    public static PropertyRuleBuilder<string> Substring(this PropertyRuleBuilder<string> builder, int startIndex) =>
        builder.AddRule(StringRules.Substring(startIndex));

    public static PropertyRuleBuilder<string> Substring(this PropertyRuleBuilder<string> builder, int startIndex, int length) =>
        builder.AddRule(StringRules.Substring(startIndex, length));

    public static PropertyRuleBuilder<string> Truncate(this PropertyRuleBuilder<string> builder, int maxLength) =>
        builder.AddRule(StringRules.Truncate(maxLength));

    public static PropertyRuleBuilder<string> PadLeft(this PropertyRuleBuilder<string> builder, int totalWidth, char paddingChar = ' ') =>
        builder.AddRule(StringRules.PadLeft(totalWidth, paddingChar));

    public static PropertyRuleBuilder<string> PadRight(this PropertyRuleBuilder<string> builder, int totalWidth, char paddingChar = ' ') =>
        builder.AddRule(StringRules.PadRight(totalWidth, paddingChar));

    public static PropertyRuleBuilder<string> Prepend(this PropertyRuleBuilder<string> builder, string prefix) =>
        builder.AddRule(StringRules.Prepend(prefix));

    public static PropertyRuleBuilder<string> Append(this PropertyRuleBuilder<string> builder, string suffix) =>
        builder.AddRule(StringRules.Append(suffix));

    public static PropertyRuleBuilder<string> DefaultIfEmpty(this PropertyRuleBuilder<string> builder, string defaultValue) =>
        builder.AddRule(StringRules.DefaultIfEmpty(defaultValue));

    public static PropertyRuleBuilder<string> DefaultIfNullOrWhiteSpace(this PropertyRuleBuilder<string> builder, string defaultValue) =>
        builder.AddRule(StringRules.DefaultIfNullOrWhiteSpace(defaultValue));
}
