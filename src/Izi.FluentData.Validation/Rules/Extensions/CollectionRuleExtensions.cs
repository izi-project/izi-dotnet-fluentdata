using System.Collections;

namespace Izi.FluentData.Validation.Rules.Extensions;

public static class CollectionRuleExtensions
{
    public static PropertyRuleBuilder<T, TProperty> NotEmpty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.NotEmpty<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> NotEmpty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.NotEmpty<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> Empty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Empty<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> Empty<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Empty<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int length, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(length, message));

    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int length, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(length, message));

    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, int max, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(min, max, message));

    public static PropertyRuleBuilder<T, TProperty> Length<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, int max, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.Length<TProperty>(min, max, message));

    public static PropertyRuleBuilder<T, TProperty> MinLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MinLength<TProperty>(min, message));

    public static PropertyRuleBuilder<T, TProperty> MinLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int min, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MinLength<TProperty>(min, message));

    public static PropertyRuleBuilder<T, TProperty> MaxLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int max, string? message = null) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MaxLength<TProperty>(max, message));

    public static PropertyRuleBuilder<T, TProperty> MaxLength<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, int max, Func<TProperty, string> message) where TProperty : IEnumerable? =>
        builder.AddRule(CollectionRules.MaxLength<TProperty>(max, message));
}
