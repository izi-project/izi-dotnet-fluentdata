namespace Izi.FluentData.Transformer.Rules;

/// <summary>Transformation rules for <see cref="TimeSpan"/>.</summary>
public static class TimeSpanRules
{
    /// <summary>Adds days.</summary>
    public static TransformerRule<TimeSpan> AddDays(double days) =>
        RuleFactory.Create<TimeSpan>("ADD_DAYS", v => v + TimeSpan.FromDays(days));

    /// <summary>Adds hours.</summary>
    public static TransformerRule<TimeSpan> AddHours(double hours) =>
        RuleFactory.Create<TimeSpan>("ADD_HOURS", v => v + TimeSpan.FromHours(hours));

    /// <summary>Adds minutes.</summary>
    public static TransformerRule<TimeSpan> AddMinutes(double minutes) =>
        RuleFactory.Create<TimeSpan>("ADD_MINUTES", v => v + TimeSpan.FromMinutes(minutes));

    /// <summary>Adds seconds.</summary>
    public static TransformerRule<TimeSpan> AddSeconds(double seconds) =>
        RuleFactory.Create<TimeSpan>("ADD_SECONDS", v => v + TimeSpan.FromSeconds(seconds));

    /// <summary>Adds milliseconds.</summary>
    public static TransformerRule<TimeSpan> AddMilliseconds(double milliseconds) =>
        RuleFactory.Create<TimeSpan>("ADD_MILLISECONDS", v => v + TimeSpan.FromMilliseconds(milliseconds));

    /// <summary>Adds the <paramref name="value"/> time span.</summary>
    public static TransformerRule<TimeSpan> Add(TimeSpan value) =>
        RuleFactory.Create<TimeSpan>("ADD", v => v.Add(value));

    /// <summary>Subtracts the <paramref name="value"/> time span.</summary>
    public static TransformerRule<TimeSpan> Subtract(TimeSpan value) =>
        RuleFactory.Create<TimeSpan>("SUBTRACT", v => v.Subtract(value));

    /// <summary>Negates the value.</summary>
    public static TransformerRule<TimeSpan> Negate() =>
        RuleFactory.Create<TimeSpan>("NEGATE", v => v.Negate());

    /// <summary>Returns the absolute duration.</summary>
    public static TransformerRule<TimeSpan> Duration() =>
        RuleFactory.Create<TimeSpan>("DURATION", v => v.Duration());

    /// <summary>Rounds to the nearest multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<TimeSpan> RoundTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeSpan>("ROUND_TO", v => new TimeSpan(DateRuleHelpers.RoundTicks(v.Ticks, unit)));
    }

    /// <summary>Rounds down to a multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<TimeSpan> TruncateTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeSpan>("TRUNCATE_TO", v => new TimeSpan(DateRuleHelpers.FloorTicks(v.Ticks, unit)));
    }

    /// <summary>Rounds up to the next multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<TimeSpan> CeilingTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeSpan>("CEILING_TO", v => new TimeSpan(DateRuleHelpers.CeilingTicks(v.Ticks, unit)));
    }

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<TimeSpan> DefaultIfMinValue(TimeSpan defaultValue) =>
        RuleFactory.Create<TimeSpan>("DEFAULT_IF_MIN_VALUE", v => v == TimeSpan.MinValue ? defaultValue : v);

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<TimeSpan> DefaultIfMaxValue(TimeSpan defaultValue) =>
        RuleFactory.Create<TimeSpan>("DEFAULT_IF_MAX_VALUE", v => v == TimeSpan.MaxValue ? defaultValue : v);
}
