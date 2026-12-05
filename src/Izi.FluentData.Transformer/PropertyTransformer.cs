using System.Linq.Expressions;
using System.Reflection;

namespace Izi.FluentData.Transformer;

/// <summary>Reads one property, runs its rules in order and writes the result back.</summary>
internal sealed class PropertyTransformer<T, TProperty> : ITransformer<T>
{
    private readonly string? _propertyName;
    private readonly Func<T, TProperty> _getter;
    private readonly Func<T, TProperty, T> _setter;

    public string? PropertyName => _propertyName;

    internal List<ITransformer<TProperty>> Rules { get; } = [];

    /// <summary>
    /// Builds the getter and setter once. Only direct members such as <c>x =&gt; x.Name</c> are accepted.
    /// </summary>
    public PropertyTransformer(Expression<Func<T, TProperty>> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);

        if (selector.Body is not MemberExpression { Member: PropertyInfo or FieldInfo } member || member.Expression != selector.Parameters[0])
        {
            throw new ArgumentException($"'{selector}' must be a direct property or field access, such as x => x.Name.", nameof(selector));
        }

        if (member.Member is PropertyInfo { CanWrite: false })
        {
            throw new ArgumentException($"Property '{member.Member.Name}' has no setter.", nameof(selector));
        }

        _propertyName = member.Member.Name;
        (_getter, _setter) = CreateAccessors(selector, member);
    }

    public ValueTask<T> TransformAsync(T instance, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            var value = _getter(instance);

            for (var i = 0; i < Rules.Count; i++)
            {
                var pending = Rules[i].TransformAsync(value, cancellationToken);

                if (!pending.IsCompletedSuccessfully)
                {
                    return TransformSlowAsync(instance, pending, i, cancellationToken);
                }

                value = pending.Result;
            }

            return new ValueTask<T>(_setter(instance, value));
        }
        // Prefix the property name so nested errors read "Address.City".
        catch (TransformationException e)
        {
            AddPropertyName(e);
            throw;
        }
        catch (Exception e) when (TransformationException.CanWrap(e))
        {
            throw AddPropertyName(TransformationException.Wrap(e));
        }
    }

    private async ValueTask<T> TransformSlowAsync(T instance, ValueTask<TProperty> pending, int index, CancellationToken cancellationToken)
    {
        try
        {
            var value = await pending.ConfigureAwait(false);

            for (var i = index + 1; i < Rules.Count; i++)
            {
                value = await Rules[i].TransformAsync(value, cancellationToken).ConfigureAwait(false);
            }

            return _setter(instance, value);
        }
        catch (TransformationException e)
        {
            AddPropertyName(e);
            throw;
        }
        catch (Exception e) when (TransformationException.CanWrap(e))
        {
            throw AddPropertyName(TransformationException.Wrap(e));
        }
    }

    private TransformationException AddPropertyName(TransformationException e)
    {
        return e.WithPropertyName(string.IsNullOrEmpty(e.PropertyName) ? _propertyName : $"{_propertyName}.{e.PropertyName}");
    }

    /// <summary>
    /// Uses fast delegates for class properties (Native AOT friendly) and compiled expressions for structs and fields.
    /// </summary>
    private static (Func<T, TProperty> Getter, Func<T, TProperty, T> Setter) CreateAccessors(Expression<Func<T, TProperty>> selector, MemberExpression member)
    {
        if (!typeof(T).IsValueType && member.Member is PropertyInfo { GetMethod: { } getMethod, SetMethod: { } setMethod })
        {
            var getter = getMethod.CreateDelegate<Func<T, TProperty>>();
            var set = setMethod.CreateDelegate<Action<T, TProperty>>();
            return (getter, (instance, value) =>
            {
                set(instance, value);
                return instance;
            });
        }

        var instance = selector.Parameters[0];
        var value = Expression.Parameter(typeof(TProperty), "value");
        var body = Expression.Block(Expression.Assign(member, value), instance);

        return (selector.Compile(), Expression.Lambda<Func<T, TProperty, T>>(body, instance, value).Compile());
    }
}