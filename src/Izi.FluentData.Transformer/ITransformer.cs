namespace Izi.FluentData.Transformer;

/// <summary>Transforms a value of type <typeparamref name="T"/>.</summary>
public interface ITransformer<T>
{
    /// <summary>Transforms <paramref name="value"/> and returns the result.</summary>
    ValueTask<T> TransformAsync(T value, CancellationToken cancellationToken = default);
}