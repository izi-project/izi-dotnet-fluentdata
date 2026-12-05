using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Izi.FluentData.Transformer;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers transformers in an <see cref="IServiceCollection"/>.</summary>
public static class TransformerServiceCollectionExtensions
{
    private const DynamicallyAccessedMemberTypes ImplementationMembers =
        DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.Interfaces;

    /// <summary>
    /// Registers <typeparamref name="TImplementation"/> and every <see cref="ITransformer{T}"/> it implements as the same instance. Singleton by default.
    /// </summary>
    public static IServiceCollection AddTransformer<[DynamicallyAccessedMembers(ImplementationMembers)] TImplementation>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Singleton)
        where TImplementation : class =>
        services.AddTransformer(typeof(TImplementation), lifetime);

    /// <summary>
    /// Registers <paramref name="implementationType"/> and every <see cref="ITransformer{T}"/> it implements as the same instance. Singleton by default.
    /// </summary>
    public static IServiceCollection AddTransformer(this IServiceCollection services, [DynamicallyAccessedMembers(ImplementationMembers)] Type implementationType, ServiceLifetime lifetime = ServiceLifetime.Singleton)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(implementationType);

        var serviceTypes = GetTransformerInterfaces(implementationType);

        if (implementationType.IsAbstract || implementationType.IsGenericTypeDefinition || serviceTypes.Count == 0)
        {
            throw new ArgumentException($"'{implementationType.Name}' must be a concrete type that implements ITransformer<T>.", nameof(implementationType));
        }

        services.Add(new ServiceDescriptor(implementationType, implementationType, lifetime));

        foreach (var serviceType in serviceTypes)
        {
            services.Add(new ServiceDescriptor(serviceType, provider => provider.GetRequiredService(implementationType), lifetime));
        }

        return services;
    }

    /// <summary>Registers an existing transformer instance as a singleton.</summary>
    public static IServiceCollection AddTransformer<T>(this IServiceCollection services, ITransformer<T> instance)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(instance);

        services.Add(new ServiceDescriptor(typeof(ITransformer<T>), instance));
        return services;
    }

    /// <summary>Registers a transformer created by <paramref name="factory"/>.</summary>
    public static IServiceCollection AddTransformer<T>(this IServiceCollection services, Func<IServiceProvider, ITransformer<T>> factory, ServiceLifetime lifetime = ServiceLifetime.Singleton)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(factory);

        services.Add(new ServiceDescriptor(typeof(ITransformer<T>), factory, lifetime));
        return services;
    }

    /// <summary>
    /// Registers every concrete transformer found in <paramref name="assemblies"/> as a singleton. Not trim or Native AOT safe.
    /// </summary>
    [RequiresUnreferencedCode("Assembly scanning is not trim or Native AOT safe. Register each type with AddTransformer<T>() instead.")]
    public static IServiceCollection AddTransformers(this IServiceCollection services, params Assembly[] assemblies) =>
        services.AddTransformers(ServiceLifetime.Singleton, assemblies);

    /// <summary>
    /// Registers every concrete transformer found in <paramref name="assemblies"/> with <paramref name="lifetime"/>. Not trim or Native AOT safe.
    /// </summary>
    [RequiresUnreferencedCode("Assembly scanning is not trim or Native AOT safe. Register each type with AddTransformer<T>() instead.")]
    public static IServiceCollection AddTransformers(this IServiceCollection services, ServiceLifetime lifetime, params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        foreach (var type in assemblies.SelectMany(assembly => assembly.DefinedTypes))
        {
            if (type is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false } && GetTransformerInterfaces(type).Count > 0)
            {
                services.AddTransformer(type, lifetime);
            }
        }

        return services;
    }

    private static List<Type> GetTransformerInterfaces([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type type) =>
        [.. type.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ITransformer<>))];
}
