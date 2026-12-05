namespace Izi.FluentData.Transformer.Rules;

public static class DateTimeRules
{
    public static TransformerRule<DateTime> AddYears(int years) =>
        RuleFactory.Create<DateTime>("ADD_YEARS", v => v.AddYears(years));

    public static TransformerRule<DateTime> AddMonths(int months) =>
        RuleFactory.Create<DateTime>("ADD_MONTHS", v => v.AddMonths(months));

    public static TransformerRule<DateTime> AddDays(double days) =>
        RuleFactory.Create<DateTime>("ADD_DAYS", v => v.AddDays(days));

    public static TransformerRule<DateTime> AddHours(double hours) =>
        RuleFactory.Create<DateTime>("ADD_HOURS", v => v.AddHours(hours));

    public static TransformerRule<DateTime> AddMinutes(double minutes) =>
        RuleFactory.Create<DateTime>("ADD_MINUTES", v => v.AddMinutes(minutes));

    public static TransformerRule<DateTime> AddSeconds(double seconds) =>
        RuleFactory.Create<DateTime>("ADD_SECONDS", v => v.AddSeconds(seconds));

    public static TransformerRule<DateTime> AddMilliseconds(double milliseconds) =>
        RuleFactory.Create<DateTime>("ADD_MILLISECONDS", v => v.AddMilliseconds(milliseconds));

    public static TransformerRule<DateTime> Add(TimeSpan value) =>
        RuleFactory.Create<DateTime>("ADD", v => v.Add(value));

    public static TransformerRule<DateTime> Subtract(TimeSpan value) =>
        RuleFactory.Create<DateTime>("SUBTRACT", v => v.Subtract(value));

    public static TransformerRule<DateTime> StartOfDay() =>
        RuleFactory.Create<DateTime>("START_OF_DAY", v => v.Date);

    public static TransformerRule<DateTime> EndOfDay() =>
        RuleFactory.Create<DateTime>("END_OF_DAY", v => v.Date.AddDays(1).AddTicks(-1));

    public static TransformerRule<DateTime> StartOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateTime>("START_OF_WEEK", v => v.Date.AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    public static TransformerRule<DateTime> EndOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateTime>("END_OF_WEEK", v => v.Date.AddDays(7 - DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)).AddTicks(-1));

    public static TransformerRule<DateTime> StartOfMonth() =>
        RuleFactory.Create<DateTime>("START_OF_MONTH", v => new DateTime(v.Year, v.Month, 1, 0, 0, 0, v.Kind));

    public static TransformerRule<DateTime> EndOfMonth() =>
        RuleFactory.Create<DateTime>("END_OF_MONTH", v => new DateTime(v.Year, v.Month, 1, 0, 0, 0, v.Kind).AddMonths(1).AddTicks(-1));

    public static TransformerRule<DateTime> StartOfQuarter() =>
        RuleFactory.Create<DateTime>("START_OF_QUARTER", v => new DateTime(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Kind));

    public static TransformerRule<DateTime> EndOfQuarter() =>
        RuleFactory.Create<DateTime>("END_OF_QUARTER", v => new DateTime(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Kind).AddMonths(3).AddTicks(-1));

    public static TransformerRule<DateTime> StartOfYear() =>
        RuleFactory.Create<DateTime>("START_OF_YEAR", v => new DateTime(v.Year, 1, 1, 0, 0, 0, v.Kind));

    public static TransformerRule<DateTime> EndOfYear() =>
        RuleFactory.Create<DateTime>("END_OF_YEAR", v => new DateTime(v.Year, 1, 1, 0, 0, 0, v.Kind).AddYears(1).AddTicks(-1));

    public static TransformerRule<DateTime> RoundTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<DateTime>("ROUND_TO", v => new DateTime(DateRuleHelpers.RoundTicks(v.Ticks, unit), v.Kind));
    }

    public static TransformerRule<DateTime> TruncateTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<DateTime>("TRUNCATE_TO", v => new DateTime(DateRuleHelpers.FloorTicks(v.Ticks, unit), v.Kind));
    }

    public static TransformerRule<DateTime> CeilingTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<DateTime>("CEILING_TO", v => new DateTime(DateRuleHelpers.CeilingTicks(v.Ticks, unit), v.Kind));
    }

    public static TransformerRule<DateTime> WithYear(int year) =>
        RuleFactory.Create<DateTime>("WITH_YEAR", v => DateRuleHelpers.WithDate(v, year, v.Month, v.Day));

    public static TransformerRule<DateTime> WithMonth(int month) =>
        RuleFactory.Create<DateTime>("WITH_MONTH", v => DateRuleHelpers.WithDate(v, v.Year, month, v.Day));

    public static TransformerRule<DateTime> WithDay(int day) =>
        RuleFactory.Create<DateTime>("WITH_DAY", v => DateRuleHelpers.WithDate(v, v.Year, v.Month, day));

    public static TransformerRule<DateTime> WithHour(int hour)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 23);
        return RuleFactory.Create<DateTime>("WITH_HOUR", v => DateRuleHelpers.WithTime(v, hour, v.Minute, v.Second, v.Millisecond));
    }

    public static TransformerRule<DateTime> WithMinute(int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);
        return RuleFactory.Create<DateTime>("WITH_MINUTE", v => DateRuleHelpers.WithTime(v, v.Hour, minute, v.Second, v.Millisecond));
    }

    public static TransformerRule<DateTime> WithSecond(int second)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(second, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(second, 59);
        return RuleFactory.Create<DateTime>("WITH_SECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, second, v.Millisecond));
    }

    public static TransformerRule<DateTime> WithMillisecond(int millisecond)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(millisecond, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(millisecond, 999);
        return RuleFactory.Create<DateTime>("WITH_MILLISECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, v.Second, millisecond));
    }

    public static TransformerRule<DateTime> SetTimeOfDay(TimeOnly timeOfDay) =>
        RuleFactory.Create<DateTime>("SET_TIME_OF_DAY", v => v.Date.Add(timeOfDay.ToTimeSpan()));

    public static TransformerRule<DateTime> SetDate(DateOnly date) =>
        RuleFactory.Create<DateTime>("SET_DATE", v => date.ToDateTime(TimeOnly.FromTimeSpan(v.TimeOfDay), v.Kind));

    public static TransformerRule<DateTime> NextDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateTime>("NEXT_DAY_OF_WEEK", v => v.AddDays(DateRuleHelpers.DaysUntil(v.DayOfWeek, dayOfWeek)));

    public static TransformerRule<DateTime> PreviousDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateTime>("PREVIOUS_DAY_OF_WEEK", v => v.AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, dayOfWeek, false)));

    public static TransformerRule<DateTime> AddBusinessDays(int count, IEnumerable<DateOnly>? holidays = null)
    {
        var holidaySet = holidays is null ? null : new HashSet<DateOnly>(holidays);
        return RuleFactory.Create<DateTime>("ADD_BUSINESS_DAYS", v => DateRuleHelpers.AddBusinessDays(v, count, holidaySet));
    }

    public static TransformerRule<DateTime> NextBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(1, holidays);

    public static TransformerRule<DateTime> PreviousBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(-1, holidays);

    public static TransformerRule<DateTime> ToUniversalTime() =>
        RuleFactory.Create<DateTime>("TO_UNIVERSAL_TIME", v => v.ToUniversalTime());

    public static TransformerRule<DateTime> SpecifyKind(DateTimeKind kind) =>
        RuleFactory.Create<DateTime>("SPECIFY_KIND", v => DateTime.SpecifyKind(v, kind));

    public static TransformerRule<DateTime> ConvertToTimeZone(TimeZoneInfo timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);
        return RuleFactory.Create<DateTime>("CONVERT_TO_TIME_ZONE", v => TimeZoneInfo.ConvertTime(v, timeZone));
    }

    public static TransformerRule<DateTime> DefaultIfMinValue(DateTime defaultValue) =>
        RuleFactory.Create<DateTime>("DEFAULT_IF_MIN_VALUE", v => v == DateTime.MinValue ? defaultValue : v);

    public static TransformerRule<DateTime> DefaultIfMaxValue(DateTime defaultValue) =>
        RuleFactory.Create<DateTime>("DEFAULT_IF_MAX_VALUE", v => v == DateTime.MaxValue ? defaultValue : v);
}
