namespace Izi.FluentData.Transformer.Rules;

/// <summary>Transformation rules for <see cref="TimeOnly"/>.</summary>
public static class TimeOnlyRules
{
    /// <summary>Adds hours.</summary>
    public static TransformerRule<TimeOnly> AddHours(double hours) =>
        RuleFactory.Create<TimeOnly>("ADD_HOURS", v => v.Add(TimeSpan.FromHours(hours)));

    /// <summary>Adds minutes.</summary>
    public static TransformerRule<TimeOnly> AddMinutes(double minutes) =>
        RuleFactory.Create<TimeOnly>("ADD_MINUTES", v => v.Add(TimeSpan.FromMinutes(minutes)));

    /// <summary>Adds seconds.</summary>
    public static TransformerRule<TimeOnly> AddSeconds(double seconds) =>
        RuleFactory.Create<TimeOnly>("ADD_SECONDS", v => v.Add(TimeSpan.FromSeconds(seconds)));

    /// <summary>Adds milliseconds.</summary>
    public static TransformerRule<TimeOnly> AddMilliseconds(double milliseconds) =>
        RuleFactory.Create<TimeOnly>("ADD_MILLISECONDS", v => v.Add(TimeSpan.FromMilliseconds(milliseconds)));

    /// <summary>Adds the <paramref name="value"/> time span.</summary>
    public static TransformerRule<TimeOnly> Add(TimeSpan value) =>
        RuleFactory.Create<TimeOnly>("ADD", v => v.Add(value));

    /// <summary>Subtracts the <paramref name="value"/> time span.</summary>
    public static TransformerRule<TimeOnly> Subtract(TimeSpan value) =>
        RuleFactory.Create<TimeOnly>("SUBTRACT", v => v.Add(-value));

    /// <summary>Rounds to the nearest multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<TimeOnly> RoundTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeOnly>("ROUND_TO", v => new TimeOnly(DateRuleHelpers.WrapTicks(DateRuleHelpers.RoundTicks(v.Ticks, unit))));
    }

    /// <summary>Rounds down to a multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<TimeOnly> TruncateTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeOnly>("TRUNCATE_TO", v => new TimeOnly(DateRuleHelpers.WrapTicks(DateRuleHelpers.FloorTicks(v.Ticks, unit))));
    }

    /// <summary>Rounds up to the next multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<TimeOnly> CeilingTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeOnly>("CEILING_TO", v => new TimeOnly(DateRuleHelpers.WrapTicks(DateRuleHelpers.CeilingTicks(v.Ticks, unit))));
    }

    /// <summary>Sets the hour.</summary>
    public static TransformerRule<TimeOnly> WithHour(int hour)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 23);
        return RuleFactory.Create<TimeOnly>("WITH_HOUR", v => DateRuleHelpers.WithTime(v, hour, v.Minute, v.Second, v.Millisecond));
    }

    /// <summary>Sets the minute.</summary>
    public static TransformerRule<TimeOnly> WithMinute(int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);
        return RuleFactory.Create<TimeOnly>("WITH_MINUTE", v => DateRuleHelpers.WithTime(v, v.Hour, minute, v.Second, v.Millisecond));
    }

    /// <summary>Sets the second.</summary>
    public static TransformerRule<TimeOnly> WithSecond(int second)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(second, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(second, 59);
        return RuleFactory.Create<TimeOnly>("WITH_SECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, second, v.Millisecond));
    }

    /// <summary>Sets the millisecond.</summary>
    public static TransformerRule<TimeOnly> WithMillisecond(int millisecond)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(millisecond, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(millisecond, 999);
        return RuleFactory.Create<TimeOnly>("WITH_MILLISECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, v.Second, millisecond));
    }

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<TimeOnly> DefaultIfMinValue(TimeOnly defaultValue) =>
        RuleFactory.Create<TimeOnly>("DEFAULT_IF_MIN_VALUE", v => v == TimeOnly.MinValue ? defaultValue : v);

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<TimeOnly> DefaultIfMaxValue(TimeOnly defaultValue) =>
        RuleFactory.Create<TimeOnly>("DEFAULT_IF_MAX_VALUE", v => v == TimeOnly.MaxValue ? defaultValue : v);
}
