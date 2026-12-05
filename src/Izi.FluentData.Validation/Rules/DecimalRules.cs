namespace Izi.FluentData.Validation.Rules;

public static class DecimalRules
{
    public static ValidatorRule<decimal> PrecisionScale(int precision, int scale, string? message = null) =>
        PrecisionScale(precision, scale, RuleFactory.Message<decimal>(message ?? $"Value must have at most {precision} digits in total, with at most {scale} decimal places."));

    public static ValidatorRule<decimal> PrecisionScale(int precision, int scale, Func<decimal, string> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentOutOfRangeException.ThrowIfLessThan(precision, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(scale);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(scale, precision);

        return RuleFactory.Create<decimal>("PRECISION_SCALE", v => FitsPrecisionScale(v, precision, scale), message);
    }

    private static bool FitsPrecisionScale(decimal value, int precision, int scale)
    {
        var normalized = Math.Abs(value) / 1.0000000000000000000000000000m;
        var integerPart = decimal.Truncate(normalized);
        var integerDigits = 0;

        while (integerPart >= 1)
        {
            integerPart = decimal.Truncate(integerPart / 10);
            integerDigits++;
        }

        return normalized.Scale <= scale && integerDigits <= precision - scale;
    }
}
