using Izi.FluentData.Transformer.Rules.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Izi.FluentData.Transformer.Tests;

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

    public sealed class SampleTransformer : Transformer<Sample>
    {
        public SampleTransformer() => RuleFor(x => x.Name).Trim().ToUpper();
    }

    public sealed class DualTransformer : ITransformer<Sample>, ITransformer<Other>
    {
        public ValueTask<Sample> TransformAsync(Sample value, CancellationToken cancellationToken = default) => new(value);

        public ValueTask<Other> TransformAsync(Other value, CancellationToken cancellationToken = default) => new(value);
    }

    public abstract class AbstractTransformer : Transformer<Sample>;

    [Fact]
    public void Registers_the_interface_and_the_concrete_type()
    {
        var provider = new ServiceCollection().AddTransformer<SampleTransformer>().BuildServiceProvider();

        Assert.NotNull(provider.GetService<ITransformer<Sample>>());
        Assert.NotNull(provider.GetService<SampleTransformer>());
    }

    [Fact]
    public void Default_lifetime_is_a_shared_singleton()
    {
        var provider = new ServiceCollection().AddTransformer<SampleTransformer>().BuildServiceProvider();

        var viaInterface = provider.GetRequiredService<ITransformer<Sample>>();

        Assert.Same(viaInterface, provider.GetRequiredService<SampleTransformer>());
        Assert.Same(viaInterface, provider.GetRequiredService<ITransformer<Sample>>());
    }

    [Fact]
    public void Transient_lifetime_creates_new_instances()
    {
        var provider = new ServiceCollection().AddTransformer<SampleTransformer>(ServiceLifetime.Transient).BuildServiceProvider();

        Assert.NotSame(provider.GetRequiredService<ITransformer<Sample>>(), provider.GetRequiredService<ITransformer<Sample>>());
    }

    [Fact]
    public void Scoped_lifetime_is_shared_within_a_scope()
    {
        var provider = new ServiceCollection().AddTransformer<SampleTransformer>(ServiceLifetime.Scoped).BuildServiceProvider();

        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        Assert.Same(first.ServiceProvider.GetRequiredService<ITransformer<Sample>>(), first.ServiceProvider.GetRequiredService<SampleTransformer>());
        Assert.NotSame(first.ServiceProvider.GetRequiredService<ITransformer<Sample>>(), second.ServiceProvider.GetRequiredService<ITransformer<Sample>>());
    }

    [Fact]
    public void One_type_can_serve_several_interfaces()
    {
        var provider = new ServiceCollection().AddTransformer<DualTransformer>().BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<ITransformer<Sample>>(), provider.GetRequiredService<ITransformer<Other>>());
    }

    [Fact]
    public void Registers_an_instance()
    {
        var instance = new SampleTransformer();

        var provider = new ServiceCollection().AddTransformer<Sample>(instance).BuildServiceProvider();

        Assert.Same(instance, provider.GetRequiredService<ITransformer<Sample>>());
    }

    [Fact]
    public void Registers_a_factory()
    {
        var instance = new SampleTransformer();

        var provider = new ServiceCollection().AddTransformer<Sample>(_ => instance).BuildServiceProvider();

        Assert.Same(instance, provider.GetRequiredService<ITransformer<Sample>>());
    }

    [Fact]
    public void Scans_assemblies()
    {
        var provider = new ServiceCollection().AddTransformers(typeof(SampleTransformer).Assembly).BuildServiceProvider();

        Assert.NotNull(provider.GetService<ITransformer<Sample>>());
        Assert.NotNull(provider.GetService<ITransformer<Other>>());
    }

    [Fact]
    public void Rejects_invalid_types()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentException>(() => services.AddTransformer(typeof(Sample)));
        Assert.Throws<ArgumentException>(() => services.AddTransformer(typeof(AbstractTransformer)));
    }

    [Fact]
    public void Rejects_nulls()
    {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentNullException>(() => services.AddTransformer((Type)null!));
        Assert.Throws<ArgumentNullException>(() => services.AddTransformer<Sample>((ITransformer<Sample>)null!));
        Assert.Throws<ArgumentNullException>(() => services.AddTransformer<Sample>((Func<IServiceProvider, ITransformer<Sample>>)null!));
    }

    [Fact]
    public async Task Resolved_transformer_works()
    {
        var provider = new ServiceCollection().AddTransformer<SampleTransformer>().BuildServiceProvider();
        var transformer = provider.GetRequiredService<ITransformer<Sample>>();

        var result = await transformer.TransformAsync(new Sample { Name = " ana " });

        Assert.Equal("ANA", result.Name);
    }
}
