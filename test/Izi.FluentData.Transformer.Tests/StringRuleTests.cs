using System.Globalization;
using System.Text.RegularExpressions;
using Izi.FluentData.Transformer.Rules;

namespace Izi.FluentData.Transformer.Tests;

public class StringRuleTests
{
    private static string Run(TransformerRule<string> rule, string value) => rule.TransformAsync(value).Result;

    public static TheoryData<TransformerRule<string>, string, string> Cases => new()
    {
        { StringRules.Trim(), "  a b  ", "a b" },
        { StringRules.Trim('-', '_'), "-_a_-", "a" },
        { StringRules.TrimStart(), "  a  ", "a  " },
        { StringRules.TrimEnd(), "  a  ", "  a" },
        { StringRules.ToUpper(), "abc", "ABC" },
        { StringRules.ToLower(), "ABC", "abc" },
        { StringRules.ToUpper(new CultureInfo("tr-TR")), "i", "İ" },
        { StringRules.ToTitleCase(), "hello world", "Hello World" },
        { StringRules.Replace("a", "o"), "banana", "bonono" },
        { StringRules.Replace("a", null), "banana", "bnn" },
        { StringRules.ReplaceRegex(@"\d", "#"), "a1b2", "a#b#" },
        { StringRules.ReplaceRegex(new Regex("[aeiou]"), ""), "banana", "bnn" },
        { StringRules.RemoveWhitespace(), " a \t b\n c ", "abc" },
        { StringRules.CollapseWhitespace(), "a   b \t\n c", "a b c" },
        { StringRules.Substring(2), "abcdef", "cdef" },
        { StringRules.Substring(1, 3), "abcdef", "bcd" },
        { StringRules.Truncate(3), "abcdef", "abc" },
        { StringRules.Truncate(10), "abc", "abc" },
        { StringRules.PadLeft(5, '0'), "42", "00042" },
        { StringRules.PadRight(4), "ab", "ab  " },
        { StringRules.Prepend("+351 "), "912", "+351 912" },
        { StringRules.Append("!"), "hi", "hi!" },
        { StringRules.DefaultIfEmpty("N/A"), "", "N/A" },
        { StringRules.DefaultIfEmpty("N/A"), " ", " " },
        { StringRules.DefaultIfNullOrWhiteSpace("N/A"), "  ", "N/A" },
        { StringRules.DefaultIfNullOrWhiteSpace("N/A"), "x", "x" },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Transforms_the_value(TransformerRule<string> rule, string input, string expected)
    {
        Assert.Equal(expected, Run(rule, input));
    }

    public static TheoryData<TransformerRule<string>> NullSafeRules => new()
    {
        StringRules.Trim(), StringRules.Trim('-'), StringRules.TrimStart(), StringRules.TrimEnd(),
        StringRules.ToUpper(), StringRules.ToLower(), StringRules.ToTitleCase(),
        StringRules.Replace("a", "b"), StringRules.ReplaceRegex("a", "b"),
        StringRules.RemoveWhitespace(), StringRules.CollapseWhitespace(),
        StringRules.Substring(1), StringRules.Substring(0, 1), StringRules.Truncate(1),
        StringRules.PadLeft(3), StringRules.PadRight(3), StringRules.Prepend("a"), StringRules.Append("a"),
    };

    [Theory]
    [MemberData(nameof(NullSafeRules))]
    public void Null_passes_through(TransformerRule<string> rule)
    {
        Assert.Null(Run(rule, null!));
    }

    [Fact]
    public void Default_rules_replace_null()
    {
        Assert.Equal("N/A", Run(StringRules.DefaultIfEmpty("N/A"), null!));
        Assert.Equal("N/A", Run(StringRules.DefaultIfNullOrWhiteSpace("N/A"), null!));
    }

    [Fact]
    public void Truncate_rejects_negative_length()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StringRules.Truncate(-1));
    }

    [Fact]
    public void Rules_have_names()
    {
        Assert.Equal("TRIM", StringRules.Trim().RuleName);
        Assert.Equal("COLLAPSE_WHITESPACE", StringRules.CollapseWhitespace().RuleName);
    }
}
