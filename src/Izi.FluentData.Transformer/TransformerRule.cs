namespace Izi.FluentData.Transformer;

/// <summary>
/// A single transformation step built from a delegate. Exceptions it throws are wrapped in a <see cref="TransformationException"/>.
/// </summary>
public sealed class TransformerRule<T> : ITransformer<T>
{
    private readonly string? _ruleName;
    private readonly Func<T, CancellationToken, ValueTask<T>> _transform;

    /// <summary>The rule name shown in errors, such as <c>TRIM</c>.</summary>
    public string? RuleName => _ruleName;

    /// <summary>Creates an unnamed rule.</summary>
    public TransformerRule(Func<T, CancellationToken, ValueTask<T>> transform) : this(null, transform) {}

    /// <summary>Creates a named rule.</summary>
    public TransformerRule(string? ruleName, Func<T, CancellationToken, ValueTask<T>> transform)
    {
        ArgumentNullException.ThrowIfNull(transform);
        _ruleName = ruleName;
        _transform = transform;
    }

    /// <inheritdoc/>
    public ValueTask<T> TransformAsync(T value, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ValueTask<T> pending;

        try
        {
            pending = _transform(value, cancellationToken);
        }
        catch (Exception e) when (TransformationException.CanWrap(e))
        {
            throw TransformationException.Wrap(e, _ruleName);
        }

        // Fast path: no async state machine when the delegate finished synchronously.
        if (pending.IsCompletedSuccessfully)
        {
            return pending;
        }

        return TransformSlowAsync(pending);
    }

    private async ValueTask<T> TransformSlowAsync(ValueTask<T> pending)
    {
        try
        {
            return await pending.ConfigureAwait(false);
        }
        catch (Exception e) when (TransformationException.CanWrap(e))
        {
            throw TransformationException.Wrap(e, _ruleName);
        }
    }
}