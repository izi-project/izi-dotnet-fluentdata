using Izi.FluentData.Validation.Rules.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Izi.FluentData.Validation.Tests;

public class DependencyInjectionTests
{
    public sealed class Sample
    {
        public string Name { get; set; } = "";
    }

    public sealed class Other
    {
        public string Name { get; set; } = "";
    }

    public sealed class SampleValidator : Validator<Sample>
    {
        public SampleValidator() => RuleFor(x => x.Name).NotEmpty();
    }

    public sealed class DualValidator : IValidator<Sample>, IValidator<Other>
    {
        public ValueTask<ValidationResult> ValidateAsync(Sample value, CancellationToken cancellationToken = default) => new(ValidationResult.Success());

        public ValueTask<ValidationResult> ValidateAsync(Other value, CancellationToken cancellationToken = default) => new(ValidationResult.Success());
    }

    public abstract class AbstractValidator : Validator<Sample>;

    [Fact]
    public void Registers_the_interface_and_the_concrete_type()
    {
        var provider = new ServiceCollection().AddValidator<SampleValidator>().BuildServiceProvider();

        Assert.NotNull(provider.GetService<IValidator<Sample>>());
        Assert.NotNull(provider.GetService<SampleValidator>());
    }

    [Fact]
    public void Default_lifetime_is_a_shared_singleton()
    {
        var provider = new ServiceCollection().AddValidator<SampleValidator>().BuildServiceProvider();

        var viaInterface = provider.GetRequiredService<IValidator<Sample>>();

        Assert.Same(viaInterface, provider.GetRequiredService<SampleValidator>());
        Assert.Same(viaInterface, provider.GetRequiredService<IValidator<Sample>>());
    }

    [Fact]
    public void Transient_lifetime_creates_new_instances()
    {
        var provider = new ServiceCollection().AddValidator<SampleValidator>(ServiceLifetime.Transient).BuildServiceProvider();

        Assert.NotSame(provider.GetRequiredService<IValidator<Sample>>(), provider.GetRequiredService<IValidator<Sample>>());
    }

    [Fact]
    public void Scoped_lifetime_is_shared_within_a_scope()
    {
        var provider = new ServiceCollection().AddValidator<SampleValidator>(ServiceLifetime.Scoped).BuildServiceProvider();

        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        Assert.Same(first.ServiceProvider.GetRequiredService<IValidator<Sample>>(), first.ServiceProvider.GetRequiredService<SampleValidator>());
        Assert.NotSame(first.ServiceProvider.GetRequiredService<IValidator<Sample>>(), second.ServiceProvider.GetRequiredService<IValidator<Sample>>());
    }

    [Fact]
    public void One_type_can_serve_several_interfaces()
    {
        var provider = new ServiceCollection().AddValidator<DualValidator>().BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<IValidator<Sample>>(), provider.GetRequiredService<IValidator<Other>>());
    }

    [Fact]
    public void Registers_an_instance()
    {
        var instance = new SampleValidator();

        var provider = new ServiceCollection().AddValidator<Sample>(instance).BuildServiceProvider();

        Assert.Same(instance, provider.GetRequiredService<IValidator<Sample>>());
    }

    [Fact]
    public void Registers_a_factory()
    {
        var instance = new SampleValidator();

        var provider = new ServiceCollection().AddValidator<Sample>(_ => instance).BuildServiceProvider();

        Assert.Same(instance, provider.GetRequiredService<IValidator<Sample>>());
    }

    [Fact]
    public void Scans_assemblies()
    {
        var provider = new ServiceCollection().AddValidators(typeof(SampleValidator).Assembly).BuildServiceProvider();

        Assert.NotNull(provider.GetService<IValidator<Sample>>());
        Assert.NotNull(provider.GetService<IValidator<Other>>());
    }

    [Fact]
    public void Rejects_invalid_types()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentException>(() => services.AddValidator(typeof(Sample)));
        Assert.Throws<ArgumentException>(() => services.AddValidator(typeof(AbstractValidator)));
    }

    [Fact]
    public void Rejects_nulls()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentNullException>(() => services.AddValidator((Type)null!));
        Assert.Throws<ArgumentNullException>(() => services.AddValidator<Sample>((IValidator<Sample>)null!));
        Assert.Throws<ArgumentNullException>(() => services.AddValidator<Sample>((Func<IServiceProvider, IValidator<Sample>>)null!));
    }

    [Fact]
    public async Task Resolved_validator_works()
    {
        var provider = new ServiceCollection().AddValidator<SampleValidator>().BuildServiceProvider();
        var validator = provider.GetRequiredService<IValidator<Sample>>();

        Assert.True((await validator.ValidateAsync(new Sample { Name = "ok" })).IsValid);
        Assert.False((await validator.ValidateAsync(new Sample { Name = "" })).IsValid);
    }
}
