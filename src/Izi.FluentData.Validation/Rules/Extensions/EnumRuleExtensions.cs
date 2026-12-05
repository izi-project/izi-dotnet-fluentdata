namespace Izi.FluentData.Validation.Rules.Extensions;

/// <summary>Builder extensions for <see cref="EnumRules"/>.</summary>
public static class EnumRuleExtensions
{
    /// <summary>Fails unless the value is a defined member of the enum.</summary>
    public static PropertyRuleBuilder<T, TProperty> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) where TProperty : struct, Enum =>
        builder.AddRule(EnumRules.IsInEnum<TProperty>(message));

    /// <summary>Fails unless the value is a defined member of the enum. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) where TProperty : struct, Enum =>
        builder.AddRule(EnumRules.IsInEnum<TProperty>(message));

    /// <summary>Fails unless the value is a defined member of the enum.</summary>
    public static PropertyRuleBuilder<T, TProperty?> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, string? message = null) where TProperty : struct, Enum =>
        builder.AddRule(RuleFactory.Nullable(EnumRules.IsInEnum<TProperty>(message)));

    /// <summary>Fails unless the value is a defined member of the enum. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, TProperty?> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, Func<TProperty, string> message) where TProperty : struct, Enum =>
        builder.AddRule(RuleFactory.Nullable(EnumRules.IsInEnum<TProperty>(message)));
}
