namespace Izi.FluentData.Transformer;

public interface ITransformer<T>
{
    ValueTask<T> TransformAsync(T value, CancellationToken cancellationToken = default);
}