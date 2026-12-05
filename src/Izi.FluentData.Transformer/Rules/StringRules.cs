using System.Globalization;
using System.Text.RegularExpressions;

namespace Izi.FluentData.Transformer.Rules;

/// <summary>Transformation rules for strings.</summary>
public static partial class StringRules
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);

    [GeneratedRegex(@"\s+", RegexOptions.None, 100)]
    private static partial Regex Whitespace();

    /// <summary>Removes leading and trailing whitespace. Null stays null.</summary>
    public static TransformerRule<string> Trim() =>
        RuleFactory.Create<string>("TRIM", v => v?.Trim()!);

    /// <summary>Removes <paramref name="trimChars"/> from both ends. Null stays null.</summary>
    public static TransformerRule<string> Trim(params char[] trimChars) =>
        RuleFactory.Create<string>("TRIM", v => v?.Trim(trimChars)!);

    /// <summary>Removes leading whitespace. Null stays null.</summary>
    public static TransformerRule<string> TrimStart() =>
        RuleFactory.Create<string>("TRIM_START", v => v?.TrimStart()!);

    /// <summary>Removes trailing whitespace. Null stays null.</summary>
    public static TransformerRule<string> TrimEnd() =>
        RuleFactory.Create<string>("TRIM_END", v => v?.TrimEnd()!);

    /// <summary>Converts to upper case. Uses the invariant culture by default. Null stays null.</summary>
    public static TransformerRule<string> ToUpper(CultureInfo? culture = null) =>
        RuleFactory.Create<string>("TO_UPPER", v => v?.ToUpper(culture ?? CultureInfo.InvariantCulture)!);

    /// <summary>Converts to lower case. Uses the invariant culture by default. Null stays null.</summary>
    public static TransformerRule<string> ToLower(CultureInfo? culture = null) =>
        RuleFactory.Create<string>("TO_LOWER", v => v?.ToLower(culture ?? CultureInfo.InvariantCulture)!);

    /// <summary>Capitalizes the first letter of each word. Uses the invariant culture by default. Null stays null.</summary>
    public static TransformerRule<string> ToTitleCase(CultureInfo? culture = null) =>
        RuleFactory.Create<string>("TO_TITLE_CASE", v => v is null ? v! : (culture ?? CultureInfo.InvariantCulture).TextInfo.ToTitleCase(v));

    /// <summary>Replaces every <paramref name="oldValue"/> with <paramref name="newValue"/>. Null stays null.</summary>
    public static TransformerRule<string> Replace(string oldValue, string? newValue) =>
        RuleFactory.Create<string>("REPLACE", v => v?.Replace(oldValue, newValue)!);

    /// <summary>Replaces every match of <paramref name="regex"/> with <paramref name="replacement"/>. Null stays null.</summary>
    public static TransformerRule<string> ReplaceRegex(Regex regex, string replacement)
    {
        ArgumentNullException.ThrowIfNull(regex);
        return RuleFactory.Create<string>("REPLACE_REGEX", v => v is null ? v! : regex.Replace(v, replacement));
    }

    /// <summary>Replaces every match of <paramref name="pattern"/> with <paramref name="replacement"/>. Null stays null.</summary>
    public static TransformerRule<string> ReplaceRegex(string pattern, string replacement, RegexOptions options = RegexOptions.None) =>
        ReplaceRegex(new Regex(pattern, options, RegexTimeout), replacement);

    /// <summary>Removes all whitespace. Null stays null.</summary>
    public static TransformerRule<string> RemoveWhitespace() =>
        RuleFactory.Create<string>("REMOVE_WHITESPACE", v => v is null ? v! : Whitespace().Replace(v, string.Empty));

    /// <summary>Replaces every run of whitespace with a single space. Null stays null.</summary>
    public static TransformerRule<string> CollapseWhitespace() =>
        RuleFactory.Create<string>("COLLAPSE_WHITESPACE", v => v is null ? v! : Whitespace().Replace(v, " "));

    /// <summary>Takes the characters from <paramref name="startIndex"/> to the end. Null stays null.</summary>
    public static TransformerRule<string> Substring(int startIndex) =>
        RuleFactory.Create<string>("SUBSTRING", v => v?.Substring(startIndex)!);

    /// <summary>Takes <paramref name="length"/> characters from <paramref name="startIndex"/>. Null stays null.</summary>
    public static TransformerRule<string> Substring(int startIndex, int length) =>
        RuleFactory.Create<string>("SUBSTRING", v => v?.Substring(startIndex, length)!);

    /// <summary>Cuts the string to at most <paramref name="maxLength"/> characters. Null stays null.</summary>
    public static TransformerRule<string> Truncate(int maxLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxLength);
        return RuleFactory.Create<string>("TRUNCATE", v => v is null || v.Length <= maxLength ? v! : v[..maxLength]);
    }

    /// <summary>Pads on the left to <paramref name="totalWidth"/> characters. Null stays null.</summary>
    public static TransformerRule<string> PadLeft(int totalWidth, char paddingChar = ' ') =>
        RuleFactory.Create<string>("PAD_LEFT", v => v?.PadLeft(totalWidth, paddingChar)!);

    /// <summary>Pads on the right to <paramref name="totalWidth"/> characters. Null stays null.</summary>
    public static TransformerRule<string> PadRight(int totalWidth, char paddingChar = ' ') =>
        RuleFactory.Create<string>("PAD_RIGHT", v => v?.PadRight(totalWidth, paddingChar)!);

    /// <summary>Adds <paramref name="prefix"/> to the start. Null stays null.</summary>
    public static TransformerRule<string> Prepend(string prefix) =>
        RuleFactory.Create<string>("PREPEND", v => v is null ? v! : prefix + v);

    /// <summary>Adds <paramref name="suffix"/> to the end. Null stays null.</summary>
    public static TransformerRule<string> Append(string suffix) =>
        RuleFactory.Create<string>("APPEND", v => v is null ? v! : v + suffix);

    /// <summary>Replaces a null or empty string with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<string> DefaultIfEmpty(string defaultValue) =>
        RuleFactory.Create<string>("DEFAULT_IF_EMPTY", v => string.IsNullOrEmpty(v) ? defaultValue : v);

    /// <summary>Replaces a null, empty or whitespace string with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<string> DefaultIfNullOrWhiteSpace(string defaultValue) =>
        RuleFactory.Create<string>("DEFAULT_IF_NULL_OR_WHITESPACE", v => string.IsNullOrWhiteSpace(v) ? defaultValue : v);
}
