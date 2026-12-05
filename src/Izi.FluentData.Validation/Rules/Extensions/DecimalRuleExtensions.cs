namespace Izi.FluentData.Validation.Rules.Extensions;

/// <summary>Builder extensions for <see cref="DecimalRules"/>.</summary>
public static class DecimalRuleExtensions
{
    /// <summary>Fails unless the number fits SQL decimal(<paramref name="precision"/>, <paramref name="scale"/>). Trailing zeros are ignored.</summary>
    public static PropertyRuleBuilder<T, decimal> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal> builder, int precision, int scale, string? message = null) =>
        builder.AddRule(DecimalRules.PrecisionScale(precision, scale, message));

    /// <summary>Fails unless the number fits SQL decimal(<paramref name="precision"/>, <paramref name="scale"/>). Trailing zeros are ignored. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, decimal> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal> builder, int precision, int scale, Func<decimal, string> message) =>
        builder.AddRule(DecimalRules.PrecisionScale(precision, scale, message));

    /// <summary>Fails unless the number fits SQL decimal(<paramref name="precision"/>, <paramref name="scale"/>). Trailing zeros are ignored.</summary>
    public static PropertyRuleBuilder<T, decimal?> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal?> builder, int precision, int scale, string? message = null) =>
        builder.AddRule(RuleFactory.Nullable(DecimalRules.PrecisionScale(precision, scale, message)));

    /// <summary>Fails unless the number fits SQL decimal(<paramref name="precision"/>, <paramref name="scale"/>). Trailing zeros are ignored. The message is built from the failing value.</summary>
    public static PropertyRuleBuilder<T, decimal?> PrecisionScale<T>(this PropertyRuleBuilder<T, decimal?> builder, int precision, int scale, Func<decimal, string> message) =>
        builder.AddRule(RuleFactory.Nullable(DecimalRules.PrecisionScale(precision, scale, message)));
}
