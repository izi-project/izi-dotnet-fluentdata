# Izi.FluentData.Transformer.DependencyInjectionExtensions

`Microsoft.Extensions.DependencyInjection` helpers for [Izi.FluentData.Transformer](https://www.nuget.org/packages/Izi.FluentData.Transformer).

```bash
dotnet add package Izi.FluentData.Transformer.DependencyInjectionExtensions
```

## Usage

```csharp
using Microsoft.Extensions.DependencyInjection;

services.AddTransformer<CustomerTransformer>();
services.AddTransformer<CustomerTransformer>(ServiceLifetime.Scoped);

services.AddTransformer<Customer>(new CustomerTransformer());
services.AddTransformer<Customer>(provider => new CustomerTransformer());

services.AddTransformers(typeof(CustomerTransformer).Assembly);
```

Then inject the interface:

```csharp
public sealed class CustomerService(ITransformer<Customer> transformer)
{
    public ValueTask<Customer> NormalizeAsync(Customer customer) => transformer.TransformAsync(customer);
}
```

## Details

- `AddTransformer<T>()` registers the concrete type once. Every `ITransformer<T>` it implements resolves to that same instance.
- **Singleton is the default and the recommended lifetime.** A transformer builds its rules once and is thread-safe afterward. Use `Scoped` or `Transient` only when it depends on a shorter-lived service, such as a `DbContext`.
- `AddTransformers(assemblies)` scans for every concrete `ITransformer<T>`. Scanning is not trim or Native AOT safe; in AOT apps, register each type with `AddTransformer<T>()`.
- Types that are abstract, open generic or don't implement `ITransformer<T>` throw `ArgumentException`.
