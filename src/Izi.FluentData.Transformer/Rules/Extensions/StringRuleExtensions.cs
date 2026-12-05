using System.Globalization;
using System.Text.RegularExpressions;

namespace Izi.FluentData.Transformer.Rules.Extensions;

/// <summary>Builder extensions for <see cref="StringRules"/>.</summary>
public static class StringRuleExtensions
{
    /// <summary>Removes leading and trailing whitespace. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Trim(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.Trim());

    /// <summary>Removes <paramref name="trimChars"/> from both ends. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Trim(this PropertyRuleBuilder<string> builder, params char[] trimChars) =>
        builder.AddRule(StringRules.Trim(trimChars));

    /// <summary>Removes leading whitespace. Null stays null.</summary>
    public static PropertyRuleBuilder<string> TrimStart(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.TrimStart());

    /// <summary>Removes trailing whitespace. Null stays null.</summary>
    public static PropertyRuleBuilder<string> TrimEnd(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.TrimEnd());

    /// <summary>Converts to upper case. Uses the invariant culture by default. Null stays null.</summary>
    public static PropertyRuleBuilder<string> ToUpper(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        builder.AddRule(StringRules.ToUpper(culture));

    /// <summary>Converts to lower case. Uses the invariant culture by default. Null stays null.</summary>
    public static PropertyRuleBuilder<string> ToLower(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        builder.AddRule(StringRules.ToLower(culture));

    /// <summary>Capitalizes the first letter of each word. Uses the invariant culture by default. Null stays null.</summary>
    public static PropertyRuleBuilder<string> ToTitleCase(this PropertyRuleBuilder<string> builder, CultureInfo? culture = null) =>
        builder.AddRule(StringRules.ToTitleCase(culture));

    /// <summary>Replaces every <paramref name="oldValue"/> with <paramref name="newValue"/>. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Replace(this PropertyRuleBuilder<string> builder, string oldValue, string? newValue) =>
        builder.AddRule(StringRules.Replace(oldValue, newValue));

    /// <summary>Replaces every match of <paramref name="regex"/> with <paramref name="replacement"/>. Null stays null.</summary>
    public static PropertyRuleBuilder<string> ReplaceRegex(this PropertyRuleBuilder<string> builder, Regex regex, string replacement) =>
        builder.AddRule(StringRules.ReplaceRegex(regex, replacement));

    /// <summary>Replaces every match of <paramref name="pattern"/> with <paramref name="replacement"/>. Null stays null.</summary>
    public static PropertyRuleBuilder<string> ReplaceRegex(this PropertyRuleBuilder<string> builder, string pattern, string replacement, RegexOptions options = RegexOptions.None) =>
        builder.AddRule(StringRules.ReplaceRegex(pattern, replacement, options));

    /// <summary>Removes all whitespace. Null stays null.</summary>
    public static PropertyRuleBuilder<string> RemoveWhitespace(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.RemoveWhitespace());

    /// <summary>Replaces every run of whitespace with a single space. Null stays null.</summary>
    public static PropertyRuleBuilder<string> CollapseWhitespace(this PropertyRuleBuilder<string> builder) =>
        builder.AddRule(StringRules.CollapseWhitespace());

    /// <summary>Takes the characters from <paramref name="startIndex"/> to the end. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Substring(this PropertyRuleBuilder<string> builder, int startIndex) =>
        builder.AddRule(StringRules.Substring(startIndex));

    /// <summary>Takes <paramref name="length"/> characters from <paramref name="startIndex"/>. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Substring(this PropertyRuleBuilder<string> builder, int startIndex, int length) =>
        builder.AddRule(StringRules.Substring(startIndex, length));

    /// <summary>Cuts the string to at most <paramref name="maxLength"/> characters. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Truncate(this PropertyRuleBuilder<string> builder, int maxLength) =>
        builder.AddRule(StringRules.Truncate(maxLength));

    /// <summary>Pads on the left to <paramref name="totalWidth"/> characters. Null stays null.</summary>
    public static PropertyRuleBuilder<string> PadLeft(this PropertyRuleBuilder<string> builder, int totalWidth, char paddingChar = ' ') =>
        builder.AddRule(StringRules.PadLeft(totalWidth, paddingChar));

    /// <summary>Pads on the right to <paramref name="totalWidth"/> characters. Null stays null.</summary>
    public static PropertyRuleBuilder<string> PadRight(this PropertyRuleBuilder<string> builder, int totalWidth, char paddingChar = ' ') =>
        builder.AddRule(StringRules.PadRight(totalWidth, paddingChar));

    /// <summary>Adds <paramref name="prefix"/> to the start. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Prepend(this PropertyRuleBuilder<string> builder, string prefix) =>
        builder.AddRule(StringRules.Prepend(prefix));

    /// <summary>Adds <paramref name="suffix"/> to the end. Null stays null.</summary>
    public static PropertyRuleBuilder<string> Append(this PropertyRuleBuilder<string> builder, string suffix) =>
        builder.AddRule(StringRules.Append(suffix));

    /// <summary>Replaces a null or empty string with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<string> DefaultIfEmpty(this PropertyRuleBuilder<string> builder, string defaultValue) =>
        builder.AddRule(StringRules.DefaultIfEmpty(defaultValue));

    /// <summary>Replaces a null, empty or whitespace string with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<string> DefaultIfNullOrWhiteSpace(this PropertyRuleBuilder<string> builder, string defaultValue) =>
        builder.AddRule(StringRules.DefaultIfNullOrWhiteSpace(defaultValue));
}
