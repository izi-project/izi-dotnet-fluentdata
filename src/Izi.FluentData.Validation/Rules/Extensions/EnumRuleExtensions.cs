namespace Izi.FluentData.Validation.Rules.Extensions;

public static class EnumRuleExtensions
{
    public static PropertyRuleBuilder<T, TProperty> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, string? message = null) where TProperty : struct, Enum =>
        builder.AddRule(EnumRules.IsInEnum<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty> builder, Func<TProperty, string> message) where TProperty : struct, Enum =>
        builder.AddRule(EnumRules.IsInEnum<TProperty>(message));

    public static PropertyRuleBuilder<T, TProperty?> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, string? message = null) where TProperty : struct, Enum =>
        builder.AddRule(RuleFactory.Nullable(EnumRules.IsInEnum<TProperty>(message)));

    public static PropertyRuleBuilder<T, TProperty?> IsInEnum<T, TProperty>(this PropertyRuleBuilder<T, TProperty?> builder, Func<TProperty, string> message) where TProperty : struct, Enum =>
        builder.AddRule(RuleFactory.Nullable(EnumRules.IsInEnum<TProperty>(message)));
}
