namespace Izi.FluentData.Transformer.Rules;

public static class DateTimeRules
{
    public static PropertyRuleBuilder<DateTime> AddYears(this PropertyRuleBuilder<DateTime> builder, int years) =>
        RuleFactory.Add(builder, "ADD_YEARS", v => v.AddYears(years));

    public static PropertyRuleBuilder<DateTimeOffset> AddYears(this PropertyRuleBuilder<DateTimeOffset> builder, int years) =>
        RuleFactory.Add(builder, "ADD_YEARS", v => v.AddYears(years));

    public static PropertyRuleBuilder<DateOnly> AddYears(this PropertyRuleBuilder<DateOnly> builder, int years) =>
        RuleFactory.Add(builder, "ADD_YEARS", v => v.AddYears(years));

    public static PropertyRuleBuilder<DateTime> AddMonths(this PropertyRuleBuilder<DateTime> builder, int months) =>
        RuleFactory.Add(builder, "ADD_MONTHS", v => v.AddMonths(months));

    public static PropertyRuleBuilder<DateTimeOffset> AddMonths(this PropertyRuleBuilder<DateTimeOffset> builder, int months) =>
        RuleFactory.Add(builder, "ADD_MONTHS", v => v.AddMonths(months));

    public static PropertyRuleBuilder<DateOnly> AddMonths(this PropertyRuleBuilder<DateOnly> builder, int months) =>
        RuleFactory.Add(builder, "ADD_MONTHS", v => v.AddMonths(months));

    public static PropertyRuleBuilder<DateTime> AddDays(this PropertyRuleBuilder<DateTime> builder, double days) =>
        RuleFactory.Add(builder, "ADD_DAYS", v => v.AddDays(days));

    public static PropertyRuleBuilder<DateTimeOffset> AddDays(this PropertyRuleBuilder<DateTimeOffset> builder, double days) =>
        RuleFactory.Add(builder, "ADD_DAYS", v => v.AddDays(days));

    public static PropertyRuleBuilder<DateOnly> AddDays(this PropertyRuleBuilder<DateOnly> builder, int days) =>
        RuleFactory.Add(builder, "ADD_DAYS", v => v.AddDays(days));

    public static PropertyRuleBuilder<TimeSpan> AddDays(this PropertyRuleBuilder<TimeSpan> builder, double days) =>
        RuleFactory.Add(builder, "ADD_DAYS", v => v + TimeSpan.FromDays(days));

    public static PropertyRuleBuilder<DateTime> AddHours(this PropertyRuleBuilder<DateTime> builder, double hours) =>
        RuleFactory.Add(builder, "ADD_HOURS", v => v.AddHours(hours));

    public static PropertyRuleBuilder<DateTimeOffset> AddHours(this PropertyRuleBuilder<DateTimeOffset> builder, double hours) =>
        RuleFactory.Add(builder, "ADD_HOURS", v => v.AddHours(hours));

    public static PropertyRuleBuilder<TimeOnly> AddHours(this PropertyRuleBuilder<TimeOnly> builder, double hours) =>
        RuleFactory.Add(builder, "ADD_HOURS", v => v.Add(TimeSpan.FromHours(hours)));

    public static PropertyRuleBuilder<TimeSpan> AddHours(this PropertyRuleBuilder<TimeSpan> builder, double hours) =>
        RuleFactory.Add(builder, "ADD_HOURS", v => v + TimeSpan.FromHours(hours));

    public static PropertyRuleBuilder<DateTime> AddMinutes(this PropertyRuleBuilder<DateTime> builder, double minutes) =>
        RuleFactory.Add(builder, "ADD_MINUTES", v => v.AddMinutes(minutes));

    public static PropertyRuleBuilder<DateTimeOffset> AddMinutes(this PropertyRuleBuilder<DateTimeOffset> builder, double minutes) =>
        RuleFactory.Add(builder, "ADD_MINUTES", v => v.AddMinutes(minutes));

    public static PropertyRuleBuilder<TimeOnly> AddMinutes(this PropertyRuleBuilder<TimeOnly> builder, double minutes) =>
        RuleFactory.Add(builder, "ADD_MINUTES", v => v.Add(TimeSpan.FromMinutes(minutes)));

    public static PropertyRuleBuilder<TimeSpan> AddMinutes(this PropertyRuleBuilder<TimeSpan> builder, double minutes) =>
        RuleFactory.Add(builder, "ADD_MINUTES", v => v + TimeSpan.FromMinutes(minutes));

    public static PropertyRuleBuilder<DateTime> AddSeconds(this PropertyRuleBuilder<DateTime> builder, double seconds) =>
        RuleFactory.Add(builder, "ADD_SECONDS", v => v.AddSeconds(seconds));

    public static PropertyRuleBuilder<DateTimeOffset> AddSeconds(this PropertyRuleBuilder<DateTimeOffset> builder, double seconds) =>
        RuleFactory.Add(builder, "ADD_SECONDS", v => v.AddSeconds(seconds));

    public static PropertyRuleBuilder<TimeOnly> AddSeconds(this PropertyRuleBuilder<TimeOnly> builder, double seconds) =>
        RuleFactory.Add(builder, "ADD_SECONDS", v => v.Add(TimeSpan.FromSeconds(seconds)));

    public static PropertyRuleBuilder<TimeSpan> AddSeconds(this PropertyRuleBuilder<TimeSpan> builder, double seconds) =>
        RuleFactory.Add(builder, "ADD_SECONDS", v => v + TimeSpan.FromSeconds(seconds));

    public static PropertyRuleBuilder<DateTime> AddMilliseconds(this PropertyRuleBuilder<DateTime> builder, double milliseconds) =>
        RuleFactory.Add(builder, "ADD_MILLISECONDS", v => v.AddMilliseconds(milliseconds));

    public static PropertyRuleBuilder<DateTimeOffset> AddMilliseconds(this PropertyRuleBuilder<DateTimeOffset> builder, double milliseconds) =>
        RuleFactory.Add(builder, "ADD_MILLISECONDS", v => v.AddMilliseconds(milliseconds));

    public static PropertyRuleBuilder<TimeOnly> AddMilliseconds(this PropertyRuleBuilder<TimeOnly> builder, double milliseconds) =>
        RuleFactory.Add(builder, "ADD_MILLISECONDS", v => v.Add(TimeSpan.FromMilliseconds(milliseconds)));

    public static PropertyRuleBuilder<TimeSpan> AddMilliseconds(this PropertyRuleBuilder<TimeSpan> builder, double milliseconds) =>
        RuleFactory.Add(builder, "ADD_MILLISECONDS", v => v + TimeSpan.FromMilliseconds(milliseconds));

    public static PropertyRuleBuilder<DateTime> Add(this PropertyRuleBuilder<DateTime> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "ADD", v => v.Add(value));

    public static PropertyRuleBuilder<DateTimeOffset> Add(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "ADD", v => v.Add(value));

    public static PropertyRuleBuilder<TimeOnly> Add(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "ADD", v => v.Add(value));

    public static PropertyRuleBuilder<TimeSpan> Add(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "ADD", v => v.Add(value));

    public static PropertyRuleBuilder<DateTime> Subtract(this PropertyRuleBuilder<DateTime> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "SUBTRACT", v => v.Subtract(value));

    public static PropertyRuleBuilder<DateTimeOffset> Subtract(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "SUBTRACT", v => v.Subtract(value));

    public static PropertyRuleBuilder<TimeSpan> Subtract(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "SUBTRACT", v => v.Subtract(value));

    public static PropertyRuleBuilder<TimeOnly> Subtract(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan value) =>
        RuleFactory.Add(builder, "SUBTRACT", v => v.Add(-value));

    public static PropertyRuleBuilder<TimeSpan> Negate(this PropertyRuleBuilder<TimeSpan> builder) =>
        RuleFactory.Add(builder, "NEGATE", v => v.Negate());

    public static PropertyRuleBuilder<TimeSpan> Duration(this PropertyRuleBuilder<TimeSpan> builder) =>
        RuleFactory.Add(builder, "DURATION", v => v.Duration());

    public static PropertyRuleBuilder<DateTime> StartOfDay(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "START_OF_DAY", v => v.Date);

    public static PropertyRuleBuilder<DateTimeOffset> StartOfDay(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "START_OF_DAY", v => new DateTimeOffset(v.Date, v.Offset));

    public static PropertyRuleBuilder<DateTime> EndOfDay(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "END_OF_DAY", v => v.Date.AddDays(1).AddTicks(-1));

    public static PropertyRuleBuilder<DateTimeOffset> EndOfDay(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "END_OF_DAY", v => new DateTimeOffset(v.Date, v.Offset).AddDays(1).AddTicks(-1));

    public static PropertyRuleBuilder<DateTime> StartOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek firstDayOfWeek) =>
        RuleFactory.Add(builder, "START_OF_WEEK", v => v.Date.AddDays(-DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    public static PropertyRuleBuilder<DateTimeOffset> StartOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek firstDayOfWeek) =>
        RuleFactory.Add(builder, "START_OF_WEEK", v => new DateTimeOffset(v.Date, v.Offset).AddDays(-DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    public static PropertyRuleBuilder<DateOnly> StartOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek firstDayOfWeek) =>
        RuleFactory.Add(builder, "START_OF_WEEK", v => v.AddDays(-DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    public static PropertyRuleBuilder<DateTime> EndOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek firstDayOfWeek) =>
        RuleFactory.Add(builder, "END_OF_WEEK", v => v.Date.AddDays(7 - DaysSince(v.DayOfWeek, firstDayOfWeek, true)).AddTicks(-1));

    public static PropertyRuleBuilder<DateTimeOffset> EndOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek firstDayOfWeek) =>
        RuleFactory.Add(builder, "END_OF_WEEK", v => new DateTimeOffset(v.Date, v.Offset).AddDays(7 - DaysSince(v.DayOfWeek, firstDayOfWeek, true)).AddTicks(-1));

    public static PropertyRuleBuilder<DateOnly> EndOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek firstDayOfWeek) =>
        RuleFactory.Add(builder, "END_OF_WEEK", v => v.AddDays(6 - DaysSince(v.DayOfWeek, firstDayOfWeek, true)));

    public static PropertyRuleBuilder<DateTime> StartOfMonth(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "START_OF_MONTH", v => new DateTime(v.Year, v.Month, 1, 0, 0, 0, v.Kind));

    public static PropertyRuleBuilder<DateTimeOffset> StartOfMonth(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "START_OF_MONTH", v => new DateTimeOffset(v.Year, v.Month, 1, 0, 0, 0, v.Offset));

    public static PropertyRuleBuilder<DateOnly> StartOfMonth(this PropertyRuleBuilder<DateOnly> builder) =>
        RuleFactory.Add(builder, "START_OF_MONTH", v => new DateOnly(v.Year, v.Month, 1));

    public static PropertyRuleBuilder<DateTime> EndOfMonth(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "END_OF_MONTH", v => new DateTime(v.Year, v.Month, 1, 0, 0, 0, v.Kind).AddMonths(1).AddTicks(-1));

    public static PropertyRuleBuilder<DateTimeOffset> EndOfMonth(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "END_OF_MONTH", v => new DateTimeOffset(v.Year, v.Month, 1, 0, 0, 0, v.Offset).AddMonths(1).AddTicks(-1));

    public static PropertyRuleBuilder<DateOnly> EndOfMonth(this PropertyRuleBuilder<DateOnly> builder) =>
        RuleFactory.Add(builder, "END_OF_MONTH", v => new DateOnly(v.Year, v.Month, DateTime.DaysInMonth(v.Year, v.Month)));

    public static PropertyRuleBuilder<DateTime> StartOfQuarter(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "START_OF_QUARTER", v => new DateTime(v.Year, QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Kind));

    public static PropertyRuleBuilder<DateTimeOffset> StartOfQuarter(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "START_OF_QUARTER", v => new DateTimeOffset(v.Year, QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Offset));

    public static PropertyRuleBuilder<DateOnly> StartOfQuarter(this PropertyRuleBuilder<DateOnly> builder) =>
        RuleFactory.Add(builder, "START_OF_QUARTER", v => new DateOnly(v.Year, QuarterStartMonth(v.Month), 1));

    public static PropertyRuleBuilder<DateTime> EndOfQuarter(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "END_OF_QUARTER", v => new DateTime(v.Year, QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Kind).AddMonths(3).AddTicks(-1));

    public static PropertyRuleBuilder<DateTimeOffset> EndOfQuarter(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "END_OF_QUARTER", v => new DateTimeOffset(v.Year, QuarterStartMonth(v.Month), 1, 0, 0, 0, v.Offset).AddMonths(3).AddTicks(-1));

    public static PropertyRuleBuilder<DateOnly> EndOfQuarter(this PropertyRuleBuilder<DateOnly> builder) =>
        RuleFactory.Add(builder, "END_OF_QUARTER", v => new DateOnly(v.Year, QuarterStartMonth(v.Month), 1).AddMonths(3).AddDays(-1));

    public static PropertyRuleBuilder<DateTime> StartOfYear(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "START_OF_YEAR", v => new DateTime(v.Year, 1, 1, 0, 0, 0, v.Kind));

    public static PropertyRuleBuilder<DateTimeOffset> StartOfYear(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "START_OF_YEAR", v => new DateTimeOffset(v.Year, 1, 1, 0, 0, 0, v.Offset));

    public static PropertyRuleBuilder<DateOnly> StartOfYear(this PropertyRuleBuilder<DateOnly> builder) =>
        RuleFactory.Add(builder, "START_OF_YEAR", v => new DateOnly(v.Year, 1, 1));

    public static PropertyRuleBuilder<DateTime> EndOfYear(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "END_OF_YEAR", v => new DateTime(v.Year, 1, 1, 0, 0, 0, v.Kind).AddYears(1).AddTicks(-1));

    public static PropertyRuleBuilder<DateTimeOffset> EndOfYear(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "END_OF_YEAR", v => new DateTimeOffset(v.Year, 1, 1, 0, 0, 0, v.Offset).AddYears(1).AddTicks(-1));

    public static PropertyRuleBuilder<DateOnly> EndOfYear(this PropertyRuleBuilder<DateOnly> builder) =>
        RuleFactory.Add(builder, "END_OF_YEAR", v => new DateOnly(v.Year, 12, 31));

    public static PropertyRuleBuilder<DateTime> RoundTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "ROUND_TO", v => new DateTime(RoundTicks(v.Ticks, unit), v.Kind));
    }

    public static PropertyRuleBuilder<DateTimeOffset> RoundTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "ROUND_TO", v => new DateTimeOffset(RoundTicks(v.Ticks, unit), v.Offset));
    }

    public static PropertyRuleBuilder<TimeOnly> RoundTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "ROUND_TO", v => new TimeOnly(WrapTicks(RoundTicks(v.Ticks, unit))));
    }

    public static PropertyRuleBuilder<TimeSpan> RoundTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "ROUND_TO", v => new TimeSpan(RoundTicks(v.Ticks, unit)));
    }

    public static PropertyRuleBuilder<DateTime> TruncateTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "TRUNCATE_TO", v => new DateTime(FloorTicks(v.Ticks, unit), v.Kind));
    }

    public static PropertyRuleBuilder<DateTimeOffset> TruncateTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "TRUNCATE_TO", v => new DateTimeOffset(FloorTicks(v.Ticks, unit), v.Offset));
    }

    public static PropertyRuleBuilder<TimeOnly> TruncateTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "TRUNCATE_TO", v => new TimeOnly(WrapTicks(FloorTicks(v.Ticks, unit))));
    }

    public static PropertyRuleBuilder<TimeSpan> TruncateTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "TRUNCATE_TO", v => new TimeSpan(FloorTicks(v.Ticks, unit)));
    }

    public static PropertyRuleBuilder<DateTime> CeilingTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "CEILING_TO", v => new DateTime(CeilingTicks(v.Ticks, unit), v.Kind));
    }

    public static PropertyRuleBuilder<DateTimeOffset> CeilingTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "CEILING_TO", v => new DateTimeOffset(CeilingTicks(v.Ticks, unit), v.Offset));
    }

    public static PropertyRuleBuilder<TimeOnly> CeilingTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "CEILING_TO", v => new TimeOnly(WrapTicks(CeilingTicks(v.Ticks, unit))));
    }

    public static PropertyRuleBuilder<TimeSpan> CeilingTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval)
    {
        var unit = RequirePositive(interval);
        return RuleFactory.Add(builder, "CEILING_TO", v => new TimeSpan(CeilingTicks(v.Ticks, unit)));
    }

    public static PropertyRuleBuilder<DateTime> WithYear(this PropertyRuleBuilder<DateTime> builder, int year) =>
        RuleFactory.Add(builder, "WITH_YEAR", v => WithDate(v, year, v.Month, v.Day));

    public static PropertyRuleBuilder<DateTimeOffset> WithYear(this PropertyRuleBuilder<DateTimeOffset> builder, int year) =>
        RuleFactory.Add(builder, "WITH_YEAR", v => WithDate(v, year, v.Month, v.Day));

    public static PropertyRuleBuilder<DateOnly> WithYear(this PropertyRuleBuilder<DateOnly> builder, int year) =>
        RuleFactory.Add(builder, "WITH_YEAR", v => new DateOnly(year, v.Month, v.Day));

    public static PropertyRuleBuilder<DateTime> WithMonth(this PropertyRuleBuilder<DateTime> builder, int month) =>
        RuleFactory.Add(builder, "WITH_MONTH", v => WithDate(v, v.Year, month, v.Day));

    public static PropertyRuleBuilder<DateTimeOffset> WithMonth(this PropertyRuleBuilder<DateTimeOffset> builder, int month) =>
        RuleFactory.Add(builder, "WITH_MONTH", v => WithDate(v, v.Year, month, v.Day));

    public static PropertyRuleBuilder<DateOnly> WithMonth(this PropertyRuleBuilder<DateOnly> builder, int month) =>
        RuleFactory.Add(builder, "WITH_MONTH", v => new DateOnly(v.Year, month, v.Day));

    public static PropertyRuleBuilder<DateTime> WithDay(this PropertyRuleBuilder<DateTime> builder, int day) =>
        RuleFactory.Add(builder, "WITH_DAY", v => WithDate(v, v.Year, v.Month, day));

    public static PropertyRuleBuilder<DateTimeOffset> WithDay(this PropertyRuleBuilder<DateTimeOffset> builder, int day) =>
        RuleFactory.Add(builder, "WITH_DAY", v => WithDate(v, v.Year, v.Month, day));

    public static PropertyRuleBuilder<DateOnly> WithDay(this PropertyRuleBuilder<DateOnly> builder, int day) =>
        RuleFactory.Add(builder, "WITH_DAY", v => new DateOnly(v.Year, v.Month, day));

    public static PropertyRuleBuilder<DateTime> WithHour(this PropertyRuleBuilder<DateTime> builder, int hour)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 23);
        return RuleFactory.Add(builder, "WITH_HOUR", v => WithTime(v, hour, v.Minute, v.Second, v.Millisecond));
    }

    public static PropertyRuleBuilder<DateTimeOffset> WithHour(this PropertyRuleBuilder<DateTimeOffset> builder, int hour)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 23);
        return RuleFactory.Add(builder, "WITH_HOUR", v => WithTime(v, hour, v.Minute, v.Second, v.Millisecond));
    }

    public static PropertyRuleBuilder<TimeOnly> WithHour(this PropertyRuleBuilder<TimeOnly> builder, int hour)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 23);
        return RuleFactory.Add(builder, "WITH_HOUR", v => WithTime(v, hour, v.Minute, v.Second, v.Millisecond));
    }

    public static PropertyRuleBuilder<DateTime> WithMinute(this PropertyRuleBuilder<DateTime> builder, int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);
        return RuleFactory.Add(builder, "WITH_MINUTE", v => WithTime(v, v.Hour, minute, v.Second, v.Millisecond));
    }

    public static PropertyRuleBuilder<DateTimeOffset> WithMinute(this PropertyRuleBuilder<DateTimeOffset> builder, int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);
        return RuleFactory.Add(builder, "WITH_MINUTE", v => WithTime(v, v.Hour, minute, v.Second, v.Millisecond));
    }

    public static PropertyRuleBuilder<TimeOnly> WithMinute(this PropertyRuleBuilder<TimeOnly> builder, int minute)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minute, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);
        return RuleFactory.Add(builder, "WITH_MINUTE", v => WithTime(v, v.Hour, minute, v.Second, v.Millisecond));
    }

    public static PropertyRuleBuilder<DateTime> WithSecond(this PropertyRuleBuilder<DateTime> builder, int second)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(second, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(second, 59);
        return RuleFactory.Add(builder, "WITH_SECOND", v => WithTime(v, v.Hour, v.Minute, second, v.Millisecond));
    }

    public static PropertyRuleBuilder<DateTimeOffset> WithSecond(this PropertyRuleBuilder<DateTimeOffset> builder, int second)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(second, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(second, 59);
        return RuleFactory.Add(builder, "WITH_SECOND", v => WithTime(v, v.Hour, v.Minute, second, v.Millisecond));
    }

    public static PropertyRuleBuilder<TimeOnly> WithSecond(this PropertyRuleBuilder<TimeOnly> builder, int second)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(second, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(second, 59);
        return RuleFactory.Add(builder, "WITH_SECOND", v => WithTime(v, v.Hour, v.Minute, second, v.Millisecond));
    }

    public static PropertyRuleBuilder<DateTime> WithMillisecond(this PropertyRuleBuilder<DateTime> builder, int millisecond)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(millisecond, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(millisecond, 999);
        return RuleFactory.Add(builder, "WITH_MILLISECOND", v => WithTime(v, v.Hour, v.Minute, v.Second, millisecond));
    }

    public static PropertyRuleBuilder<DateTimeOffset> WithMillisecond(this PropertyRuleBuilder<DateTimeOffset> builder, int millisecond)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(millisecond, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(millisecond, 999);
        return RuleFactory.Add(builder, "WITH_MILLISECOND", v => WithTime(v, v.Hour, v.Minute, v.Second, millisecond));
    }

    public static PropertyRuleBuilder<TimeOnly> WithMillisecond(this PropertyRuleBuilder<TimeOnly> builder, int millisecond)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(millisecond, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(millisecond, 999);
        return RuleFactory.Add(builder, "WITH_MILLISECOND", v => WithTime(v, v.Hour, v.Minute, v.Second, millisecond));
    }

    public static PropertyRuleBuilder<DateTime> SetTimeOfDay(this PropertyRuleBuilder<DateTime> builder, TimeOnly timeOfDay) =>
        RuleFactory.Add(builder, "SET_TIME_OF_DAY", v => v.Date.Add(timeOfDay.ToTimeSpan()));

    public static PropertyRuleBuilder<DateTimeOffset> SetTimeOfDay(this PropertyRuleBuilder<DateTimeOffset> builder, TimeOnly timeOfDay) =>
        RuleFactory.Add(builder, "SET_TIME_OF_DAY", v => new DateTimeOffset(v.Date, v.Offset).Add(timeOfDay.ToTimeSpan()));

    public static PropertyRuleBuilder<DateTime> SetDate(this PropertyRuleBuilder<DateTime> builder, DateOnly date) =>
        RuleFactory.Add(builder, "SET_DATE", v => date.ToDateTime(TimeOnly.FromTimeSpan(v.TimeOfDay), v.Kind));

    public static PropertyRuleBuilder<DateTimeOffset> SetDate(this PropertyRuleBuilder<DateTimeOffset> builder, DateOnly date) =>
        RuleFactory.Add(builder, "SET_DATE", v => new DateTimeOffset(date.Year, date.Month, date.Day, 0, 0, 0, v.Offset).Add(v.TimeOfDay));

    public static PropertyRuleBuilder<DateTime> NextDayOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek dayOfWeek) =>
        RuleFactory.Add(builder, "NEXT_DAY_OF_WEEK", v => v.AddDays(DaysUntil(v.DayOfWeek, dayOfWeek)));

    public static PropertyRuleBuilder<DateTime> PreviousDayOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek dayOfWeek) =>
        RuleFactory.Add(builder, "PREVIOUS_DAY_OF_WEEK", v => v.AddDays(-DaysSince(v.DayOfWeek, dayOfWeek, false)));

    public static PropertyRuleBuilder<DateTimeOffset> NextDayOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek dayOfWeek) =>
        RuleFactory.Add(builder, "NEXT_DAY_OF_WEEK", v => v.AddDays(DaysUntil(v.DayOfWeek, dayOfWeek)));

    public static PropertyRuleBuilder<DateTimeOffset> PreviousDayOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek dayOfWeek) =>
        RuleFactory.Add(builder, "PREVIOUS_DAY_OF_WEEK", v => v.AddDays(-DaysSince(v.DayOfWeek, dayOfWeek, false)));

    public static PropertyRuleBuilder<DateOnly> NextDayOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek dayOfWeek) =>
        RuleFactory.Add(builder, "NEXT_DAY_OF_WEEK", v => v.AddDays(DaysUntil(v.DayOfWeek, dayOfWeek)));

    public static PropertyRuleBuilder<DateOnly> PreviousDayOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek dayOfWeek) =>
        RuleFactory.Add(builder, "PREVIOUS_DAY_OF_WEEK", v => v.AddDays(-DaysSince(v.DayOfWeek, dayOfWeek, false)));

    public static PropertyRuleBuilder<DateTime> AddBusinessDays(this PropertyRuleBuilder<DateTime> builder, int count, IEnumerable<DateOnly>? holidays = null)
    {
        var holidaySet = holidays is null ? null : new HashSet<DateOnly>(holidays);
        return RuleFactory.Add(builder, "ADD_BUSINESS_DAYS", v => AddBusinessDaysCore(v, count, holidaySet));
    }

    public static PropertyRuleBuilder<DateTime> NextBusinessDay(this PropertyRuleBuilder<DateTime> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddBusinessDays(1, holidays);

    public static PropertyRuleBuilder<DateTime> PreviousBusinessDay(this PropertyRuleBuilder<DateTime> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddBusinessDays(-1, holidays);

    public static PropertyRuleBuilder<DateTimeOffset> AddBusinessDays(this PropertyRuleBuilder<DateTimeOffset> builder, int count, IEnumerable<DateOnly>? holidays = null)
    {
        var holidaySet = holidays is null ? null : new HashSet<DateOnly>(holidays);
        return RuleFactory.Add(builder, "ADD_BUSINESS_DAYS", v => AddBusinessDaysCore(v, count, holidaySet));
    }

    public static PropertyRuleBuilder<DateTimeOffset> NextBusinessDay(this PropertyRuleBuilder<DateTimeOffset> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddBusinessDays(1, holidays);

    public static PropertyRuleBuilder<DateTimeOffset> PreviousBusinessDay(this PropertyRuleBuilder<DateTimeOffset> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddBusinessDays(-1, holidays);

    public static PropertyRuleBuilder<DateOnly> AddBusinessDays(this PropertyRuleBuilder<DateOnly> builder, int count, IEnumerable<DateOnly>? holidays = null)
    {
        var holidaySet = holidays is null ? null : new HashSet<DateOnly>(holidays);
        return RuleFactory.Add(builder, "ADD_BUSINESS_DAYS", v => AddBusinessDaysCore(v, count, holidaySet));
    }

    public static PropertyRuleBuilder<DateOnly> NextBusinessDay(this PropertyRuleBuilder<DateOnly> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddBusinessDays(1, holidays);

    public static PropertyRuleBuilder<DateOnly> PreviousBusinessDay(this PropertyRuleBuilder<DateOnly> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddBusinessDays(-1, holidays);

    public static PropertyRuleBuilder<DateTime> ToUniversalTime(this PropertyRuleBuilder<DateTime> builder) =>
        RuleFactory.Add(builder, "TO_UNIVERSAL_TIME", v => v.ToUniversalTime());

    public static PropertyRuleBuilder<DateTimeOffset> ToUniversalTime(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        RuleFactory.Add(builder, "TO_UNIVERSAL_TIME", v => v.ToUniversalTime());

    public static PropertyRuleBuilder<DateTime> SpecifyKind(this PropertyRuleBuilder<DateTime> builder, DateTimeKind kind) =>
        RuleFactory.Add(builder, "SPECIFY_KIND", v => DateTime.SpecifyKind(v, kind));

    public static PropertyRuleBuilder<DateTimeOffset> ToOffset(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan offset) =>
        RuleFactory.Add(builder, "TO_OFFSET", v => v.ToOffset(offset));

    public static PropertyRuleBuilder<DateTimeOffset> ConvertToTimeZone(this PropertyRuleBuilder<DateTimeOffset> builder, TimeZoneInfo timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);
        return RuleFactory.Add(builder, "CONVERT_TO_TIME_ZONE", v => TimeZoneInfo.ConvertTime(v, timeZone));
    }

    public static PropertyRuleBuilder<DateTime> ConvertToTimeZone(this PropertyRuleBuilder<DateTime> builder, TimeZoneInfo timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);
        return RuleFactory.Add(builder, "CONVERT_TO_TIME_ZONE", v => TimeZoneInfo.ConvertTime(v, timeZone));
    }

    public static PropertyRuleBuilder<DateTime> DefaultIfMinValue(this PropertyRuleBuilder<DateTime> builder, DateTime defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MIN_VALUE", v => v == DateTime.MinValue ? defaultValue : v);

    public static PropertyRuleBuilder<DateTime> DefaultIfMaxValue(this PropertyRuleBuilder<DateTime> builder, DateTime defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MAX_VALUE", v => v == DateTime.MaxValue ? defaultValue : v);

    public static PropertyRuleBuilder<DateTimeOffset> DefaultIfMinValue(this PropertyRuleBuilder<DateTimeOffset> builder, DateTimeOffset defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MIN_VALUE", v => v == DateTimeOffset.MinValue ? defaultValue : v);

    public static PropertyRuleBuilder<DateTimeOffset> DefaultIfMaxValue(this PropertyRuleBuilder<DateTimeOffset> builder, DateTimeOffset defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MAX_VALUE", v => v == DateTimeOffset.MaxValue ? defaultValue : v);

    public static PropertyRuleBuilder<DateOnly> DefaultIfMinValue(this PropertyRuleBuilder<DateOnly> builder, DateOnly defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MIN_VALUE", v => v == DateOnly.MinValue ? defaultValue : v);

    public static PropertyRuleBuilder<DateOnly> DefaultIfMaxValue(this PropertyRuleBuilder<DateOnly> builder, DateOnly defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MAX_VALUE", v => v == DateOnly.MaxValue ? defaultValue : v);

    public static PropertyRuleBuilder<TimeOnly> DefaultIfMinValue(this PropertyRuleBuilder<TimeOnly> builder, TimeOnly defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MIN_VALUE", v => v == TimeOnly.MinValue ? defaultValue : v);

    public static PropertyRuleBuilder<TimeOnly> DefaultIfMaxValue(this PropertyRuleBuilder<TimeOnly> builder, TimeOnly defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MAX_VALUE", v => v == TimeOnly.MaxValue ? defaultValue : v);

    public static PropertyRuleBuilder<TimeSpan> DefaultIfMinValue(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MIN_VALUE", v => v == TimeSpan.MinValue ? defaultValue : v);

    public static PropertyRuleBuilder<TimeSpan> DefaultIfMaxValue(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan defaultValue) =>
        RuleFactory.Add(builder, "DEFAULT_IF_MAX_VALUE", v => v == TimeSpan.MaxValue ? defaultValue : v);

    private static long RequirePositive(TimeSpan interval) =>
        interval > TimeSpan.Zero ? interval.Ticks : throw new ArgumentOutOfRangeException(nameof(interval), "Interval must be a positive duration.");

    private static long FloorTicks(long ticks, long unit) => ticks - (ticks % unit);

    private static long CeilingTicks(long ticks, long unit)
    {
        var remainder = ticks % unit;
        return remainder == 0 ? ticks : ticks - remainder + unit;
    }

    private static long RoundTicks(long ticks, long unit)
    {
        var remainder = ticks % unit;
        return remainder * 2 >= unit ? ticks - remainder + unit : ticks - remainder;
    }

    private static long WrapTicks(long ticks) => ((ticks % TimeSpan.TicksPerDay) + TimeSpan.TicksPerDay) % TimeSpan.TicksPerDay;

    private static int QuarterStartMonth(int month) => ((month - 1) / 3 * 3) + 1;

    private static int DaysUntil(DayOfWeek from, DayOfWeek to)
    {
        var diff = ((int)to - (int)from + 7) % 7;
        return diff == 0 ? 7 : diff;
    }

    private static int DaysSince(DayOfWeek from, DayOfWeek to, bool includeSameDay)
    {
        var diff = ((int)from - (int)to + 7) % 7;
        return diff == 0 && !includeSameDay ? 7 : diff;
    }

    private static DateTime WithDate(DateTime value, int year, int month, int day) =>
        new DateTime(year, month, day, 0, 0, 0, value.Kind).Add(value.TimeOfDay);

    private static DateTimeOffset WithDate(DateTimeOffset value, int year, int month, int day) =>
        new DateTimeOffset(year, month, day, 0, 0, 0, value.Offset).Add(value.TimeOfDay);

    private static DateTime WithTime(DateTime value, int hour, int minute, int second, int millisecond) =>
        value.Date.Add(new TimeSpan(0, hour, minute, second, millisecond) + TimeSpan.FromTicks(value.Ticks % TimeSpan.TicksPerMillisecond));

    private static DateTimeOffset WithTime(DateTimeOffset value, int hour, int minute, int second, int millisecond) =>
        new DateTimeOffset(value.Year, value.Month, value.Day, 0, 0, 0, value.Offset)
            .Add(new TimeSpan(0, hour, minute, second, millisecond) + TimeSpan.FromTicks(value.Ticks % TimeSpan.TicksPerMillisecond));

    private static TimeOnly WithTime(TimeOnly value, int hour, int minute, int second, int millisecond) =>
        new(new TimeSpan(0, hour, minute, second, millisecond).Ticks + (value.Ticks % TimeSpan.TicksPerMillisecond));

    private static DateTime AddBusinessDaysCore(DateTime value, int count, HashSet<DateOnly>? holidays)
    {
        var step = Math.Sign(count);
        for (var remaining = Math.Abs(count); remaining > 0;)
        {
            value = value.AddDays(step);
            if (IsBusinessDay(DateOnly.FromDateTime(value), holidays)) remaining--;
        }
        return value;
    }

    private static DateTimeOffset AddBusinessDaysCore(DateTimeOffset value, int count, HashSet<DateOnly>? holidays)
    {
        var step = Math.Sign(count);
        for (var remaining = Math.Abs(count); remaining > 0;)
        {
            value = value.AddDays(step);
            if (IsBusinessDay(DateOnly.FromDateTime(value.DateTime), holidays)) remaining--;
        }
        return value;
    }

    private static DateOnly AddBusinessDaysCore(DateOnly value, int count, HashSet<DateOnly>? holidays)
    {
        var step = Math.Sign(count);
        for (var remaining = Math.Abs(count); remaining > 0;)
        {
            value = value.AddDays(step);
            if (IsBusinessDay(value, holidays)) remaining--;
        }
        return value;
    }

    private static bool IsBusinessDay(DateOnly date, HashSet<DateOnly>? holidays) =>
        date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && (holidays is null || !holidays.Contains(date));
}
