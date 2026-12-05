using Izi.FluentData.Validation.Rules;
using static Izi.FluentData.Validation.Tests.RuleTestHelpers;

namespace Izi.FluentData.Validation.Tests;

public class GeneralRuleTests
{
    [Fact]
    public void NotNull_and_Null()
    {
        Assert.True(Passes(GeneralRules.NotNull<string?>(), "a"));
        Assert.False(Passes(GeneralRules.NotNull<string?>(), null));
        Assert.False(Passes(GeneralRules.NotNull<int?>(), null));
        Assert.True(Passes(GeneralRules.Null<string?>(), null));
        Assert.False(Passes(GeneralRules.Null<string?>(), "a"));
    }

    [Fact]
    public void NotDefault()
    {
        Assert.False(Passes(GeneralRules.NotDefault<Guid>(), Guid.Empty));
        Assert.True(Passes(GeneralRules.NotDefault<Guid>(), Guid.NewGuid()));
        Assert.False(Passes(GeneralRules.NotDefault<int>(), 0));
        Assert.False(Passes(GeneralRules.NotDefault<string?>(), null));
    }

    [Fact]
    public void Equal_and_NotEqual()
    {
        Assert.True(Passes(GeneralRules.Equal(5), 5));
        Assert.False(Passes(GeneralRules.Equal(5), 6));
        Assert.True(Passes(GeneralRules.NotEqual("a"), "b"));
        Assert.False(Passes(GeneralRules.NotEqual("a"), "a"));
        Assert.Equal("Value must be equal to 5.", Error(GeneralRules.Equal(5), 6).Message);
    }

    [Fact]
    public void In_and_NotIn()
    {
        Assert.True(Passes(GeneralRules.In(["a", "b"]), "a"));
        Assert.False(Passes(GeneralRules.In(["a", "b"]), "c"));
        Assert.True(Passes(GeneralRules.In<string?>(["a"]), null));
        Assert.True(Passes(GeneralRules.NotIn(["a", "b"]), "c"));
        Assert.False(Passes(GeneralRules.NotIn(["a", "b"]), "a"));
        Assert.Equal("Value must be one of: a, b.", Error(GeneralRules.In(["a", "b"]), "c").Message);
    }

    [Fact]
    public void Must_and_MustAsync()
    {
        Assert.True(Passes(GeneralRules.Must<int>(v => v % 2 == 0), 2));
        Assert.False(Passes(GeneralRules.Must<int>(v => v % 2 == 0), 3));
        Assert.True(Passes(GeneralRules.MustAsync<int>(async (v, _) => { await Task.Yield(); return v > 0; }), 1));
        Assert.False(Passes(GeneralRules.MustAsync<int>(async (v, _) => { await Task.Yield(); return v > 0; }), 0));
        Assert.Equal("MUST", Error(GeneralRules.Must<int>(_ => false), 1).RuleName);
    }

    [Fact]
    public void Custom_messages()
    {
        Assert.Equal("Required.", Error(GeneralRules.NotNull<string?>("Required."), null).Message);
        Assert.Equal("7 is odd.", Error(GeneralRules.Must<int>(v => v % 2 == 0, v => $"{v} is odd."), 7).Message);
    }

    [Fact]
    public void Arguments_are_checked()
    {
        Assert.Throws<ArgumentNullException>(() => GeneralRules.Must<int>(null!));
        Assert.Throws<ArgumentNullException>(() => GeneralRules.MustAsync<int>(null!));
        Assert.Throws<ArgumentNullException>(() => GeneralRules.In<int>(null!));
        Assert.Throws<ArgumentNullException>(() => GeneralRules.NotNull<int>((Func<int, string>)null!));
    }
}
