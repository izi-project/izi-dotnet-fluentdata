namespace Izi.FluentData.Transformer.Rules;

/// <summary>Transformation rules for <see cref="DateTimeOffset"/>.</summary>
public static class DateTimeOffsetRules
{
    /// <summary>Adds years.</summary>
    public static TransformerRule<DateTimeOffset> AddYears(int years) =>
        RuleFactory.Create<DateTimeOffset>("ADD_YEARS", v => v.AddYears(years));

    /// <summary>Adds months.</summary>
    public static TransformerRule<DateTimeOffset> AddMonths(int months) =>
        RuleFactory.Create<DateTimeOffset>("ADD_MONTHS", v => v.AddMonths(months));

    /// <summary>Adds days.</summary>
    public static TransformerRule<DateTimeOffset> AddDays(double days) =>
        RuleFactory.Create<DateTimeOffset>("ADD_DAYS", v => v.AddDays(days));

    /// <summary>Adds hours.</summary>
    public static TransformerRule<DateTimeOffset> AddHours(double hours) =>
        RuleFactory.Create<DateTimeOffset>("ADD_HOURS", v => v.AddHours(hours));

    /// <summary>Adds minutes.</summary>
    public static TransformerRule<DateTimeOffset> AddMinutes(double minutes) =>
        RuleFactory.Create<DateTimeOffset>("ADD_MINUTES", v => v.AddMinutes(minutes));

    /// <summary>Adds seconds.</summary>
    public static TransformerRule<DateTimeOffset> AddSeconds(double seconds) =>
        RuleFactory.Create<DateTimeOffset>("ADD_SECONDS", v => v.AddSeconds(seconds));

    /// <summary>Adds milliseconds.</summary>
    public static TransformerRule<DateTimeOffset> AddMilliseconds(double milliseconds) =>
        RuleFactory.Create<DateTimeOffset>("ADD_MILLISECONDS", v => v.AddMilliseconds(milliseconds));

    /// <summary>Adds the <paramref name="value"/> time span.</summary>
    public static TransformerRule<DateTimeOffset> Add(TimeSpan value) =>
        RuleFactory.Create<DateTimeOffset>("ADD", v => v.Add(value));

    /// <summary>Subtracts the <paramref name="value"/> time span.</summary>
    public static TransformerRule<DateTimeOffset> Subtract(TimeSpan value) =>
        RuleFactory.Create<DateTimeOffset>("SUBTRACT", v => v.Subtract(value));

    /// <summary>Moves to midnight.</summary>
    public static TransformerRule<DateTimeOffset> StartOfDay() =>
        RuleFactory.Create<DateTimeOffset>("START_OF_DAY", v => new DateTimeOffset(v.Date, v.Offset));

    /// <summary>Moves to the last tick of the day.</summary>
    public static TransformerRule<DateTimeOffset> EndOfDay() =>
        RuleFactory.Create<DateTimeOffset>("END_OF_DAY", v => new DateTimeOffset(v.Date, v.Offset).AddDays(1).AddTicks(-1));

    /// <summary>Moves to the start of the week that begins on <paramref name="firstDayOfWeek"/>.</summary>
    public static TransformerRule<DateTimeOffset> StartOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateTimeOffset>("START_OF_WEEK", v => new DateTimeOffset(v.Date, v.Offset).AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    /// <summary>Moves to the end of the week that starts on <paramref name="firstDayOfWeek"/>.</summary>
    public static TransformerRule<DateTimeOffset> EndOfWeek(DayOfWeek firstDayOfWeek) =>
        RuleFactory.Create<DateTimeOffset>("END_OF_WEEK", v => new DateTimeOffset(v.Date, v.Offset).AddDays(7 - DateRuleHelpers.DaysSince(v.DayOfWeek, firstDayOfWeek, true)).AddTicks(-1));

    /// <summary>Moves to the first day of the month at midnight.</summary>
    public static TransformerRule<DateTimeOffset> StartOfMonth() =>
        RuleFactory.Create<DateTimeOffset>("START_OF_MONTH", v => new DateTimeOffset(v.Year, v.Month, 1, 0, 0, 0, v.Offset));

    /// <summary>Moves to the end of the month.</summary>
    public static TransformerRule<DateTimeOffset> EndOfMonth() =>
        RuleFactory.Create<DateTimeOffset>("END_OF_MONTH", v => new DateTimeOffset(v.Year, v.Month, 1, 0, 0, 0, v.Offset).AddMonths(1).AddTicks(-1));

    /// <summary>Moves to the first day of the quarter at midnight.</summary>
    public static TransformerRule<DateTimeOffset> StartOfQuarter() =>
        RuleFactory.Create<DateTimeOffset>("START_OF_QUARTER", v => new DateTimeOffset(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Offset));

    /// <summary>Moves to the end of the quarter.</summary>
    public static TransformerRule<DateTimeOffset> EndOfQuarter() =>
        RuleFactory.Create<DateTimeOffset>("END_OF_QUARTER", v => new DateTimeOffset(v.Year, DateRuleHelpers.QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Offset).AddMonths(3).AddTicks(-1));

    /// <summary>Moves to January 1st at midnight.</summary>
    public static TransformerRule<DateTimeOffset> StartOfYear() =>
        RuleFactory.Create<DateTimeOffset>("START_OF_YEAR", v => new DateTimeOffset(v.Year, 1, 1, 0, 0, 0, v.Offset));

    /// <summary>Moves to the end of the year.</summary>
    public static TransformerRule<DateTimeOffset> EndOfYear() =>
        RuleFactory.Create<DateTimeOffset>("END_OF_YEAR", v => new DateTimeOffset(v.Year, 1, 1, 0, 0, 0, v.Offset).AddYears(1).AddTicks(-1));

    /// <summary>Rounds to the nearest multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<DateTimeOffset> RoundTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<DateTimeOffset>("ROUND_TO", v => new DateTimeOffset(DateRuleHelpers.RoundTicks(v.Ticks, unit), v.Offset));
    }

    /// <summary>Rounds down to a multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<DateTimeOffset> TruncateTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<DateTimeOffset>("TRUNCATE_TO", v => new DateTimeOffset(DateRuleHelpers.FloorTicks(v.Ticks, unit), v.Offset));
    }

    /// <summary>Rounds up to the next multiple of <paramref name="interval"/>.</summary>
    public static TransformerRule<DateTimeOffset> CeilingTo(TimeSpan interval)
    {
        var unit = DateRuleHelpers.RequirePositive(interval);
        return RuleFactory.Create<DateTimeOffset>("CEILING_TO", v => new DateTimeOffset(DateRuleHelpers.CeilingTicks(v.Ticks, unit), v.Offset));
    }

    /// <summary>Sets the year.</summary>
    public static TransformerRule<DateTimeOffset> WithYear(int year) =>
        RuleFactory.Create<DateTimeOffset>("WITH_YEAR", v => DateRuleHelpers.WithDate(v, year, v.Month, v.Day));

    /// <summary>Sets the month.</summary>
    public static TransformerRule<DateTimeOffset> WithMonth(int month) =>
        RuleFactory.Create<DateTimeOffset>("WITH_MONTH", v => DateRuleHelpers.WithDate(v, v.Year, month, v.Day));

    /// <summary>Sets the day.</summary>
    public static TransformerRule<DateTimeOffset> WithDay(int day) =>
        RuleFactory.Create<DateTimeOffset>("WITH_DAY", v => DateRuleHelpers.WithDate(v, v.Year, v.Month, day));

    /// <summary>Sets the hour.</summary>
    public static TransformerRule<DateTimeOffset> WithHour(int hour)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 23);
        return RuleFactory.Create<DateTimeOffset>("WITH_HOUR", v => DateRuleHelpers.WithTime(v, hour, v.Minute, v.Second, v.Millisecond));
    }

    /// <summary>Sets the minute.</summary>
    public static TransformerRule<DateTimeOffset> WithMinute(int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);
        return RuleFactory.Create<DateTimeOffset>("WITH_MINUTE", v => DateRuleHelpers.WithTime(v, v.Hour, minute, v.Second, v.Millisecond));
    }

    /// <summary>Sets the second.</summary>
    public static TransformerRule<DateTimeOffset> WithSecond(int second)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(second, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(second, 59);
        return RuleFactory.Create<DateTimeOffset>("WITH_SECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, second, v.Millisecond));
    }

    /// <summary>Sets the millisecond.</summary>
    public static TransformerRule<DateTimeOffset> WithMillisecond(int millisecond)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(millisecond, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(millisecond, 999);
        return RuleFactory.Create<DateTimeOffset>("WITH_MILLISECOND", v => DateRuleHelpers.WithTime(v, v.Hour, v.Minute, v.Second, millisecond));
    }

    /// <summary>Replaces the time and keeps the date.</summary>
    public static TransformerRule<DateTimeOffset> SetTimeOfDay(TimeOnly timeOfDay) =>
        RuleFactory.Create<DateTimeOffset>("SET_TIME_OF_DAY", v => new DateTimeOffset(v.Date, v.Offset).Add(timeOfDay.ToTimeSpan()));

    /// <summary>Replaces the date and keeps the time.</summary>
    public static TransformerRule<DateTimeOffset> SetDate(DateOnly date) =>
        RuleFactory.Create<DateTimeOffset>("SET_DATE", v => new DateTimeOffset(date.Year, date.Month, date.Day, 0, 0, 0, v.Offset).Add(v.TimeOfDay));

    /// <summary>Moves to the next <paramref name="dayOfWeek"/>, always forward.</summary>
    public static TransformerRule<DateTimeOffset> NextDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateTimeOffset>("NEXT_DAY_OF_WEEK", v => v.AddDays(DateRuleHelpers.DaysUntil(v.DayOfWeek, dayOfWeek)));

    /// <summary>Moves to the previous <paramref name="dayOfWeek"/>, always backward.</summary>
    public static TransformerRule<DateTimeOffset> PreviousDayOfWeek(DayOfWeek dayOfWeek) =>
        RuleFactory.Create<DateTimeOffset>("PREVIOUS_DAY_OF_WEEK", v => v.AddDays(-DateRuleHelpers.DaysSince(v.DayOfWeek, dayOfWeek, false)));

    /// <summary>Adds <paramref name="count"/> business days (Monday to Friday), skipping <paramref name="holidays"/>. Negative values go back.</summary>
    public static TransformerRule<DateTimeOffset> AddBusinessDays(int count, IEnumerable<DateOnly>? holidays = null)
    {
        var holidaySet = holidays is null ? null : new HashSet<DateOnly>(holidays);
        return RuleFactory.Create<DateTimeOffset>("ADD_BUSINESS_DAYS", v => DateRuleHelpers.AddBusinessDays(v, count, holidaySet));
    }

    /// <summary>Moves to the next business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static TransformerRule<DateTimeOffset> NextBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(1, holidays);

    /// <summary>Moves to the previous business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static TransformerRule<DateTimeOffset> PreviousBusinessDay(IEnumerable<DateOnly>? holidays = null) =>
        AddBusinessDays(-1, holidays);

    /// <summary>Converts to UTC.</summary>
    public static TransformerRule<DateTimeOffset> ToUniversalTime() =>
        RuleFactory.Create<DateTimeOffset>("TO_UNIVERSAL_TIME", v => v.ToUniversalTime());

    /// <summary>Converts to <paramref name="offset"/>.</summary>
    public static TransformerRule<DateTimeOffset> ToOffset(TimeSpan offset) =>
        RuleFactory.Create<DateTimeOffset>("TO_OFFSET", v => v.ToOffset(offset));

    /// <summary>Converts the value to <paramref name="timeZone"/>.</summary>
    public static TransformerRule<DateTimeOffset> ConvertToTimeZone(TimeZoneInfo timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);
        return RuleFactory.Create<DateTimeOffset>("CONVERT_TO_TIME_ZONE", v => TimeZoneInfo.ConvertTime(v, timeZone));
    }

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<DateTimeOffset> DefaultIfMinValue(DateTimeOffset defaultValue) =>
        RuleFactory.Create<DateTimeOffset>("DEFAULT_IF_MIN_VALUE", v => v == DateTimeOffset.MinValue ? defaultValue : v);

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static TransformerRule<DateTimeOffset> DefaultIfMaxValue(DateTimeOffset defaultValue) =>
        RuleFactory.Create<DateTimeOffset>("DEFAULT_IF_MAX_VALUE", v => v == DateTimeOffset.MaxValue ? defaultValue : v);
}
