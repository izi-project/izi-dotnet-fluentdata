using Izi.FluentData.Transformer.Rules;

namespace Izi.FluentData.Transformer.Tests;

public class DefaultRuleTests
{
    private static T Run<T>(TransformerRule<T> rule, T value) => rule.TransformAsync(value).Result;

    [Fact]
    public void DefaultIf_uses_the_predicate()
    {
        var rule = DefaultRules.DefaultIf<int>(v => v < 0, 0);

        Assert.Equal(0, Run(rule, -5));
        Assert.Equal(5, Run(rule, 5));
    }

    [Fact]
    public void DefaultIf_rejects_null_predicate()
    {
        Assert.Throws<ArgumentNullException>(() => DefaultRules.DefaultIf<int>(null!, 0));
    }

    [Fact]
    public void DefaultIfNull_replaces_only_null()
    {
        Assert.Equal("x", Run(DefaultRules.DefaultIfNull<string?>("x"), null));
        Assert.Equal("a", Run(DefaultRules.DefaultIfNull<string?>("x"), "a"));
        Assert.Equal(7, Run(DefaultRules.DefaultIfNull<int?>(7), null));
    }

    [Fact]
    public void DefaultIfDefault_replaces_the_type_default()
    {
        var id = Guid.NewGuid();

        Assert.Equal(id, Run(DefaultRules.DefaultIfDefault(id), Guid.Empty));
        Assert.Equal(3, Run(DefaultRules.DefaultIfDefault(3), 0));
        Assert.Equal(1, Run(DefaultRules.DefaultIfDefault(3), 1));
    }

    [Fact]
    public void DefaultIfMinValue_and_MaxValue()
    {
        Assert.Equal(0, Run(DefaultRules.DefaultIfMinValue(0), int.MinValue));
        Assert.Equal(0, Run(DefaultRules.DefaultIfMaxValue(0), int.MaxValue));
        Assert.Equal(5, Run(DefaultRules.DefaultIfMaxValue(0), 5));
    }
}
