namespace Izi.FluentData.Transformer;

public interface ITransformerRule<T>
{
    ValueTask<T> TransformAsync(T value, CancellationToken cancellationToken = default);
}

public sealed class TransformerRule<T> : ITransformerRule<T>
{
    private readonly Func<T, CancellationToken, ValueTask<T>> _transform;

    public TransformerRule(Func<T, CancellationToken, ValueTask<T>> transform)
    {
        ArgumentNullException.ThrowIfNull(transform);
        _transform = transform;
    }

    public ValueTask<T> TransformAsync(T value, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}