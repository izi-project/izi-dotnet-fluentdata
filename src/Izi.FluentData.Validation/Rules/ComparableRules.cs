namespace Izi.FluentData.Validation.Rules;

public static class ComparableRules
{
    public static ValidatorRule<TProperty> LessThan<TProperty>(TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        LessThan<TProperty>(threshold, RuleFactory.Message<TProperty>(message ?? $"Value must be less than {threshold}."));

    public static ValidatorRule<TProperty> LessThan<TProperty>(TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty>
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("LESS_THAN", v => v is null || v.CompareTo(threshold) < 0, message);
    }

    public static ValidatorRule<TProperty> LessThanOrEqual<TProperty>(TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        LessThanOrEqual<TProperty>(threshold, RuleFactory.Message<TProperty>(message ?? $"Value must be less than or equal to {threshold}."));

    public static ValidatorRule<TProperty> LessThanOrEqual<TProperty>(TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty>
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("LESS_THAN_OR_EQUAL", v => v is null || v.CompareTo(threshold) <= 0, message);
    }

    public static ValidatorRule<TProperty> GreaterThan<TProperty>(TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        GreaterThan<TProperty>(threshold, RuleFactory.Message<TProperty>(message ?? $"Value must be greater than {threshold}."));

    public static ValidatorRule<TProperty> GreaterThan<TProperty>(TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty>
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("GREATER_THAN", v => v is null || v.CompareTo(threshold) > 0, message);
    }

    public static ValidatorRule<TProperty> GreaterThanOrEqual<TProperty>(TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        GreaterThanOrEqual<TProperty>(threshold, RuleFactory.Message<TProperty>(message ?? $"Value must be greater than or equal to {threshold}."));

    public static ValidatorRule<TProperty> GreaterThanOrEqual<TProperty>(TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty>
    {
        ArgumentNullException.ThrowIfNull(message);
        return RuleFactory.Create<TProperty>("GREATER_THAN_OR_EQUAL", v => v is null || v.CompareTo(threshold) >= 0, message);
    }

    public static ValidatorRule<TProperty> Range<TProperty>(TProperty min, TProperty max, string? message = null) where TProperty : IComparable<TProperty> =>
        Range<TProperty>(min, max, RuleFactory.Message<TProperty>(message ?? $"Value must be between {min} and {max}."));

    public static ValidatorRule<TProperty> Range<TProperty>(TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : IComparable<TProperty>
    {
        ArgumentNullException.ThrowIfNull(message);
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentException($"'{nameof(min)}' cannot be greater than '{nameof(max)}'.", nameof(min));
        }

        return RuleFactory.Create<TProperty>("RANGE", v => v is null || (v.CompareTo(min) >= 0 && v.CompareTo(max) <= 0), message);
    }

    public static ValidatorRule<TProperty> NotRange<TProperty>(TProperty min, TProperty max, string? message = null) where TProperty : IComparable<TProperty> =>
        NotRange<TProperty>(min, max, RuleFactory.Message<TProperty>(message ?? $"Value must not be between {min} and {max}."));

    public static ValidatorRule<TProperty> NotRange<TProperty>(TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : IComparable<TProperty>
    {
        ArgumentNullException.ThrowIfNull(message);
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentException($"'{nameof(min)}' cannot be greater than '{nameof(max)}'.", nameof(min));
        }

        return RuleFactory.Create<TProperty>("NOT_RANGE", v => v is null || v.CompareTo(min) < 0 || v.CompareTo(max) > 0, message);
    }
}
