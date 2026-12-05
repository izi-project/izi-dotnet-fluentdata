namespace Izi.FluentData.Validation.Rules.Extensions;

public static class GeneralRuleExtensions
{
    public static PropertyRuleBuilder<T, TProperty> NotNull<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) =>
        builder.AddRule(GeneralRules.NotNull<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> NotNull<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotNull<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> Null<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) =>
        builder.AddRule(GeneralRules.Null<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> Null<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.Null<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> NotDefault<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) =>
        builder.AddRule(GeneralRules.NotDefault<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> NotDefault<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotDefault<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> Equal<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, string? message = null) =>
        builder.AddRule(GeneralRules.Equal<TProperty>(expected, message));

    public static PropertyRuleBuilder<T, TProperty> Equal<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.Equal<TProperty>(expected, message));

    public static PropertyRuleBuilder<T, TProperty> NotEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, string? message = null) =>
        builder.AddRule(GeneralRules.NotEqual<TProperty>(expected, message));

    public static PropertyRuleBuilder<T, TProperty> NotEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotEqual<TProperty>(expected, message));

    public static PropertyRuleBuilder<T, TProperty> In<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, string? message = null) =>
        builder.AddRule(GeneralRules.In<TProperty>(values, message));

    public static PropertyRuleBuilder<T, TProperty> In<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.In<TProperty>(values, message));

    public static PropertyRuleBuilder<T, TProperty> NotIn<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, string? message = null) =>
        builder.AddRule(GeneralRules.NotIn<TProperty>(values, message));

    public static PropertyRuleBuilder<T, TProperty> NotIn<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotIn<TProperty>(values, message));

    public static PropertyRuleBuilder<T, TProperty> Must<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, bool> predicate, string? message = null) =>
        builder.AddRule(GeneralRules.Must<TProperty>(predicate, message));

    public static PropertyRuleBuilder<T, TProperty> Must<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, bool> predicate, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.Must<TProperty>(predicate, message));

    public static PropertyRuleBuilder<T, TProperty> MustAsync<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, CancellationToken, ValueTask<bool>> predicate, string? message = null) =>
        builder.AddRule(GeneralRules.MustAsync<TProperty>(predicate, message));

    public static PropertyRuleBuilder<T, TProperty> MustAsync<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, CancellationToken, ValueTask<bool>> predicate, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.MustAsync<TProperty>(predicate, message));
}
