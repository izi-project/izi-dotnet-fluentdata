using System.Globalization;
using System.Text.RegularExpressions;

namespace Izi.FluentData.Transformer.Rules;

public static partial class StringRules
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    [GeneratedRegex(@"\s+", RegexOptions.None, 100)]
    private static partial Regex Whitespace();

    public static TransformerRule<string> Trim() =>
        RuleFactory.Create<string>("TRIM", v => v?.Trim()!);

    public static TransformerRule<string> Trim(params char[] trimChars) =>
        RuleFactory.Create<string>("TRIM", v => v?.Trim(trimChars)!);

    public static TransformerRule<string> TrimStart() =>
        RuleFactory.Create<string>("TRIM_START", v => v?.TrimStart()!);

    public static TransformerRule<string> TrimEnd() =>
        RuleFactory.Create<string>("TRIM_END", v => v?.TrimEnd()!);

    public static TransformerRule<string> ToUpper(CultureInfo? culture = null) =>
        RuleFactory.Create<string>("TO_UPPER", v => v?.ToUpper(culture ?? CultureInfo.InvariantCulture)!);

    public static TransformerRule<string> ToLower(CultureInfo? culture = null) =>
        RuleFactory.Create<string>("TO_LOWER", v => v?.ToLower(culture ?? CultureInfo.InvariantCulture)!);

    public static TransformerRule<string> ToTitleCase(CultureInfo? culture = null) =>
        RuleFactory.Create<string>("TO_TITLE_CASE", v => v is null ? v! : (culture ?? CultureInfo.InvariantCulture).TextInfo.ToTitleCase(v));

    public static TransformerRule<string> Replace(string oldValue, string? newValue) =>
        RuleFactory.Create<string>("REPLACE", v => v?.Replace(oldValue, newValue)!);

    public static TransformerRule<string> ReplaceRegex(Regex regex, string replacement)
    {
        ArgumentNullException.ThrowIfNull(regex);
        return RuleFactory.Create<string>("REPLACE_REGEX", v => v is null ? v! : regex.Replace(v, replacement));
    }

    public static TransformerRule<string> ReplaceRegex(string pattern, string replacement, RegexOptions options = RegexOptions.None) =>
        ReplaceRegex(new Regex(pattern, options, RegexTimeout), replacement);

    public static TransformerRule<string> RemoveWhitespace() =>
        RuleFactory.Create<string>("REMOVE_WHITESPACE", v => v is null ? v! : Whitespace().Replace(v, string.Empty));

    public static TransformerRule<string> CollapseWhitespace() =>
        RuleFactory.Create<string>("COLLAPSE_WHITESPACE", v => v is null ? v! : Whitespace().Replace(v, " "));

    public static TransformerRule<string> Substring(int startIndex) =>
        RuleFactory.Create<string>("SUBSTRING", v => v?.Substring(startIndex)!);

    public static TransformerRule<string> Substring(int startIndex, int length) =>
        RuleFactory.Create<string>("SUBSTRING", v => v?.Substring(startIndex, length)!);

    public static TransformerRule<string> Truncate(int maxLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxLength);
        return RuleFactory.Create<string>("TRUNCATE", v => v is null || v.Length <= maxLength ? v! : v[..maxLength]);
    }

    public static TransformerRule<string> PadLeft(int totalWidth, char paddingChar = ' ') =>
        RuleFactory.Create<string>("PAD_LEFT", v => v?.PadLeft(totalWidth, paddingChar)!);

    public static TransformerRule<string> PadRight(int totalWidth, char paddingChar = ' ') =>
        RuleFactory.Create<string>("PAD_RIGHT", v => v?.PadRight(totalWidth, paddingChar)!);

    public static TransformerRule<string> Prepend(string prefix) =>
        RuleFactory.Create<string>("PREPEND", v => v is null ? v! : prefix + v);

    public static TransformerRule<string> Append(string suffix) =>
        RuleFactory.Create<string>("APPEND", v => v is null ? v! : v + suffix);

    public static TransformerRule<string> DefaultIfEmpty(string defaultValue) =>
        RuleFactory.Create<string>("DEFAULT_IF_EMPTY", v => string.IsNullOrEmpty(v) ? defaultValue : v);

    public static TransformerRule<string> DefaultIfNullOrWhiteSpace(string defaultValue) =>
        RuleFactory.Create<string>("DEFAULT_IF_NULL_OR_WHITESPACE", v => string.IsNullOrWhiteSpace(v) ? defaultValue : v);
}
