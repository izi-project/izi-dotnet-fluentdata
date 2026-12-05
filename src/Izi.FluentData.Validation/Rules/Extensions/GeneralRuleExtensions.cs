namespace Izi.FluentData.Validation.Rules.Extensions;

/// <summary>Builder extensions for <see cref="GeneralRules"/>.</summary>
public static class GeneralRuleExtensions
{
    /// <summary>Fails when the value is null.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotNull<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) =>
        builder.AddRule(GeneralRules.NotNull<TProperty>(message));

    /// <summary>Fails when the value is null. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotNull<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotNull<TProperty>(message));

    /// <summary>Fails when the value is not null.</summary>
    public static PropertyRuleBuilder<T, TProperty> Null<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) =>
        builder.AddRule(GeneralRules.Null<TProperty>(message));

    /// <summary>Fails when the value is not null. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> Null<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.Null<TProperty>(message));

    /// <summary>Fails when the value is null or the type default, such as 0 or Guid.Empty.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotDefault<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) =>
        builder.AddRule(GeneralRules.NotDefault<TProperty>(message));

    /// <summary>Fails when the value is null or the type default, such as 0 or Guid.Empty. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotDefault<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotDefault<TProperty>(message));

    /// <summary>Fails unless the value equals <paramref name="expected"/>.</summary>
    public static PropertyRuleBuilder<T, TProperty> Equal<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, string? message = null) =>
        builder.AddRule(GeneralRules.Equal<TProperty>(expected, message));

    /// <summary>Fails unless the value equals <paramref name="expected"/>. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> Equal<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.Equal<TProperty>(expected, message));

    /// <summary>Fails when the value equals <paramref name="expected"/>.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, string? message = null) =>
        builder.AddRule(GeneralRules.NotEqual<TProperty>(expected, message));

    /// <summary>Fails when the value equals <paramref name="expected"/>. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotEqual<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, TProperty expected, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotEqual<TProperty>(expected, message));

    /// <summary>Fails unless the value is one of <paramref name="values"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> In<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, string? message = null) =>
        builder.AddRule(GeneralRules.In<TProperty>(values, message));

    /// <summary>Fails unless the value is one of <paramref name="values"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> In<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.In<TProperty>(values, message));

    /// <summary>Fails when the value is one of <paramref name="values"/>. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotIn<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, string? message = null) =>
        builder.AddRule(GeneralRules.NotIn<TProperty>(values, message));

    /// <summary>Fails when the value is one of <paramref name="values"/>. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotIn<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, IEnumerable<TProperty> values, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.NotIn<TProperty>(values, message));

    /// <summary>Fails when <paramref name="predicate"/> returns false.</summary>
    public static PropertyRuleBuilder<T, TProperty> Must<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, bool> predicate, string? message = null) =>
        builder.AddRule(GeneralRules.Must<TProperty>(predicate, message));

    /// <summary>Fails when <paramref name="predicate"/> returns false. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> Must<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, bool> predicate, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.Must<TProperty>(predicate, message));

    /// <summary>Fails when the async <paramref name="predicate"/> returns false.</summary>
    public static PropertyRuleBuilder<T, TProperty> MustAsync<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, CancellationToken, ValueTask<bool>> predicate, string? message = null) =>
        builder.AddRule(GeneralRules.MustAsync<TProperty>(predicate, message));

    /// <summary>Fails when the async <paramref name="predicate"/> returns false. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> MustAsync<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, CancellationToken, ValueTask<bool>> predicate, Func<TProperty, string> message) =>
        builder.AddRule(GeneralRules.MustAsync<TProperty>(predicate, message));
}
