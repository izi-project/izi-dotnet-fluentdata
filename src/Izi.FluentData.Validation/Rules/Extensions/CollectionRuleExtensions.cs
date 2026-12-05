using System.Collections;

namespace Izi.FluentData.Validation.Rules.Extensions;

/// <summary>Builder extensions for <see cref="CollectionRules"/>.</summary>
public static class CollectionRuleExtensions
{
    /// <summary>Fails when the collection is null or has no items.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotEmpty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.NotEmpty<TProperty>(message));

    /// <summary>Fails when the collection is null or has no items. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> NotEmpty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.NotEmpty<TProperty>(message));

    /// <summary>Fails unless the collection is null or has no items.</summary>
    public static PropertyRuleBuilder<T, TProperty> Empty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Empty<TProperty>(message));

    /// <summary>Fails unless the collection is null or has no items. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> Empty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Empty<TProperty>(message));

    /// <summary>Fails unless the collection has exactly <paramref name="length"/> items. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int length, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(length, message));

    /// <summary>Fails unless the collection has exactly <paramref name="length"/> items. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int length, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(length, message));

    /// <summary>Fails unless the collection has between <paramref name="min"/> and <paramref name="max"/> items. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, int max, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(min, max, message));

    /// <summary>Fails unless the collection has between <paramref name="min"/> and <paramref name="max"/> items. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, int max, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(min, max, message));

    /// <summary>Fails when the collection has fewer than <paramref name="min"/> items. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> MinLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MinLength<TProperty>(min, message));

    /// <summary>Fails when the collection has fewer than <paramref name="min"/> items. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> MinLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MinLength<TProperty>(min, message));

    /// <summary>Fails when the collection has more than <paramref name="max"/> items. Null passes.</summary>
    public static PropertyRuleBuilder<T, TProperty> MaxLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int max, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MaxLength<TProperty>(max, message));

    /// <summary>Fails when the collection has more than <paramref name="max"/> items. Null passes. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> MaxLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int max, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MaxLength<TProperty>(max, message));
}
