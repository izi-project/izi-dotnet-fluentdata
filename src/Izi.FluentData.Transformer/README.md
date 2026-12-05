# Izi.FluentData.Transformer

Fluent, dependency-free object transformation for .NET 10. Declare rules per property and get the normalized object back.

```bash
dotnet add package Izi.FluentData.Transformer
```

## Quick start

```csharp
using Izi.FluentData.Transformer;
using Izi.FluentData.Transformer.Rules.Extensions;

public sealed class CustomerTransformer : Transformer<Customer>
{
    public CustomerTransformer()
    {
        RuleFor(x => x.Name).Trim().CollapseWhitespace().ToTitleCase();
        RuleFor(x => x.Email).Trim().ToLower();
        RuleFor(x => x.Total).Round(2).Clamp(0m, 1_000_000m);
        RuleFor(x => x.CreatedAt).TruncateTo(TimeSpan.FromSeconds(1));

        RuleFor(x => x.Address, address =>
        {
            address.RuleFor(a => a.City).Trim().ToUpper();
        });
    }
}

var customer = await new CustomerTransformer().TransformAsync(input);
```

- Rules run in the order you add them, and the result is written back to the same instance.
- String rules leave `null` as `null`.
- A `null` instance or a `null` child object is skipped.
- `RuleFor` only accepts a direct member (`x => x.Name`). Use the nested `RuleFor(x => x.Address, ...)` for child objects.

## Rules

| Group | Rules |
| --- | --- |
| String | `Trim`, `TrimStart`, `TrimEnd`, `ToUpper`, `ToLower`, `ToTitleCase`, `Replace`, `ReplaceRegex`, `RemoveWhitespace`, `CollapseWhitespace`, `Substring`, `Truncate`, `PadLeft`, `PadRight`, `Prepend`, `Append`, `DefaultIfEmpty`, `DefaultIfNullOrWhiteSpace` |
| Numeric | `Add`, `Subtract`, `Multiply`, `Divide`, `Abs`, `Negate`, `Round`, `Floor`, `Ceiling`, `Truncate`, `Normalize`, `Clamp` |
| Math | `Sqrt`, `Cbrt`, `RootN`, `Pow`, `Exp`, `Exp2`, `Exp10`, `Log`, `Log2`, `Log10`, trigonometric and hyperbolic functions |
| Defaults | `DefaultIf`, `DefaultIfNull`, `DefaultIfDefault`, `DefaultIfMinValue`, `DefaultIfMaxValue` |
| Date and time | `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly` and `TimeSpan`: add/subtract, start/end of day, week, month, quarter and year, `RoundTo`/`TruncateTo`/`CeilingTo`, `With*` setters, next/previous day of week, business days with holidays, time zone conversion |

Every rule is also available as a static factory in `Izi.FluentData.Transformer.Rules` (for example `StringRules.Trim()`), so you can use it on its own.

## Custom rules

```csharp
RuleFor(x => x.Code).AddRule(new TransformerRule<string>("SLUG", (value, ct) =>
    ValueTask.FromResult(value.Replace(' ', '-'))));
```

Async rules are supported. The pipeline stays synchronous until a rule actually awaits.

## Errors

If a rule throws, you get a `TransformationException` with the full property path and the rule name. The original exception is kept as `InnerException`:

```
[Address.City][SUBSTRING]: startIndex cannot be larger than length of string.
```

Cancellation is never wrapped.

## Notes

- Build a transformer once and reuse it. Instances are thread-safe after construction, so register them as singletons.
- Native AOT friendly: class properties use fast delegates. Structs and fields fall back to compiled expressions, which run interpreted under AOT.
- For DI, see [Izi.FluentData.Transformer.DependencyInjectionExtensions](https://www.nuget.org/packages/Izi.FluentData.Transformer.DependencyInjectionExtensions).
