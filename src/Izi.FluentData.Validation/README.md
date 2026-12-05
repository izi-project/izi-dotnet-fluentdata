# Izi.FluentData.Validation

Fluent, dependency-free object validation for .NET 10. Declare rules per property, with nested objects, dependent rules and async checks.

```bash
dotnet add package Izi.FluentData.Validation
```

## Quick start

```csharp
using Izi.FluentData.Validation;
using Izi.FluentData.Validation.Rules.Extensions;

public sealed class CustomerValidator : Validator<Customer>
{
    public CustomerValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaxLength(100);
        RuleFor(x => x.Email).NotEmpty().Email();
        RuleFor(x => x.Age).GreaterThan(0).LessThan(150);
        RuleFor(x => x.Discount).Range(0m, 100m).PrecisionScale(5, 2);

        RuleFor(x => x.Address)
            .NotNull("Address is required.")
            .WithDependent(customer =>
            {
                customer.RuleFor(x => x.Country).CountryIso2();
                customer.RuleFor(x => x.Address, address =>
                {
                    address.RuleFor(a => a.Line1).NotEmpty();
                    address.RuleFor(a => a.City).NotEmpty();
                });
            });
    }
}

var result = await new CustomerValidator().ValidateAsync(customer);

if (!result.IsValid)
{
    foreach (var error in result.Errors)
    {
        Console.WriteLine(error);
    }
}
```

## How it works

- **Every property is validated** and all errors are collected.
- **Rules of one property stop at the first failure**, so `NotEmpty().Email()` reports one error, not two.
- **`WithDependent`** adds rules on the root object that only run when this property's rules passed.
- **Nested objects**: `RuleFor(x => x.Address, address => ...)` reports paths such as `Address.City`. A `null` child passes, so add `NotNull()` when it is required.
- **`null` passes** every rule except `NotNull`, `NotEmpty`, `NotDefault` and `Equal`. Optional fields need no extra code, and required fields start with `NotNull()` or `NotEmpty()`.
- **Nullable structs** (`int?`, `decimal?`, enums) work directly. A `null` value skips the rule.

Each error is a `ValidationError(PropertyName, RuleName, Message)` and prints as:

```
[Address.City][NOT_EMPTY]: Value cannot be empty.
```

## Rules

| Group | Rules |
| --- | --- |
| General | `NotNull`, `Null`, `NotDefault`, `Equal`, `NotEqual`, `In`, `NotIn`, `Must`, `MustAsync` |
| Comparable | `LessThan`, `LessThanOrEqual`, `GreaterThan`, `GreaterThanOrEqual`, `Range`, `NotRange` |
| String | `NotEmpty`, `Empty`, `Length`, `MinLength`, `MaxLength`, `Matches`, `NotMatches`, `Email`, `CreditCard` |
| ISO codes | `CountryIso2`, `CountryIso3`, `CountryIsoNumeric`, `CurrencyIso` |
| Collection | `NotEmpty`, `Empty`, `Length`, `MinLength`, `MaxLength` |
| Decimal | `PrecisionScale` (SQL `decimal(p, s)`) |
| Enum | `IsInEnum` (useful for gRPC, where any number can arrive as an enum) |

Every rule takes an optional message, or a function that builds the message from the value:

```csharp
RuleFor(x => x.Age).GreaterThan(17, age => $"{age} is under age.");
```

Every rule is also a static factory in `Izi.FluentData.Validation.Rules`, such as `StringRules.Email()`.

## Custom rules

```csharp
RuleFor(x => x.Code).Must(code => code.StartsWith("PT"), "Code must start with PT.");

RuleFor(x => x.Email).MustAsync(async (email, ct) => !await users.ExistsAsync(email, ct), "Email already in use.");

RuleFor(x => x.Vat).AddRule(new ValidatorRule<string>("VAT", (value, ct) => ValueTask.FromResult(IsVat(value)), "Invalid VAT number."));
```

## Notes

- A valid object is validated with **zero allocations**. Async rules only cost extra when they actually await.
- Build a validator once and reuse it. Instances are thread-safe after construction, so register them as singletons.
- Exceptions thrown by rules are not caught, so a bug is never reported as a validation error.
- Native AOT friendly.
- For DI, see [Izi.FluentData.Validation.DependencyInjectionExtensions](https://www.nuget.org/packages/Izi.FluentData.Validation.DependencyInjectionExtensions).
