namespace Izi.FluentData.Transformer.Rules;

public static class TimeSpanRules
{
    public static TransformerRule<TimeSpan> AddDays(double days) =>
        RuleFactory.Create<TimeSpan>("ADD_DAYS", v => v + TimeSpan.FromDays(days));

    public static TransformerRule<TimeSpan> AddHours(double hours) =>
        RuleFactory.Create<TimeSpan>("ADD_HOURS", v => v + TimeSpan.FromHours(hours));

    public static TransformerRule<TimeSpan> AddMinutes(double minutes) =>
        RuleFactory.Create<TimeSpan>("ADD_MINUTES", v => v + TimeSpan.FromMinutes(minutes));

    public static TransformerRule<TimeSpan> AddSeconds(double seconds) =>
        RuleFactory.Create<TimeSpan>("ADD_SECONDS", v => v + TimeSpan.FromSeconds(seconds));

    public static TransformerRule<TimeSpan> AddMilliseconds(double milliseconds) =>
        RuleFactory.Create<TimeSpan>("ADD_MILLISECONDS", v => v + TimeSpan.FromMilliseconds(milliseconds));

    public static TransformerRule<TimeSpan> Add(TimeSpan value) =>
        RuleFactory.Create<TimeSpan>("ADD", v => v.Add(value));

    public static TransformerRule<TimeSpan> Subtract(TimeSpan value) =>
        RuleFactory.Create<TimeSpan>("SUBTRACT", v => v.Subtract(value));

    public static TransformerRule<TimeSpan> Negate() =>
        RuleFactory.Create<TimeSpan>("NEGATE", v => v.Negate());

    public static TransformerRule<TimeSpan> Duration() =>
        RuleFactory.Create<TimeSpan>("DURATION", v => v.Duration());

    public static TransformerRule<TimeSpan> RoundTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeSpan>("ROUND_TO", v => new TimeSpan(DateRuleHelpers.RoundTicks(v.Ticks, unit)));
    }

    public static TransformerRule<TimeSpan> TruncateTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeSpan>("TRUNCATE_TO", v => new TimeSpan(DateRuleHelpers.FloorTicks(v.Ticks, unit)));
    }

    public static TransformerRule<TimeSpan> CeilingTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<TimeSpan>("CEILING_TO", v => new TimeSpan(DateRuleHelpers.CeilingTicks(v.Ticks, unit)));
    }

    public static TransformerRule<TimeSpan> DefaultIfMinValue(TimeSpan defaultValue) =>
        RuleFactory.Create<TimeSpan>("DEFAULT_IF_MIN_VALUE", v => v == TimeSpan.MinValue ? defaultValue : v);

    public static TransformerRule<TimeSpan> DefaultIfMaxValue(TimeSpan defaultValue) =>
        RuleFactory.Create<TimeSpan>("DEFAULT_IF_MAX_VALUE", v => v == TimeSpan.MaxValue ? defaultValue : v);
}
