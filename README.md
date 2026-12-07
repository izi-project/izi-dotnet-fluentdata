# Izi.FluentData

Fluent, fast and dependency-free **validation** and **transformation** for .NET 10.

- **Transform** incoming data: trim, change case, round, clamp, set defaults, normalize dates.
- **Validate** it: required fields, lengths, ranges, formats, nested objects, dependent and async rules.

Both libraries are independent. Use one, the other, or both. They are designed to sit at service boundaries, such as gRPC interceptors or HTTP endpoint filters, so handlers always receive clean and valid data.

## Packages

| Package | What it does | Dependencies |
| --- | --- | --- |
| [Izi.FluentData.Transformer](src/Izi.FluentData.Transformer/README.md) | Object transformation | none |
| [Izi.FluentData.Validation](src/Izi.FluentData.Validation/README.md) | Object validation | none |
| [Izi.FluentData.Transformer.DependencyInjectionExtensions](src/Izi.FluentData.Transformer.DependencyInjectionExtensions/README.md) | `AddTransformer` for `IServiceCollection` | `Microsoft.Extensions.DependencyInjection.Abstractions` |
| [Izi.FluentData.Validation.DependencyInjectionExtensions](src/Izi.FluentData.Validation.DependencyInjectionExtensions/README.md) | `AddValidator` for `IServiceCollection` | `Microsoft.Extensions.DependencyInjection.Abstractions` |

Target framework: `net10.0`. Native AOT friendly.

## Example

```csharp
using Izi.FluentData.Transformer;
using Izi.FluentData.Validation;
using Izi.FluentData.Transformer.Rules.Extensions;
using Izi.FluentData.Validation.Rules.Extensions;

public sealed class CustomerTransformer : Transformer<Customer>
{
    public CustomerTransformer()
    {
        RuleFor(x => x.Name).Trim().CollapseWhitespace();
        RuleFor(x => x.Email).Trim().ToLower();
        RuleFor(x => x.Address, address => address.RuleFor(a => a.City).Trim());
    }
}

public sealed class CustomerValidator : Validator<Customer>
{
    public CustomerValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaxLength(100);
        RuleFor(x => x.Email).NotEmpty().Email();
        RuleFor(x => x.Address).NotNull().WithDependent(customer =>
            customer.RuleFor(x => x.Address, address => address.RuleFor(a => a.City).NotEmpty()));
    }
}

var customer = await transformer.TransformAsync(request);
var result = await validator.ValidateAsync(customer);

// [Address.City][NOT_EMPTY]: Value cannot be empty.
```

The fluent rules come from the `Rules.Extensions` namespaces. Both can be imported in the same file.

## Design

- **One base class per object.** Subclass `Transformer<T>` or `Validator<T>` and declare rules in the constructor with `RuleFor`.
- **Rules are small objects.** `TransformerRule<T>` and `ValidatorRule<T>` wrap a delegate. Every built-in rule is a static factory (`StringRules.Trim()`) plus a fluent extension (`.Trim()`), and you can add your own with `AddRule`.
- **`ValueTask` with a synchronous fast path.** Nothing is awaited until a rule actually needs to be async, and a valid object is validated without allocating.
- **Clear errors.** Paths and rule names are built as errors bubble up, such as `[Address.City][NOT_EMPTY]` for validation, or a `TransformationException` for transformation.
- **No reflection at run time.** Property access is compiled once when the transformer or validator is built.

## Performance

BenchmarkDotNet, .NET 10, Linux, Intel Xeon 2.3 GHz:

| Scenario | Transformer ¹ | Validator |
| --- | ---: | ---: |
| Single rule | 32 ns | 5.6 ns |
| Object, all rules synchronous | 435 ns, 440 B | 283 ns, **0 B** |
| Object, invalid (8 errors) | | 1.0 µs, 2.2 KB |
| Object, every rule async (`Task.Yield`) | 4.5 µs | 4.9 µs |
| Object, one async rule among synchronous ones | 2.9 µs | 2.8 µs |

¹ Every transformer run gets a new object with untrimmed, mixed-case data, so the rules really change each value. The numbers include creating that object (24 ns, 96 B). The rest of the allocations are the new strings the rules return.

A failed validation only allocates for its errors: 296 B for one error, 848 B for two (one of them nested), and 2.2 KB for eight.

Build transformers and validators once and reuse them. They are thread-safe, so singletons are the recommended lifetime.

## Repository

```
src/        the four packages
test/       xUnit tests
benchmark/  BenchmarkDotNet benchmarks
```

```bash
dotnet test test/Izi.FluentData.Validation.Tests
dotnet test test/Izi.FluentData.Transformer.Tests
dotnet run -c Release --project benchmark/Izi.FluentData.Validation.Benchmarks -- --filter '*'
dotnet pack src/Izi.FluentData.Validation -c Release
```

## License

[MIT](LICENSE)
