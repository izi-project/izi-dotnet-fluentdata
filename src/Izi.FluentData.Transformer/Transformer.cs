using System.Linq.Expressions;

namespace Izi.FluentData.Transformer;

/// <summary>Base class for object transformers. Declare rules in the constructor with <c>RuleFor</c>.</summary>
public class Transformer<T> : ITransformer<T>
{
    private readonly List<ITransformer<T>> _transformers = [];

    /// <summary>Starts the rules for a property, such as <c>RuleFor(x =&gt; x.Total)</c>.</summary>
    public PropertyRuleBuilder<TProperty> RuleFor<TProperty>(Expression<Func<T, TProperty>> selector)
    {
        var property = new PropertyTransformer<T, TProperty>(selector);
        _transformers.Add(property);
        return new PropertyRuleBuilder<TProperty>(property.Rules);
    }

    /// <summary>
    /// Starts the rules for a <see cref="string"/> property, nullable or not, so string rules apply to both.
    /// </summary>
    public PropertyRuleBuilder<string> RuleFor(Expression<Func<T, string?>> selector)
    {
        var property = new PropertyTransformer<T, string?>(selector);
        _transformers.Add(property);
        return new PropertyRuleBuilder<string>(property.Rules!);
    }

    /// <summary>Transforms a child object with its own rules. A <see langword="null"/> child is skipped.</summary>
    public void RuleFor<TProperty>(Expression<Func<T, TProperty?>> selector, Action<Transformer<TProperty>> configure) where TProperty : class
    {
        ArgumentNullException.ThrowIfNull(configure);

        var nested = new Transformer<TProperty>();
        configure(nested);

        var property = new PropertyTransformer<T, TProperty?>(selector);
        property.Rules.Add(nested!);
        _transformers.Add(property);
    }

    /// <summary>
    /// Runs every property rule on <paramref name="instance"/> and returns it. A <see langword="null"/> instance is returned unchanged.
    /// </summary>
    public ValueTask<T> TransformAsync(T instance, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (instance is null)
        {
            return new ValueTask<T>(instance);
        }

        for (var i = 0; i < _transformers.Count; i++)
        {
            var pending = _transformers[i].TransformAsync(instance, cancellationToken);

            if (!pending.IsCompletedSuccessfully)
            {
                return TransformSlowAsync(pending, i, cancellationToken);
            }

            instance = pending.Result;
        }

        return new ValueTask<T>(instance);
    }

    private async ValueTask<T> TransformSlowAsync(ValueTask<T> pending, int index, CancellationToken cancellationToken)
    {
        var instance = await pending.ConfigureAwait(false);

        for (var i = index + 1; i < _transformers.Count; i++)
        {
            instance = await _transformers[i].TransformAsync(instance, cancellationToken).ConfigureAwait(false);
        }

        return instance;
    }
}
