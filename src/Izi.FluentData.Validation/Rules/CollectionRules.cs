using System.Collections;

namespace Izi.FluentData.Validation.Rules;

/// <summary>Validation rules for collections.</summary>
public static class CollectionRules
{
    /// <summary>Fails when the collection is null or has no items.</summary>
    public static ValidatorRule<TProperty> NotEmpty<TProperty>(string? message = null) where TProperty : IEnumerable? =>
        NotEmpty<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value cannot be empty."));

    /// <summary>Fails when the collection is null or has no items. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> NotEmpty<TProperty>(Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_EMPTY", v => v is not null && Count(v, 1) > 0, message);
    }

    /// <summary>Fails unless the collection is null or has no items.</summary>
    public static ValidatorRule<TProperty> Empty<TProperty>(string? message = null) where TProperty : IEnumerable? =>
        Empty<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value must be empty."));

    /// <summary>Fails unless the collection is null or has no items. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> Empty<TProperty>(Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("EMPTY", v => v is null || Count(v, 1) == 0, message);
    }

    /// <summary>Fails unless the collection has exactly <paramref name="length"/> items. Null passes.</summary>
    public static ValidatorRule<TProperty> Length<TProperty>(int length, string? message = null) where TProperty : IEnumerable? =>
        Length<TProperty>(length, RuleFactory.Message<TProperty>(message ?? $"Value must have {length} items."));

    /// <summary>Fails unless the collection has exactly <paramref name="length"/> items. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> Length<TProperty>(int length, Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        return RuleFactory.Create<TProperty>("LENGTH", v => v is null || Count(v, length + 1) == length, message);
    }

    /// <summary>Fails unless the collection has between <paramref name="min"/> and <paramref name="max"/> items. Null passes.</summary>
    public static ValidatorRule<TProperty> Length<TProperty>(int min, int max, string? message = null) where TProperty : IEnumerable? =>
        Length<TProperty>(min, max, RuleFactory.Message<TProperty>(message ?? $"Value must have between {min} and {max} items."));

    /// <summary>Fails unless the collection has between <paramref name="min"/> and <paramref name="max"/> items. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> Length<TProperty>(int min, int max, Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(min);
        ArgumentOutOfRangeException.ThrowIfLessThan(max, min);

        return RuleFactory.Create<TProperty>("LENGTH", v => v is null || Count(v, max + 1) is var count && count >= min && count <= max, message);
    }

    /// <summary>Fails when the collection has fewer than <paramref name="min"/> items. Null passes.</summary>
    public static ValidatorRule<TProperty> MinLength<TProperty>(int min, string? message = null) where TProperty : IEnumerable? =>
        MinLength<TProperty>(min, RuleFactory.Message<TProperty>(message ?? $"Value must have at least {min} items."));

    /// <summary>Fails when the collection has fewer than <paramref name="min"/> items. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> MinLength<TProperty>(int min, Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(min);

        return RuleFactory.Create<TProperty>("MIN_LENGTH", v => v is null || Count(v, min) >= min, message);
    }

    /// <summary>Fails when the collection has more than <paramref name="max"/> items. Null passes.</summary>
    public static ValidatorRule<TProperty> MaxLength<TProperty>(int max, string? message = null) where TProperty : IEnumerable? =>
        MaxLength<TProperty>(max, RuleFactory.Message<TProperty>(message ?? $"Value must have at most {max} items."));

    /// <summary>Fails when the collection has more than <paramref name="max"/> items. Null passes. The message is built from the failing value.</summary>
    public static ValidatorRule<TProperty> MaxLength<TProperty>(int max, Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(max);

        return RuleFactory.Create<TProperty>("MAX_LENGTH", v => v is null || Count(v, max + 1) <= max, message);
    }

    private static int Count(IEnumerable value, int limit)
    {
        if (value is ICollection collection)
        {
            return collection.Count;
        }

        var count = 0;
        var enumerator = value.GetEnumerator();

        try
        {
            while (count < limit && enumerator.MoveNext())
            {
                count++;
            }
        }
        finally
        {
            (enumerator as IDisposable)?.Dispose();
        }

        return count;
    }
}
