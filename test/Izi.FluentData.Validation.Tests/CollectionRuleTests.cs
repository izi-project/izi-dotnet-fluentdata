using Izi.FluentData.Validation.Rules;
using static Izi.FluentData.Validation.Tests.RuleTestHelpers;

namespace Izi.FluentData.Validation.Tests;

public class CollectionRuleTests
{
    private static IEnumerable<int> Lazy(int count)
    {
        for (var i = 0; i < count; i++)
        {
            yield return i;
        }
    }

    [Fact]
    public void NotEmpty_and_Empty()
    {
        Assert.True(Passes(CollectionRules.NotEmpty<List<int>>(), [1]));
        Assert.False(Passes(CollectionRules.NotEmpty<List<int>>(), []));
        Assert.False(Passes(CollectionRules.NotEmpty<List<int>?>(), null));
        Assert.True(Passes(CollectionRules.Empty<int[]>(), []));
        Assert.True(Passes(CollectionRules.Empty<int[]?>(), null));
        Assert.False(Passes(CollectionRules.Empty<int[]>(), [1]));
    }

    [Fact]
    public void Length_rules()
    {
        Assert.True(Passes(CollectionRules.Length<int[]>(2), [1, 2]));
        Assert.False(Passes(CollectionRules.Length<int[]>(2), [1]));
        Assert.True(Passes(CollectionRules.Length<int[]>(1, 3), [1, 2]));
        Assert.False(Passes(CollectionRules.Length<int[]>(1, 3), [1, 2, 3, 4]));
        Assert.True(Passes(CollectionRules.MinLength<int[]>(2), [1, 2]));
        Assert.False(Passes(CollectionRules.MinLength<int[]>(2), [1]));
        Assert.True(Passes(CollectionRules.MaxLength<int[]>(2), [1, 2]));
        Assert.False(Passes(CollectionRules.MaxLength<int[]>(2), [1, 2, 3]));
        Assert.True(Passes(CollectionRules.MaxLength<int[]?>(2), null));
    }

    [Fact]
    public void Works_with_lazy_sequences()
    {
        Assert.True(Passes(CollectionRules.NotEmpty<IEnumerable<int>>(), Lazy(1)));
        Assert.False(Passes(CollectionRules.NotEmpty<IEnumerable<int>>(), Lazy(0)));
        Assert.False(Passes(CollectionRules.MaxLength<IEnumerable<int>>(3), Lazy(1_000_000)));
        Assert.True(Passes(CollectionRules.MinLength<IEnumerable<int>>(3), Lazy(1_000_000)));
        Assert.True(Passes(CollectionRules.Length<IEnumerable<int>>(3), Lazy(3)));
        Assert.False(Passes(CollectionRules.Length<IEnumerable<int>>(3), Lazy(4)));
    }

    [Fact]
    public void Default_messages()
    {
        Assert.Equal("Value must have at most 2 items.", Error(CollectionRules.MaxLength<int[]>(2), [1, 2, 3]).Message);
    }
}
