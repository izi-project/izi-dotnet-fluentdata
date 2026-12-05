namespace Izi.FluentData.Validation.Rules.Extensions;

public static class DecimalRuleExtensions
{
    public static PropertyRuleBuilder<T, decimal> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal> builder, int precision, int scale, string? message = null) =>
        builder.AddRule(DecimalRules.PrecisionScale(precision, scale, message));

    public static PropertyRuleBuilder<T, decimal> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal> builder, int precision, int scale, Func<decimal, string> message) =>
        builder.AddRule(DecimalRules.PrecisionScale(precision, scale, message));

    public static PropertyRuleBuilder<T, decimal?> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal?> builder, int precision, int scale, string? message = null) =>
        builder.AddRule(RuleFactory.Nullable(DecimalRules.PrecisionScale(precision, scale, message)));

    public static PropertyRuleBuilder<T, decimal?> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal?> builder, int precision, int scale, Func<decimal, string> message) =>
        builder.AddRule(RuleFactory.Nullable(DecimalRules.PrecisionScale(precision, scale, message)));
}
