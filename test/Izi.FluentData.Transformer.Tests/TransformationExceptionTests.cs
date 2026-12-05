using Izi.FluentData.Transformer.Rules.Extensions;

namespace Izi.FluentData.Transformer.Tests;

public class TransformationExceptionTests
{
    public sealed class Address
    {
        public string City { get; set; } = "";
    }

    public sealed class Customer
    {
        public string Name { get; set; } = "";
        public Address? Address { get; set; }
    }

    private static TransformerRule<string> Failing(string ruleName) =>
        new(ruleName, (_, _) => throw new InvalidOperationException("boom"));

    private static TransformerRule<string> FailingAsync(string ruleName) =>
        new(ruleName, async (_, _) =>
        {
            await Task.Yield();
            throw new InvalidOperationException("boom");
        });

    [Fact]
    public void Message_includes_property_and_rule()
    {
        var e = new TransformationException("boom").WithRuleName("TRIM").WithPropertyName("Name");

        Assert.Equal("[Name][TRIM]: boom", e.Message);
    }

    [Fact]
    public void Message_without_names_is_unchanged()
    {
        Assert.Equal("boom", new TransformationException("boom").Message);
    }

    [Fact]
    public void Wrap_keeps_the_inner_exception()
    {
        var inner = new InvalidOperationException("boom");

        var e = TransformationException.Wrap(inner, "RULE", "Prop");

        Assert.Same(inner, e.InnerException);
        Assert.Equal("[Prop][RULE]: boom", e.Message);
    }

    [Fact]
    public void CanWrap_excludes_cancellation_and_fatal_exceptions()
    {
        Assert.True(TransformationException.CanWrap(new InvalidOperationException()));
        Assert.False(TransformationException.CanWrap(new TransformationException()));
        Assert.False(TransformationException.CanWrap(new OperationCanceledException()));
        Assert.False(TransformationException.CanWrap(new OutOfMemoryException()));
        Assert.False(TransformationException.CanWrap(new InsufficientExecutionStackException()));
    }

    [Fact]
    public async Task Rule_failure_is_wrapped_with_rule_and_property()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Name).AddRule(Failing("CUSTOM"));

        var e = await Assert.ThrowsAsync<TransformationException>(async () => await transformer.TransformAsync(new Customer()));

        Assert.Equal("Name", e.PropertyName);
        Assert.Equal("CUSTOM", e.RuleName);
        Assert.IsType<InvalidOperationException>(e.InnerException);
    }

    [Fact]
    public async Task Async_rule_failure_is_wrapped()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Name).AddRule(FailingAsync("CUSTOM"));

        var e = await Assert.ThrowsAsync<TransformationException>(async () => await transformer.TransformAsync(new Customer()));

        Assert.Equal("[Name][CUSTOM]: boom", e.Message);
    }

    [Fact]
    public async Task Nested_failure_gets_the_full_path()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Address, address => address.RuleFor(a => a.City).AddRule(Failing("CUSTOM")));

        var e = await Assert.ThrowsAsync<TransformationException>(async () =>
            await transformer.TransformAsync(new Customer { Address = new Address() }));

        Assert.Equal("Address.City", e.PropertyName);
        Assert.Equal("[Address.City][CUSTOM]: boom", e.Message);
    }

    [Fact]
    public async Task Built_in_rule_failure_reports_its_name()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Name).Substring(10);

        var e = await Assert.ThrowsAsync<TransformationException>(async () => await transformer.TransformAsync(new Customer { Name = "abc" }));

        Assert.Equal("SUBSTRING", e.RuleName);
        Assert.Equal("Name", e.PropertyName);
        Assert.IsType<ArgumentOutOfRangeException>(e.InnerException);
    }

    [Fact]
    public async Task Cancellation_is_not_wrapped()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Name).AddRule(new TransformerRule<string>((_, _) => throw new OperationCanceledException()));

        await Assert.ThrowsAsync<OperationCanceledException>(async () => await transformer.TransformAsync(new Customer()));
    }
}
