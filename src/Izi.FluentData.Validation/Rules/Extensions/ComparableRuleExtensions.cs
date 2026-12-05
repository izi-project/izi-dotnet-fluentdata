namespace Izi.FluentData.Validation.Rules.Extensions;

/// <summary>Builder extensions for <see cref="ComparableRules"/>.</summary>
public static class ComparableRuleExtensions
{
    /// <summary>Fails unless the value is less than <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThan<TProperty>(threshold, message));

    /// <summary>Fails unless the value is less than <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThan<TProperty>(threshold, message));

    /// <summary>Fails unless the value is less than <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty?> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThan<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is less than <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty?> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThan<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is less than or equal to <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThanOrEqual<TProperty>(threshold, message));

    /// <summary>Fails unless the value is less than or equal to <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThanOrEqual<TProperty>(threshold, message));

    /// <summary>Fails unless the value is less than or equal to <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty?> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThanOrEqual<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is less than or equal to <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty?> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThanOrEqual<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is greater than <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThan<TProperty>(threshold, message));

    /// <summary>Fails unless the value is greater than <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThan<TProperty>(threshold, message));

    /// <summary>Fails unless the value is greater than <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty?> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThan<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is greater than <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty?> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThan<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is greater than or equal to <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message));

    /// <summary>Fails unless the value is greater than or equal to <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message));

    /// <summary>Fails unless the value is greater than or equal to <paramref name="threshold"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty?> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is greater than or equal to <paramref name="threshold"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty?> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message)));

    /// <summary>Fails unless the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.Range<TProperty>(min, max, message));

    /// <summary>Fails unless the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.Range<TProperty>(min, max, message));

    /// <summary>Fails unless the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty?> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.Range<TProperty>(min, max, message)));

    /// <summary>Fails unless the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty?> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.Range<TProperty>(min, max, message)));

    /// <summary>Fails when the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.NotRange<TProperty>(min, max, message));

    /// <summary>Fails when the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.NotRange<TProperty>(min, max, message));

    /// <summary>Fails when the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty?> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.NotRange<TProperty>(min, max, message)));

    /// <summary>Fails when the value is between <paramref name="min"/> and <paramref name="max"/>, inclusive. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty?> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.NotRange<TProperty>(min, max, message)));
}
