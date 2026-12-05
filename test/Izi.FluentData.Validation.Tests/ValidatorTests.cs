using Izi.FluentData.Validation.Rules.Extensions;

namespace Izi.FluentData.Validation.Tests;

public class ValidatorTests
{
    public sealed class Address
    {
        public string Line1 { get; set; } = "";
        public string City { get; set; } = "";
    }

    public sealed class Customer
    {
        public string Name { get; set; } = "";
        public string? Country { get; set; }
        public int Age { get; set; }
        public Address? Address { get; set; }
    }

    public struct Point
    {
        public int X;
        public int Y { get; set; }
    }

    private sealed class CustomerValidator : Validator<Customer>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaxLength(5);
            RuleFor(x => x.Age).GreaterThan(0);
            RuleFor(x => x.Address).NotNull("Address is required.").WithDependent(customer =>
            {
                customer.RuleFor(x => x.Country).NotEmpty();
                customer.RuleFor(x => x.Address, address =>
                {
                    address.RuleFor(a => a.Line1).NotEmpty();
                    address.RuleFor(a => a.City).NotEmpty();
                });
            });
        }
    }

    private static Customer Valid() => new()
    {
        Name = "Ana",
        Country = "PT",
        Age = 30,
        Address = new Address { Line1 = "Rua A", City = "Lisboa" },
    };

    private static string[] Errors(ValidationResult result) => result.Errors.Select(e => e.ToString()).ToArray();

    [Fact]
    public async Task Valid_instance_returns_success()
    {
        var result = await new CustomerValidator().ValidateAsync(Valid());

        Assert.True(result.IsValid);
        Assert.Same(ValidationResult.Success(), result);
    }

    [Fact]
    public async Task Null_instance_returns_success()
    {
        var result = await new CustomerValidator().ValidateAsync(null!);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Collects_errors_from_every_property()
    {
        var customer = Valid();
        customer.Name = "";
        customer.Age = 0;

        var result = await new CustomerValidator().ValidateAsync(customer);

        Assert.Equal(
        [
            "[Name][NOT_EMPTY]: Value cannot be empty.",
            "[Age][GREATER_THAN]: Value must be greater than 0.",
        ], Errors(result));
    }

    [Fact]
    public async Task Stops_at_the_first_failing_rule_of_a_property()
    {
        var validator = new Validator<Customer>();
        validator.RuleFor(x => x.Name).NotEmpty().MaxLength(5).Must(_ => false);

        var result = await validator.ValidateAsync(new Customer { Name = "" });

        Assert.Single(result.Errors);
        Assert.Equal("NOT_EMPTY", result.Errors[0].RuleName);
    }

    [Fact]
    public async Task Dependent_rules_are_skipped_when_the_property_fails()
    {
        var customer = Valid();
        customer.Address = null;
        customer.Country = null;

        var result = await new CustomerValidator().ValidateAsync(customer);

        Assert.Equal(["[Address][NOT_NULL]: Address is required."], Errors(result));
    }

    [Fact]
    public async Task Dependent_rules_run_when_the_property_passes()
    {
        var customer = Valid();
        customer.Country = "";
        customer.Address = new Address();

        var result = await new CustomerValidator().ValidateAsync(customer);

        Assert.Equal(
        [
            "[Country][NOT_EMPTY]: Value cannot be empty.",
            "[Address.Line1][NOT_EMPTY]: Value cannot be empty.",
            "[Address.City][NOT_EMPTY]: Value cannot be empty.",
        ], Errors(result));
    }

    [Fact]
    public async Task Calling_WithDependent_twice_adds_to_the_same_dependents()
    {
        var validator = new Validator<Customer>();
        validator.RuleFor(x => x.Age).GreaterThan(0)
            .WithDependent(c => c.RuleFor(x => x.Name).NotEmpty())
            .WithDependent(c => c.RuleFor(x => x.Country).NotEmpty());

        var result = await validator.ValidateAsync(new Customer { Age = 1 });

        Assert.Equal(["Name", "Country"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Nested_validator_skips_null_child()
    {
        var validator = new Validator<Customer>();
        validator.RuleFor(x => x.Address, address => address.RuleFor(a => a.City).NotEmpty());

        var result = await validator.ValidateAsync(new Customer { Address = null });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Nested_paths_are_prefixed_at_every_level()
    {
        var validator = new Validator<Wrapper>();
        validator.RuleFor(x => x.Customer, customer =>
            customer.RuleFor(c => c.Address, address => address.RuleFor(a => a.City).NotEmpty()));

        var result = await validator.ValidateAsync(new Wrapper { Customer = new Customer { Address = new Address() } });

        Assert.Equal("Customer.Address.City", result.Errors[0].PropertyName);
    }

    public sealed class Wrapper
    {
        public Customer? Customer { get; set; }
    }

    [Fact]
    public async Task Struct_members_are_read()
    {
        var validator = new Validator<Point>();
        validator.RuleFor(x => x.X).GreaterThan(0);
        validator.RuleFor(x => x.Y).GreaterThan(0);

        var result = await validator.ValidateAsync(new Point { X = 0, Y = 0 });

        Assert.Equal(["X", "Y"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void Rejects_a_selector_that_is_not_a_direct_member()
    {
        var validator = new Validator<Customer>();

        Assert.Throws<ArgumentException>(() => validator.RuleFor(x => x.Address!.City));
        Assert.Throws<ArgumentException>(() => validator.RuleFor(x => x.Name.Length));
    }

    [Fact]
    public async Task Async_rules_use_the_slow_path_and_keep_order()
    {
        var validator = new Validator<Customer>();
        validator.RuleFor(x => x.Name).MustAsync(async (_, ct) =>
        {
            await Task.Delay(1, ct);
            return false;
        });
        validator.RuleFor(x => x.Age).GreaterThan(0);
        validator.RuleFor(x => x.Address).NotNull().WithDependent(c => c.RuleFor(x => x.Country).MustAsync(async (_, _) =>
        {
            await Task.Yield();
            return false;
        }));

        var result = await validator.ValidateAsync(new Customer { Address = new Address() });

        Assert.Equal(["Name", "Age", "Country"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Cancelled_token_throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            await new CustomerValidator().ValidateAsync(Valid(), cts.Token));
    }

    [Fact]
    public async Task Exceptions_from_rules_are_not_swallowed()
    {
        var validator = new Validator<Customer>();
        validator.RuleFor(x => x.Name).Must(_ => throw new InvalidOperationException("boom"));

        await Assert.ThrowsAsync<InvalidOperationException>(async () => await validator.ValidateAsync(new Customer()));
    }
}
