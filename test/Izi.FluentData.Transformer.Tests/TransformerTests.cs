using Izi.FluentData.Transformer.Rules.Extensions;

namespace Izi.FluentData.Transformer.Tests;

public class TransformerTests
{
    public sealed class Address
    {
        public string Line1 { get; set; } = "";
        public string? City { get; set; }
    }

    public sealed class Customer
    {
        public string Name { get; set; } = "";
        public string? Nickname { get; set; }
        public decimal Total { get; set; }
        public int? Age { get; set; }
        public Address? Address { get; set; }
    }

    public struct Point
    {
        public int X { get; set; }
        public int Y;
    }

    public sealed class Holder
    {
        public string Value = "";
    }

    private sealed class CustomerTransformer : Transformer<Customer>
    {
        public CustomerTransformer()
        {
            RuleFor(x => x.Name).Trim().ToUpper();
            RuleFor(x => x.Nickname).Trim();
            RuleFor(x => x.Total).Round(2).Clamp(0m, 1000m);
            RuleFor(x => x.Address, address =>
            {
                address.RuleFor(a => a.Line1).Trim();
                address.RuleFor(a => a.City).Trim().ToUpper();
            });
        }
    }

    [Fact]
    public async Task Applies_rules_to_each_property()
    {
        var customer = new Customer { Name = "  ana ", Nickname = " a ", Total = 1234.567m };

        var result = await new CustomerTransformer().TransformAsync(customer);

        Assert.Equal("ANA", result.Name);
        Assert.Equal("a", result.Nickname);
        Assert.Equal(1000m, result.Total);
    }

    [Fact]
    public async Task Returns_the_same_instance()
    {
        var customer = new Customer { Name = "x" };

        var result = await new CustomerTransformer().TransformAsync(customer);

        Assert.Same(customer, result);
    }

    [Fact]
    public async Task Null_string_property_stays_null()
    {
        var result = await new CustomerTransformer().TransformAsync(new Customer { Nickname = null });

        Assert.Null(result.Nickname);
    }

    [Fact]
    public async Task Null_instance_is_returned_unchanged()
    {
        var result = await new CustomerTransformer().TransformAsync(null!);

        Assert.Null(result);
    }

    [Fact]
    public async Task Nested_rules_transform_the_child_object()
    {
        var customer = new Customer { Address = new Address { Line1 = "  street ", City = " lisbon " } };

        var result = await new CustomerTransformer().TransformAsync(customer);

        Assert.Equal("street", result.Address!.Line1);
        Assert.Equal("LISBON", result.Address.City);
    }

    [Fact]
    public async Task Nested_rules_skip_a_null_child()
    {
        var result = await new CustomerTransformer().TransformAsync(new Customer { Address = null });

        Assert.Null(result.Address);
    }

    [Fact]
    public async Task Rules_run_in_order()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Name).Append("!").Truncate(3);

        var result = await transformer.TransformAsync(new Customer { Name = "abc" });

        Assert.Equal("abc", result.Name);
    }

    [Fact]
    public async Task Nullable_struct_property_is_supported()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Age).DefaultIfNull(18);

        var result = await transformer.TransformAsync(new Customer { Age = null });

        Assert.Equal(18, result.Age);
    }

    [Fact]
    public async Task Struct_properties_and_fields_are_written_back()
    {
        var transformer = new Transformer<Point>();
        transformer.RuleFor(x => x.X).Add(1);
        transformer.RuleFor(x => x.Y).Multiply(10);

        var result = await transformer.TransformAsync(new Point { X = 1, Y = 2 });

        Assert.Equal(2, result.X);
        Assert.Equal(20, result.Y);
    }

    [Fact]
    public async Task Class_fields_are_written_back()
    {
        var transformer = new Transformer<Holder>();
        transformer.RuleFor(x => x.Value).Trim();

        var result = await transformer.TransformAsync(new Holder { Value = " a " });

        Assert.Equal("a", result.Value);
    }

    [Fact]
    public void Rejects_a_selector_that_is_not_a_direct_member()
    {
        var transformer = new Transformer<Customer>();

        Assert.Throws<ArgumentException>(() => transformer.RuleFor(x => x.Address!.Line1));
        Assert.Throws<ArgumentException>(() => transformer.RuleFor(x => x.Name.Length));
    }

    [Fact]
    public async Task Async_rules_use_the_slow_path()
    {
        var transformer = new Transformer<Customer>();
        transformer.RuleFor(x => x.Name).AddRule(new TransformerRule<string>(async (v, ct) =>
        {
            await Task.Yield();
            return v + "1";
        })).Append("2");
        transformer.RuleFor(x => x.Nickname).Append("3");

        var result = await transformer.TransformAsync(new Customer { Name = "a", Nickname = "b" });

        Assert.Equal("a12", result.Name);
        Assert.Equal("b3", result.Nickname);
    }

    [Fact]
    public async Task Cancelled_token_throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            await new CustomerTransformer().TransformAsync(new Customer(), cts.Token));
    }
}
