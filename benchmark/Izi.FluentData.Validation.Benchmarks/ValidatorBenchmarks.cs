using BenchmarkDotNet.Attributes;
using Izi.FluentData.Validation.Rules;
using Izi.FluentData.Validation.Rules.Extensions;

namespace Izi.FluentData.Validation.Benchmarks;

[MemoryDiagnoser]
public class ValidatorBenchmarks
{
    public sealed class Address
    {
        public string Line1 { get; set; } = "";
        public string City { get; set; } = "";
        public string Country { get; set; } = "";
    }

    public sealed class Customer
    {
        public string Name { get; set; } = "";
        public string? Email { get; set; }
        public int Age { get; set; }
        public decimal? Discount { get; set; }
        public List<int> Orders { get; set; } = [];
        public Address? Address { get; set; }
    }

    private sealed class CustomerValidator : Validator<Customer>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaxLength(50);
            RuleFor(x => x.Email).NotEmpty().Email();
            RuleFor(x => x.Age).GreaterThan(0).LessThan(150);
            RuleFor(x => x.Discount).Range(0m, 100m).PrecisionScale(5, 2);
            RuleFor(x => x.Orders).NotEmpty().MaxLength(100);
            RuleFor(x => x.Address).NotNull().WithDependent(customer =>
                customer.RuleFor(x => x.Address, address =>
                {
                    address.RuleFor(a => a.Line1).NotEmpty();
                    address.RuleFor(a => a.City).NotEmpty();
                    address.RuleFor(a => a.Country).CountryIso2();
                }));
        }
    }

    private static async ValueTask<bool> YieldTrue<TValue>(TValue _, CancellationToken __)
    {
        await Task.Yield();
        return true;
    }

    private sealed class AsyncCustomerValidator : Validator<Customer>
    {
        public AsyncCustomerValidator()
        {
            RuleFor(x => x.Name).MustAsync(YieldTrue);
            RuleFor(x => x.Email).MustAsync(YieldTrue);
        }
    }

    private sealed class MixedCustomerValidator : Validator<Customer>
    {
        public MixedCustomerValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MustAsync(YieldTrue).MaxLength(50);
            RuleFor(x => x.Email).NotEmpty().Email();
            RuleFor(x => x.Age).GreaterThan(0).LessThan(150);
        }
    }

    private readonly ValidatorRule<string> _notEmpty = StringRules.NotEmpty();
    private readonly CustomerValidator _validator = new();
    private readonly AsyncCustomerValidator _async = new();
    private readonly MixedCustomerValidator _mixed = new();

    private readonly Customer _valid = new()
    {
        Name = "Ana",
        Email = "ana@example.com",
        Age = 30,
        Discount = 12.5m,
        Orders = [1, 2, 3],
        Address = new Address { Line1 = "Rua A", City = "Lisboa", Country = "PT" },
    };

    private readonly Customer _invalid = new()
    {
        Name = "",
        Email = "not-an-email",
        Age = -1,
        Discount = 120.555m,
        Orders = [],
        Address = new Address { Line1 = "", City = "", Country = "XX" },
    };

    private readonly Customer _oneError = new()
    {
        Name = "Ana",
        Email = "not-an-email",
        Age = 30,
        Discount = 12.5m,
        Orders = [1, 2, 3],
        Address = new Address { Line1 = "Rua A", City = "Lisboa", Country = "PT" },
    };

    private readonly Customer _twoErrors = new()
    {
        Name = "Ana",
        Email = "not-an-email",
        Age = 30,
        Discount = 12.5m,
        Orders = [1, 2, 3],
        Address = new Address { Line1 = "Rua A", City = "", Country = "PT" },
    };

    [Benchmark(Baseline = true)]
    public ValueTask<ValidationResult> SingleRule() => _notEmpty.ValidateAsync("hello");

    [Benchmark]
    public ValueTask<ValidationResult> ValidateValid() => _validator.ValidateAsync(_valid);

    [Benchmark]
    public ValueTask<ValidationResult> ValidateOneError() => _validator.ValidateAsync(_oneError);

    [Benchmark]
    public ValueTask<ValidationResult> ValidateTwoErrors() => _validator.ValidateAsync(_twoErrors);

    [Benchmark]
    public ValueTask<ValidationResult> ValidateInvalid() => _validator.ValidateAsync(_invalid);

    [Benchmark]
    public async Task<ValidationResult> ValidateAsyncRules() => await _async.ValidateAsync(_valid);

    [Benchmark]
    public async Task<ValidationResult> ValidateMixedRules() => await _mixed.ValidateAsync(_valid);

    [Benchmark]
    public ValidationResult BuildValidator() => new CustomerValidator().ValidateAsync(_valid).Result;
}
