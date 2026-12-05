# Izi.FluentData.Validation.DependencyInjectionExtensions

`Microsoft.Extensions.DependencyInjection` helpers for [Izi.FluentData.Validation](https://www.nuget.org/packages/Izi.FluentData.Validation).

```bash
dotnet add package Izi.FluentData.Validation.DependencyInjectionExtensions
```

## Usage

```csharp
using Microsoft.Extensions.DependencyInjection;

services.AddValidator<CustomerValidator>();
services.AddValidator<CustomerValidator>(ServiceLifetime.Scoped);

services.AddValidator<Customer>(new CustomerValidator());
services.AddValidator<Customer>(provider => new CustomerValidator());

services.AddValidators(typeof(CustomerValidator).Assembly);
```

Then inject the interface:

```csharp
public sealed class CustomerService(IValidator<Customer> validator)
{
    public ValueTask<ValidationResult> CheckAsync(Customer customer) => validator.ValidateAsync(customer);
}
```

## Details

- `AddValidator<T>()` registers the concrete type once. Every `IValidator<T>` it implements resolves to that same instance.
- **Singleton is the default and the recommended lifetime.** A validator builds its rules once and is thread-safe afterward. Use `Scoped` or `Transient` only when it depends on a shorter-lived service, such as a `DbContext`.
- `AddValidators(assemblies)` scans for every concrete `IValidator<T>`. Scanning is not trim or Native AOT safe; in AOT apps, register each type with `AddValidator<T>()`.
- Types that are abstract, open generic or don't implement `IValidator<T>` throw `ArgumentException`.
