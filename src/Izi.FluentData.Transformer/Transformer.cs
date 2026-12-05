using System.Linq.Expressions;

namespace Izi.FluentData.Transformer;

public class Transformer<T> : ITransformer<T>
{
    private readonly List<ITransformer<T>> _transformers = [];

    public PropertyRuleBuilder<TProperty> RuleFor<TProperty>(Expression<Func<T, TProperty>> selector)
    {
        var property = new PropertyTransformer<T, TProperty>(selector);
        _transformers.Add(property);
        return new PropertyRuleBuilder<TProperty>(property.Rules);
    }

    public PropertyRuleBuilder<string> RuleFor(Expression<Func<T, string?>> selector)
    {
        var property = new PropertyTransformer<T, string?>(selector);
        _transformers.Add(property);
        return new PropertyRuleBuilder<string>(property.Rules!);
    }

    public void RuleFor<TProperty>(Expression<Func<T, TProperty?>> selector, Action<Transformer<TProperty>> configure) where TProperty : class
    {
        ArgumentNullException.ThrowIfNull(configure);

        var nested = new Transformer<TProperty>();
        configure(nested);

        var property = new PropertyTransformer<T, TProperty?>(selector);
        property.Rules.Add(nested!);
        _transformers.Add(property);
    }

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
