using BenchmarkDotNet.Attributes;
using Izi.FluentData.Transformer.Rules;
using Izi.FluentData.Transformer.Rules.Extensions;

namespace Izi.FluentData.Transformer.Benchmarks;

[MemoryDiagnoser]
public class TransformerBenchmarks
{
    public sealed class Address
    {
        public string Line1 { get; set; } = "";
        public string City { get; set; } = "";
    }

    public sealed class Customer
    {
        public string Name { get; set; } = "";
        public string? Email { get; set; }
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; }
        public Address? Address { get; set; }
    }

    private sealed class CustomerTransformer : Transformer<Customer>
    {
        public CustomerTransformer()
        {
            RuleFor(x => x.Name).Trim().CollapseWhitespace().ToTitleCase();
            RuleFor(x => x.Email).Trim().ToLower();
            RuleFor(x => x.Total).Round(2).Clamp(0m, 1_000_000m);
            RuleFor(x => x.CreatedAt).TruncateTo(TimeSpan.FromSeconds(1));
        }
    }

    private sealed class NestedCustomerTransformer : Transformer<Customer>
    {
        public NestedCustomerTransformer()
        {
            RuleFor(x => x.Name).Trim();
            RuleFor(x => x.Address, address =>
            {
                address.RuleFor(a => a.Line1).Trim();
                address.RuleFor(a => a.City).Trim().ToUpper();
            });
        }
    }

    private static TransformerRule<string> YieldRule() => new(async (v, _) =>
    {
        await Task.Yield();
        return v;
    });

    private sealed class AsyncCustomerTransformer : Transformer<Customer>
    {
        public AsyncCustomerTransformer()
        {
            RuleFor(x => x.Name).AddRule(YieldRule());
            RuleFor(x => x.Email).AddRule(YieldRule());
        }
    }

    private sealed class MixedCustomerTransformer : Transformer<Customer>
    {
        public MixedCustomerTransformer()
        {
            RuleFor(x => x.Name).Trim().AddRule(YieldRule()).ToUpper();
            RuleFor(x => x.Email).Trim().ToLower();
            RuleFor(x => x.Total).Round(2);
        }
    }

    private readonly TransformerRule<string> _trim = StringRules.Trim();
    private readonly CustomerTransformer _transformer = new();
    private readonly NestedCustomerTransformer _nested = new();
    private readonly AsyncCustomerTransformer _async = new();
    private readonly MixedCustomerTransformer _mixed = new();

    private static Customer NewCustomer() => new()
    {
        Name = "  ana   maria  ",
        Email = "  Ana@Example.COM ",
        Total = 1234.5678m,
        CreatedAt = new DateTime(2024, 3, 13, 14, 37, 21, 500),
        Address = new Address { Line1 = "  Rua A ", City = " lisboa " },
    };

    [Benchmark(Baseline = true)]
    public ValueTask<string> SingleRule() => _trim.TransformAsync("  hello world  ");

    [Benchmark]
    public Customer CreateCustomer() => NewCustomer();

    [Benchmark]
    public ValueTask<Customer> ObjectTransformer() => _transformer.TransformAsync(NewCustomer());

    [Benchmark]
    public ValueTask<Customer> NestedTransformer() => _nested.TransformAsync(NewCustomer());

    [Benchmark]
    public async Task<Customer> AsyncTransformer() => await _async.TransformAsync(NewCustomer());

    [Benchmark]
    public async Task<Customer> MixedTransformer() => await _mixed.TransformAsync(NewCustomer());

    [Benchmark]
    public Customer BuildTransformer() => new CustomerTransformer().TransformAsync(NewCustomer()).Result;
}
