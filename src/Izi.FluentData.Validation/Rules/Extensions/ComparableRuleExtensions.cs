namespace Izi.FluentData.Validation.Rules.Extensions;

public static class ComparableRuleExtensions
{
    public static PropertyRuleBuilder<T, TProperty> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThan<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThan<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty?> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThan<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty?> LessThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThan<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThanOrEqual<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.LessThanOrEqual<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty?> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThanOrEqual<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty?> LessThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.LessThanOrEqual<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThan<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThan<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty?> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThan<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty?> GreaterThan<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThan<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message));

    public static PropertyRuleBuilder<T, TProperty?> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty?> GreaterThanOrEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty threshold, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.GreaterThanOrEqual<TProperty>(threshold, message)));

    public static PropertyRuleBuilder<T, TProperty> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.Range<TProperty>(min, max, message));

    public static PropertyRuleBuilder<T, TProperty> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.Range<TProperty>(min, max, message));

    public static PropertyRuleBuilder<T, TProperty?> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.Range<TProperty>(min, max, message)));

    public static PropertyRuleBuilder<T, TProperty?> Range<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.Range<TProperty>(min, max, message)));

    public static PropertyRuleBuilder<T, TProperty> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, string? message = null) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.NotRange<TProperty>(min, max, message));

    public static PropertyRuleBuilder<T, TProperty> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : IComparable<TProperty> =>
        builder.AddRule(ComparableRules.NotRange<TProperty>(min, max, message));

    public static PropertyRuleBuilder<T, TProperty?> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, string? message = null) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.NotRange<TProperty>(min, max, message)));

    public static PropertyRuleBuilder<T, TProperty?> NotRange<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, TProperty min, TProperty max, Func<TProperty, string> message) where TProperty : struct, IComparable<TProperty> =>
        builder.AddRule(RuleFactory.Nullable(ComparableRules.NotRange<TProperty>(min, max, message)));
}
