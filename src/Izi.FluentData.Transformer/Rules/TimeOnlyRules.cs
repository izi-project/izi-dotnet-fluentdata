namespace Izi.FluentData.Transformer.Rules;

public static class TimeOnlyRules
{
    public static TransformerRule<TimeOnly> AddHours(double hours) =>
        RuleFactory.Create<TimeOnly>("ADD_HOURS", v => v.Add(TimeSpan.FromHours(hours)));

    public static TransformerRule<TimeOnly> AddMinutes(double minutes) =>
        RuleFactory.Create<TimeOnly>("ADD_MINUTES", v => v.Add(TimeSpan.FromMinutes(minutes)));

    public static TransformerRule<TimeOnly> AddSeconds(double seconds) =>
        RuleFactory.Create<TimeOnly>("ADD_SECONDS", v => v.Add(TimeSpan.FromSeconds(seconds)));

    public static TransformerRule<TimeOnly> AddMilliseconds(double milliseconds) =>
        RuleFactory.Create<TimeOnly>("ADD_MILLISECONDS", v => v.Add(TimeSpan.FromMilliseconds(milliseconds)));

    public static TransformerRule<TimeOnly> Add(TimeSpan value) =>
        RuleFactory.Create<TimeOnly>("ADD", v => v.Add(value));

    public static TransformerRule<TimeOnly> Subtract(TimeSpan value) =>
        RuleFactory.Create<TimeOnly>("SUBTRACT", v => v.Add(-value));

    public static TransformerRule<TimeOnly> RoundTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeOnly>("ROUND_TO", v => new TimeOnly(DateRuleHelpers.WrapTicks(DateRuleHelpers.RoundTicks(v.Ticks, unit))));
    }

    public static TransformerRule<TimeOnly> TruncateTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeOnly>("TRUNCATE_TO", v => new TimeOnly(DateRuleHelpers.WrapTicks(DateRuleHelpers.FloorTicks(v.Ticks, unit))));
    }

    public static TransformerRule<TimeOnly> CeilingTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeOnly>("CEILING_TO", v => new TimeOnly(DateRuleHelpers.WrapTicks(DateRuleHelpers.CeilingTicks(v.Ticks, unit))));
    }

    public static TransformerRule<TimeOnly> WithHour(int hour)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 23);
        return RuleFactory.Create<TimeOnly>("WITH_HOUR", v => DateRuleHelpers.WithTime(v, hour, v.Minute, v.Second, v.Millisecond));
    }

    public static TransformerRule<TimeOnly> WithMinute(int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);
        return RuleFactory.Create<TimeOnly>("WITH_MINUTE", v => DateRuleHelpers.WithTime(v, v.Hour, minute, v.Second, v.Millisecond));
    }

    public static TransformerRule<TimeOnly> WithSecond(int second)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(second, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(second, 59);
        return RuleFactory.Create<TimeOnly>("WITH_SECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, second, v.Millisecond));
    }

    public static TransformerRule<TimeOnly> WithMillisecond(int millisecond)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(millisecond, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(millisecond, 999);
        return RuleFactory.Create<TimeOnly>("WITH_MILLISECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, v.Second, millisecond));
    }

    public static TransformerRule<TimeOnly> DefaultIfMinValue(TimeOnly defaultValue) =>
        RuleFactory.Create<TimeOnly>("DEFAULT_IF_MIN_VALUE", v => v == TimeOnly.MinValue ? defaultValue : v);

    public static TransformerRule<TimeOnly> DefaultIfMaxValue(TimeOnly defaultValue) =>
        RuleFactory.Create<TimeOnly>("DEFAULT_IF_MAX_VALUE", v => v == TimeOnly.MaxValue ? defaultValue : v);
}
