using System.Globalization;
using System.Text.RegularExpressions;

namespace Izi.FluentData.Transformer.Rules;

public static partial class StringRules
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    [GeneratedRegex(@"\s+", RegexOptions.None, 100)]
    private static partial Regex Whitespace();

    public static PropertyRuleBuilder<string> Trim(this PropertyRuleBuilder<string> builder) =>
        RuleFactory.Add(builder, "TRIM", v => v?.Trim()!);

    public static PropertyRuleBuilder<string> Trim(this PropertyRuleBuilder<string> builder, params char[] trimChars) =>
        RuleFactory.Add(builder, "TRIM", v => v?.Trim(trimChars)!);

    public static PropertyRuleBuilder<string> TrimStart(this PropertyRuleBuilder<string> builder) =>
        RuleFactory.Add(builder, "TRIM_START", v => v?.TrimStart()!);

    public static PropertyRuleBuilder<string> TrimEnd(this PropertyRuleBuilder<string> builder) =>
        RuleFactory.Add(builder, "TRIM_END", v => v?.TrimEnd()!);

    public static PropertyRuleBuilder<string> ToUpper(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        RuleFactory.Add(builder, "TO_UPPER", v => v?.ToUpper(culture ?? CultureInfo.InvariantCulture)!);

    public static PropertyRuleBuilder<string> ToLower(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        RuleFactory.Add(builder, "TO_LOWER", v => v?.ToLower(culture ?? CultureInfo.InvariantCulture)!);

    public static PropertyRuleBuilder<string> ToTitleCase(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        RuleFactory.Add(builder, "TO_TITLE_CASE", v => v is null ? v! : (culture ?? CultureInfo.InvariantCulture).TextInfo.ToTitleCase(v));

    public static PropertyRuleBuilder<string> Replace(this PropertyRuleBuilder<string> builder, string oldValue, string? newValue) =>
        RuleFactory.Add(builder, "REPLACE", v => v?.Replace(oldValue, newValue)!);

    public static PropertyRuleBuilder<string> ReplaceRegex(this PropertyRuleBuilder<string> builder, Regex regex, string replacement)
    {
        ArgumentNullException.ThrowIfNull(regex);
        return RuleFactory.Add(builder, "REPLACE_REGEX", v => v is null ? v! : regex.Replace(v, replacement));
    }

    public static PropertyRuleBuilder<string> ReplaceRegex(this PropertyRuleBuilder<string> builder, string pattern, string replacement, RegexOptions options = RegexOptions.None) =>
        builder.ReplaceRegex(new Regex(pattern, options, RegexTimeout), replacement);

    public static PropertyRuleBuilder<string> RemoveWhitespace(this PropertyRuleBuilder<string> builder) =>
        RuleFactory.Add(builder, "REMOVE_WHITESPACE", v => v is null ? v! : Whitespace().Replace(v, string.Empty));

    public static PropertyRuleBuilder<string> CollapseWhitespace(this PropertyRuleBuilder<string> builder) =>
        RuleFactory.Add(builder, "COLLAPSE_WHITESPACE", v => v is null ? v! : Whitespace().Replace(v, " "));

    public static PropertyRuleBuilder<string> Substring(this PropertyRuleBuilder<string> builder, int startIndex) =>
        RuleFactory.Add(builder, "SUBSTRING", v => v?.Substring(startIndex)!);

    public static PropertyRuleBuilder<string> Substring(this PropertyRuleBuilder<string> builder, int startIndex, int length) =>
        RuleFactory.Add(builder, "SUBSTRING", v => v?.Substring(startIndex, length)!);

    public static PropertyRuleBuilder<string> Truncate(this PropertyRuleBuilder<string> builder, int maxLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxLength);
        return RuleFactory.Add(builder, "TRUNCATE", v => v is null || v.Length <= maxLength ? v! : v[..maxLength]);
    }

    public static PropertyRuleBuilder<string> PadLeft(this PropertyRuleBuilder<string> builder, int totalWidth, char paddingChar = ' ') =>
        RuleFactory.Add(builder, "PAD_LEFT", v => v?.PadLeft(totalWidth, paddingChar)!);

    public static PropertyRuleBuilder<string> PadRight(this PropertyRuleBuilder<string> builder, int totalWidth, char paddingChar = ' ') =>
        RuleFactory.Add(builder, "PAD_RIGHT", v => v?.PadRight(totalWidth, paddingChar)!);

    public static PropertyRuleBuilder<string> Prepend(this PropertyRuleBuilder<string> builder, string prefix) =>
        RuleFactory.Add(builder, "PREPEND", v => v is null ? v! : prefix + v);

    public static PropertyRuleBuilder<string> Append(this PropertyRuleBuilder<string> builder, string suffix) =>
        RuleFactory.Add(builder, "APPEND", v => v is null ? v! : v + suffix);

    public static PropertyRuleBuilder<string> DefaultIfEmpty(this PropertyRuleBuilder<string> builder, string defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_EMPTY", v => string.IsNullOrEmpty(v) ? defaultValue : v);

    public static PropertyRuleBuilder<string> DefaultIfNullOrWhiteSpace(this PropertyRuleBuilder<string> builder, string defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_NULL_OR_WHITESPACE", v => string.IsNullOrWhiteSpace(v) ? defaultValue : v);
}
