using System.Collections;

namespace Izi.FluentData.Validation.Rules;

public static class CollectionRules
{
    public static ValidatorRule<TProperty> NotEmpty<TProperty>(string? message = null) where TProperty : IEnumerable? =>
        NotEmpty<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value cannot be empty."));

    public static ValidatorRule<TProperty> NotEmpty<TProperty>(Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("NOT_EMPTY", v => v is not null && Count(v, 1) > 0, message);
    }

    public static ValidatorRule<TProperty> Empty<TProperty>(string? message = null) where TProperty : IEnumerable? =>
        Empty<TProperty>(RuleFactory.Message<TProperty>(message ?? "Value must be empty."));

    public static ValidatorRule<TProperty> Empty<TProperty>(Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("EMPTY", v => v is null || Count(v, 1) == 0, message);
    }

    public static ValidatorRule<TProperty> Length<TProperty>(int length, string? message = null) where TProperty : IEnumerable? =>
        Length<TProperty>(length, RuleFactory.Message<TProperty>(message ?? $"Value must have {length} items."));

    public static ValidatorRule<TProperty> Length<TProperty>(int length, Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        return RuleFactory.Create<TProperty>("LENGTH", v => v is null || Count(v, length + 1) == length, message);
    }

    public static ValidatorRule<TProperty> Length<TProperty>(int min, int max, string? message = null) where TProperty : IEnumerable? =>
        Length<TProperty>(min, max, RuleFactory.Message<TProperty>(message ?? $"Value must have between {min} and {max} items."));

    public static ValidatorRule<TProperty> Length<TProperty>(int min, int max, Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(min);
        ArgumentOutOfRangeException.ThrowIfLessThan(max, min);

        return RuleFactory.Create<TProperty>("LENGTH", v => v is null || Count(v, max + 1) is var count && count >= min && count <= max, message);
    }

    public static ValidatorRule<TProperty> MinLength<TProperty>(int min, string? message = null) where TProperty : IEnumerable? =>
        MinLength<TProperty>(min, RuleFactory.Message<TProperty>(message ?? $"Value must have at least {min} items."));

    public static ValidatorRule<TProperty> MinLength<TProperty>(int min, Func<TProperty, string> message) where TProperty : IEnumerable?
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfNegative(min);

        return RuleFactory.Create<TProperty>("MIN_LENGTH", v => v is null || Count(v, min) >= min, message);
    }

    public static ValidatorRule<TProperty> MaxLength<TProperty>(int max, string? message = null) where TProperty : IEnumerable? =>
        MaxLength<TProperty>(max, RuleFactory.Message<TProperty>(message ?? $"Value must have at most {max} items."));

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
