namespace Izi.FluentData.Transformer.Rules.Extensions;

/// <summary>Builder extensions for the date and time rules.</summary>
public static class DateTimeRuleExtensions
{
    /// <summary>Adds years.</summary>
    public static PropertyRuleBuilder<DateTime> AddYears(this PropertyRuleBuilder<DateTime> builder, int years) =>
        builder.AddRule(DateTimeRules.AddYears(years));

    /// <summary>Adds months.</summary>
    public static PropertyRuleBuilder<DateTime> AddMonths(this PropertyRuleBuilder<DateTime> builder, int months) =>
        builder.AddRule(DateTimeRules.AddMonths(months));

    /// <summary>Adds years.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddYears(this PropertyRuleBuilder<DateTimeOffset> builder, int years) =>
        builder.AddRule(DateTimeOffsetRules.AddYears(years));

    /// <summary>Adds months.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddMonths(this PropertyRuleBuilder<DateTimeOffset> builder, int months) =>
        builder.AddRule(DateTimeOffsetRules.AddMonths(months));

    /// <summary>Adds years.</summary>
    public static PropertyRuleBuilder<DateOnly> AddYears(this PropertyRuleBuilder<DateOnly> builder, int years) =>
        builder.AddRule(DateOnlyRules.AddYears(years));

    /// <summary>Adds months.</summary>
    public static PropertyRuleBuilder<DateOnly> AddMonths(this PropertyRuleBuilder<DateOnly> builder, int months) =>
        builder.AddRule(DateOnlyRules.AddMonths(months));

    /// <summary>Adds days.</summary>
    public static PropertyRuleBuilder<DateTime> AddDays(this PropertyRuleBuilder<DateTime> builder, double days) =>
        builder.AddRule(DateTimeRules.AddDays(days));

    /// <summary>Adds days.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddDays(this PropertyRuleBuilder<DateTimeOffset> builder, double days) =>
        builder.AddRule(DateTimeOffsetRules.AddDays(days));

    /// <summary>Adds days.</summary>
    public static PropertyRuleBuilder<DateOnly> AddDays(this PropertyRuleBuilder<DateOnly> builder, int days) =>
        builder.AddRule(DateOnlyRules.AddDays(days));

    /// <summary>Adds days.</summary>
    public static PropertyRuleBuilder<TimeSpan> AddDays(this PropertyRuleBuilder<TimeSpan> builder, double days) =>
        builder.AddRule(TimeSpanRules.AddDays(days));

    /// <summary>Adds hours.</summary>
    public static PropertyRuleBuilder<DateTime> AddHours(this PropertyRuleBuilder<DateTime> builder, double hours) =>
        builder.AddRule(DateTimeRules.AddHours(hours));

    /// <summary>Adds hours.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddHours(this PropertyRuleBuilder<DateTimeOffset> builder, double hours) =>
        builder.AddRule(DateTimeOffsetRules.AddHours(hours));

    /// <summary>Adds hours.</summary>
    public static PropertyRuleBuilder<TimeOnly> AddHours(this PropertyRuleBuilder<TimeOnly> builder, double hours) =>
        builder.AddRule(TimeOnlyRules.AddHours(hours));

    /// <summary>Adds hours.</summary>
    public static PropertyRuleBuilder<TimeSpan> AddHours(this PropertyRuleBuilder<TimeSpan> builder, double hours) =>
        builder.AddRule(TimeSpanRules.AddHours(hours));

    /// <summary>Adds minutes.</summary>
    public static PropertyRuleBuilder<DateTime> AddMinutes(this PropertyRuleBuilder<DateTime> builder, double minutes) =>
        builder.AddRule(DateTimeRules.AddMinutes(minutes));

    /// <summary>Adds minutes.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddMinutes(this PropertyRuleBuilder<DateTimeOffset> builder, double minutes) =>
        builder.AddRule(DateTimeOffsetRules.AddMinutes(minutes));

    /// <summary>Adds minutes.</summary>
    public static PropertyRuleBuilder<TimeOnly> AddMinutes(this PropertyRuleBuilder<TimeOnly> builder, double minutes) =>
        builder.AddRule(TimeOnlyRules.AddMinutes(minutes));

    /// <summary>Adds minutes.</summary>
    public static PropertyRuleBuilder<TimeSpan> AddMinutes(this PropertyRuleBuilder<TimeSpan> builder, double minutes) =>
        builder.AddRule(TimeSpanRules.AddMinutes(minutes));

    /// <summary>Adds seconds.</summary>
    public static PropertyRuleBuilder<DateTime> AddSeconds(this PropertyRuleBuilder<DateTime> builder, double seconds) =>
        builder.AddRule(DateTimeRules.AddSeconds(seconds));

    /// <summary>Adds seconds.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddSeconds(this PropertyRuleBuilder<DateTimeOffset> builder, double seconds) =>
        builder.AddRule(DateTimeOffsetRules.AddSeconds(seconds));

    /// <summary>Adds seconds.</summary>
    public static PropertyRuleBuilder<TimeOnly> AddSeconds(this PropertyRuleBuilder<TimeOnly> builder, double seconds) =>
        builder.AddRule(TimeOnlyRules.AddSeconds(seconds));

    /// <summary>Adds seconds.</summary>
    public static PropertyRuleBuilder<TimeSpan> AddSeconds(this PropertyRuleBuilder<TimeSpan> builder, double seconds) =>
        builder.AddRule(TimeSpanRules.AddSeconds(seconds));

    /// <summary>Adds milliseconds.</summary>
    public static PropertyRuleBuilder<DateTime> AddMilliseconds(this PropertyRuleBuilder<DateTime> builder, double milliseconds) =>
        builder.AddRule(DateTimeRules.AddMilliseconds(milliseconds));

    /// <summary>Adds milliseconds.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddMilliseconds(this PropertyRuleBuilder<DateTimeOffset> builder, double milliseconds) =>
        builder.AddRule(DateTimeOffsetRules.AddMilliseconds(milliseconds));

    /// <summary>Adds milliseconds.</summary>
    public static PropertyRuleBuilder<TimeOnly> AddMilliseconds(this PropertyRuleBuilder<TimeOnly> builder, double milliseconds) =>
        builder.AddRule(TimeOnlyRules.AddMilliseconds(milliseconds));

    /// <summary>Adds milliseconds.</summary>
    public static PropertyRuleBuilder<TimeSpan> AddMilliseconds(this PropertyRuleBuilder<TimeSpan> builder, double milliseconds) =>
        builder.AddRule(TimeSpanRules.AddMilliseconds(milliseconds));

    /// <summary>Adds the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<DateTime> Add(this PropertyRuleBuilder<DateTime> builder, TimeSpan value) =>
        builder.AddRule(DateTimeRules.Add(value));

    /// <summary>Adds the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> Add(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan value) =>
        builder.AddRule(DateTimeOffsetRules.Add(value));

    /// <summary>Adds the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<TimeOnly> Add(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan value) =>
        builder.AddRule(TimeOnlyRules.Add(value));

    /// <summary>Adds the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<TimeSpan> Add(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan value) =>
        builder.AddRule(TimeSpanRules.Add(value));

    /// <summary>Subtracts the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<DateTime> Subtract(this PropertyRuleBuilder<DateTime> builder, TimeSpan value) =>
        builder.AddRule(DateTimeRules.Subtract(value));

    /// <summary>Subtracts the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> Subtract(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan value) =>
        builder.AddRule(DateTimeOffsetRules.Subtract(value));

    /// <summary>Subtracts the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<TimeSpan> Subtract(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan value) =>
        builder.AddRule(TimeSpanRules.Subtract(value));

    /// <summary>Subtracts the <paramref name="value"/> time span.</summary>
    public static PropertyRuleBuilder<TimeOnly> Subtract(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan value) =>
        builder.AddRule(TimeOnlyRules.Subtract(value));

    /// <summary>Negates the value.</summary>
    public static PropertyRuleBuilder<TimeSpan> Negate(this PropertyRuleBuilder<TimeSpan> builder) =>
        builder.AddRule(TimeSpanRules.Negate());

    /// <summary>Returns the absolute duration.</summary>
    public static PropertyRuleBuilder<TimeSpan> Duration(this PropertyRuleBuilder<TimeSpan> builder) =>
        builder.AddRule(TimeSpanRules.Duration());

    /// <summary>Moves to midnight.</summary>
    public static PropertyRuleBuilder<DateTime> StartOfDay(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfDay());

    /// <summary>Moves to midnight.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> StartOfDay(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfDay());

    /// <summary>Moves to the last tick of the day.</summary>
    public static PropertyRuleBuilder<DateTime> EndOfDay(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfDay());

    /// <summary>Moves to the last tick of the day.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> EndOfDay(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfDay());

    /// <summary>Moves to the start of the week that begins on <paramref name="firstDayOfWeek"/>.</summary>
    public static PropertyRuleBuilder<DateTime> StartOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeRules.StartOfWeek(firstDayOfWeek));

    /// <summary>Moves to the start of the week that begins on <paramref name="firstDayOfWeek"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> StartOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.StartOfWeek(firstDayOfWeek));

    /// <summary>Moves to the start of the week that begins on <paramref name="firstDayOfWeek"/>.</summary>
    public static PropertyRuleBuilder<DateOnly> StartOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateOnlyRules.StartOfWeek(firstDayOfWeek));

    /// <summary>Moves to the end of the week that starts on <paramref name="firstDayOfWeek"/>.</summary>
    public static PropertyRuleBuilder<DateTime> EndOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeRules.EndOfWeek(firstDayOfWeek));

    /// <summary>Moves to the end of the week that starts on <paramref name="firstDayOfWeek"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> EndOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.EndOfWeek(firstDayOfWeek));

    /// <summary>Moves to the end of the week that starts on <paramref name="firstDayOfWeek"/>.</summary>
    public static PropertyRuleBuilder<DateOnly> EndOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateOnlyRules.EndOfWeek(firstDayOfWeek));

    /// <summary>Moves to the first day of the month at midnight.</summary>
    public static PropertyRuleBuilder<DateTime> StartOfMonth(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfMonth());

    /// <summary>Moves to the first day of the month at midnight.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> StartOfMonth(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfMonth());

    /// <summary>Moves to the first day of the month at midnight.</summary>
    public static PropertyRuleBuilder<DateOnly> StartOfMonth(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.StartOfMonth());

    /// <summary>Moves to the end of the month.</summary>
    public static PropertyRuleBuilder<DateTime> EndOfMonth(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfMonth());

    /// <summary>Moves to the end of the month.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> EndOfMonth(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfMonth());

    /// <summary>Moves to the end of the month.</summary>
    public static PropertyRuleBuilder<DateOnly> EndOfMonth(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.EndOfMonth());

    /// <summary>Moves to the first day of the quarter at midnight.</summary>
    public static PropertyRuleBuilder<DateTime> StartOfQuarter(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfQuarter());

    /// <summary>Moves to the first day of the quarter at midnight.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> StartOfQuarter(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfQuarter());

    /// <summary>Moves to the first day of the quarter at midnight.</summary>
    public static PropertyRuleBuilder<DateOnly> StartOfQuarter(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.StartOfQuarter());

    /// <summary>Moves to the end of the quarter.</summary>
    public static PropertyRuleBuilder<DateTime> EndOfQuarter(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfQuarter());

    /// <summary>Moves to the end of the quarter.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> EndOfQuarter(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfQuarter());

    /// <summary>Moves to the end of the quarter.</summary>
    public static PropertyRuleBuilder<DateOnly> EndOfQuarter(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.EndOfQuarter());

    /// <summary>Moves to January 1st at midnight.</summary>
    public static PropertyRuleBuilder<DateTime> StartOfYear(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfYear());

    /// <summary>Moves to January 1st at midnight.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> StartOfYear(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfYear());

    /// <summary>Moves to January 1st at midnight.</summary>
    public static PropertyRuleBuilder<DateOnly> StartOfYear(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.StartOfYear());

    /// <summary>Moves to the end of the year.</summary>
    public static PropertyRuleBuilder<DateTime> EndOfYear(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfYear());

    /// <summary>Moves to the end of the year.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> EndOfYear(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfYear());

    /// <summary>Moves to the end of the year.</summary>
    public static PropertyRuleBuilder<DateOnly> EndOfYear(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.EndOfYear());

    /// <summary>Rounds to the nearest multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<DateTime> RoundTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeRules.RoundTo(interval));

    /// <summary>Rounds to the nearest multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> RoundTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeOffsetRules.RoundTo(interval));

    /// <summary>Rounds to the nearest multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<TimeOnly> RoundTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval) =>
        builder.AddRule(TimeOnlyRules.RoundTo(interval));

    /// <summary>Rounds to the nearest multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<TimeSpan> RoundTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval) =>
        builder.AddRule(TimeSpanRules.RoundTo(interval));

    /// <summary>Rounds down to a multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<DateTime> TruncateTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeRules.TruncateTo(interval));

    /// <summary>Rounds down to a multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> TruncateTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeOffsetRules.TruncateTo(interval));

    /// <summary>Rounds down to a multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<TimeOnly> TruncateTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval) =>
        builder.AddRule(TimeOnlyRules.TruncateTo(interval));

    /// <summary>Rounds down to a multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<TimeSpan> TruncateTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval) =>
        builder.AddRule(TimeSpanRules.TruncateTo(interval));

    /// <summary>Rounds up to the next multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<DateTime> CeilingTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeRules.CeilingTo(interval));

    /// <summary>Rounds up to the next multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> CeilingTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeOffsetRules.CeilingTo(interval));

    /// <summary>Rounds up to the next multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<TimeOnly> CeilingTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval) =>
        builder.AddRule(TimeOnlyRules.CeilingTo(interval));

    /// <summary>Rounds up to the next multiple of <paramref name="interval"/>.</summary>
    public static PropertyRuleBuilder<TimeSpan> CeilingTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval) =>
        builder.AddRule(TimeSpanRules.CeilingTo(interval));

    /// <summary>Sets the year.</summary>
    public static PropertyRuleBuilder<DateTime> WithYear(this PropertyRuleBuilder<DateTime> builder, int year) =>
        builder.AddRule(DateTimeRules.WithYear(year));

    /// <summary>Sets the year.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> WithYear(this PropertyRuleBuilder<DateTimeOffset> builder, int year) =>
        builder.AddRule(DateTimeOffsetRules.WithYear(year));

    /// <summary>Sets the year.</summary>
    public static PropertyRuleBuilder<DateOnly> WithYear(this PropertyRuleBuilder<DateOnly> builder, int year) =>
        builder.AddRule(DateOnlyRules.WithYear(year));

    /// <summary>Sets the month.</summary>
    public static PropertyRuleBuilder<DateTime> WithMonth(this PropertyRuleBuilder<DateTime> builder, int month) =>
        builder.AddRule(DateTimeRules.WithMonth(month));

    /// <summary>Sets the month.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> WithMonth(this PropertyRuleBuilder<DateTimeOffset> builder, int month) =>
        builder.AddRule(DateTimeOffsetRules.WithMonth(month));

    /// <summary>Sets the month.</summary>
    public static PropertyRuleBuilder<DateOnly> WithMonth(this PropertyRuleBuilder<DateOnly> builder, int month) =>
        builder.AddRule(DateOnlyRules.WithMonth(month));

    /// <summary>Sets the day.</summary>
    public static PropertyRuleBuilder<DateTime> WithDay(this PropertyRuleBuilder<DateTime> builder, int day) =>
        builder.AddRule(DateTimeRules.WithDay(day));

    /// <summary>Sets the day.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> WithDay(this PropertyRuleBuilder<DateTimeOffset> builder, int day) =>
        builder.AddRule(DateTimeOffsetRules.WithDay(day));

    /// <summary>Sets the day.</summary>
    public static PropertyRuleBuilder<DateOnly> WithDay(this PropertyRuleBuilder<DateOnly> builder, int day) =>
        builder.AddRule(DateOnlyRules.WithDay(day));

    /// <summary>Sets the hour.</summary>
    public static PropertyRuleBuilder<DateTime> WithHour(this PropertyRuleBuilder<DateTime> builder, int hour) =>
        builder.AddRule(DateTimeRules.WithHour(hour));

    /// <summary>Sets the hour.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> WithHour(this PropertyRuleBuilder<DateTimeOffset> builder, int hour) =>
        builder.AddRule(DateTimeOffsetRules.WithHour(hour));

    /// <summary>Sets the hour.</summary>
    public static PropertyRuleBuilder<TimeOnly> WithHour(this PropertyRuleBuilder<TimeOnly> builder, int hour) =>
        builder.AddRule(TimeOnlyRules.WithHour(hour));

    /// <summary>Sets the minute.</summary>
    public static PropertyRuleBuilder<DateTime> WithMinute(this PropertyRuleBuilder<DateTime> builder, int minute) =>
        builder.AddRule(DateTimeRules.WithMinute(minute));

    /// <summary>Sets the minute.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> WithMinute(this PropertyRuleBuilder<DateTimeOffset> builder, int minute) =>
        builder.AddRule(DateTimeOffsetRules.WithMinute(minute));

    /// <summary>Sets the minute.</summary>
    public static PropertyRuleBuilder<TimeOnly> WithMinute(this PropertyRuleBuilder<TimeOnly> builder, int minute) =>
        builder.AddRule(TimeOnlyRules.WithMinute(minute));

    /// <summary>Sets the second.</summary>
    public static PropertyRuleBuilder<DateTime> WithSecond(this PropertyRuleBuilder<DateTime> builder, int second) =>
        builder.AddRule(DateTimeRules.WithSecond(second));

    /// <summary>Sets the second.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> WithSecond(this PropertyRuleBuilder<DateTimeOffset> builder, int second) =>
        builder.AddRule(DateTimeOffsetRules.WithSecond(second));

    /// <summary>Sets the second.</summary>
    public static PropertyRuleBuilder<TimeOnly> WithSecond(this PropertyRuleBuilder<TimeOnly> builder, int second) =>
        builder.AddRule(TimeOnlyRules.WithSecond(second));

    /// <summary>Sets the millisecond.</summary>
    public static PropertyRuleBuilder<DateTime> WithMillisecond(this PropertyRuleBuilder<DateTime> builder, int millisecond) =>
        builder.AddRule(DateTimeRules.WithMillisecond(millisecond));

    /// <summary>Sets the millisecond.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> WithMillisecond(this PropertyRuleBuilder<DateTimeOffset> builder, int millisecond) =>
        builder.AddRule(DateTimeOffsetRules.WithMillisecond(millisecond));

    /// <summary>Sets the millisecond.</summary>
    public static PropertyRuleBuilder<TimeOnly> WithMillisecond(this PropertyRuleBuilder<TimeOnly> builder, int millisecond) =>
        builder.AddRule(TimeOnlyRules.WithMillisecond(millisecond));

    /// <summary>Replaces the time and keeps the date.</summary>
    public static PropertyRuleBuilder<DateTime> SetTimeOfDay(this PropertyRuleBuilder<DateTime> builder, TimeOnly timeOfDay) =>
        builder.AddRule(DateTimeRules.SetTimeOfDay(timeOfDay));

    /// <summary>Replaces the time and keeps the date.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> SetTimeOfDay(this PropertyRuleBuilder<DateTimeOffset> builder, TimeOnly timeOfDay) =>
        builder.AddRule(DateTimeOffsetRules.SetTimeOfDay(timeOfDay));

    /// <summary>Replaces the date and keeps the time.</summary>
    public static PropertyRuleBuilder<DateTime> SetDate(this PropertyRuleBuilder<DateTime> builder, DateOnly date) =>
        builder.AddRule(DateTimeRules.SetDate(date));

    /// <summary>Replaces the date and keeps the time.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> SetDate(this PropertyRuleBuilder<DateTimeOffset> builder, DateOnly date) =>
        builder.AddRule(DateTimeOffsetRules.SetDate(date));

    /// <summary>Moves to the next <paramref name="dayOfWeek"/>, always forward.</summary>
    public static PropertyRuleBuilder<DateTime> NextDayOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeRules.NextDayOfWeek(dayOfWeek));

    /// <summary>Moves to the previous <paramref name="dayOfWeek"/>, always backward.</summary>
    public static PropertyRuleBuilder<DateTime> PreviousDayOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeRules.PreviousDayOfWeek(dayOfWeek));

    /// <summary>Adds <paramref name="count"/> business days (Monday to Friday), skipping <paramref name="holidays"/>. Negative values go back.</summary>
    public static PropertyRuleBuilder<DateTime> AddBusinessDays(this PropertyRuleBuilder<DateTime> builder, int count, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeRules.AddBusinessDays(count, holidays));

    /// <summary>Moves to the next business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static PropertyRuleBuilder<DateTime> NextBusinessDay(this PropertyRuleBuilder<DateTime> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeRules.NextBusinessDay(holidays));

    /// <summary>Moves to the previous business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static PropertyRuleBuilder<DateTime> PreviousBusinessDay(this PropertyRuleBuilder<DateTime> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeRules.PreviousBusinessDay(holidays));

    /// <summary>Moves to the next <paramref name="dayOfWeek"/>, always forward.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> NextDayOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.NextDayOfWeek(dayOfWeek));

    /// <summary>Moves to the previous <paramref name="dayOfWeek"/>, always backward.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> PreviousDayOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.PreviousDayOfWeek(dayOfWeek));

    /// <summary>Adds <paramref name="count"/> business days (Monday to Friday), skipping <paramref name="holidays"/>. Negative values go back.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> AddBusinessDays(this PropertyRuleBuilder<DateTimeOffset> builder, int count, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeOffsetRules.AddBusinessDays(count, holidays));

    /// <summary>Moves to the next business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> NextBusinessDay(this PropertyRuleBuilder<DateTimeOffset> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeOffsetRules.NextBusinessDay(holidays));

    /// <summary>Moves to the previous business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> PreviousBusinessDay(this PropertyRuleBuilder<DateTimeOffset> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeOffsetRules.PreviousBusinessDay(holidays));

    /// <summary>Moves to the next <paramref name="dayOfWeek"/>, always forward.</summary>
    public static PropertyRuleBuilder<DateOnly> NextDayOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateOnlyRules.NextDayOfWeek(dayOfWeek));

    /// <summary>Moves to the previous <paramref name="dayOfWeek"/>, always backward.</summary>
    public static PropertyRuleBuilder<DateOnly> PreviousDayOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateOnlyRules.PreviousDayOfWeek(dayOfWeek));

    /// <summary>Adds <paramref name="count"/> business days (Monday to Friday), skipping <paramref name="holidays"/>. Negative values go back.</summary>
    public static PropertyRuleBuilder<DateOnly> AddBusinessDays(this PropertyRuleBuilder<DateOnly> builder, int count, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateOnlyRules.AddBusinessDays(count, holidays));

    /// <summary>Moves to the next business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static PropertyRuleBuilder<DateOnly> NextBusinessDay(this PropertyRuleBuilder<DateOnly> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateOnlyRules.NextBusinessDay(holidays));

    /// <summary>Moves to the previous business day (Monday to Friday), skipping <paramref name="holidays"/>.</summary>
    public static PropertyRuleBuilder<DateOnly> PreviousBusinessDay(this PropertyRuleBuilder<DateOnly> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateOnlyRules.PreviousBusinessDay(holidays));

    /// <summary>Converts to UTC.</summary>
    public static PropertyRuleBuilder<DateTime> ToUniversalTime(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.ToUniversalTime());

    /// <summary>Converts to UTC.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> ToUniversalTime(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.ToUniversalTime());

    /// <summary>Sets the <see cref="DateTimeKind"/> without converting the value.</summary>
    public static PropertyRuleBuilder<DateTime> SpecifyKind(this PropertyRuleBuilder<DateTime> builder, DateTimeKind kind) =>
        builder.AddRule(DateTimeRules.SpecifyKind(kind));

    /// <summary>Converts to <paramref name="offset"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> ToOffset(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan offset) =>
        builder.AddRule(DateTimeOffsetRules.ToOffset(offset));

    /// <summary>Converts the value to <paramref name="timeZone"/>.</summary>
    public static PropertyRuleBuilder<DateTime> ConvertToTimeZone(this PropertyRuleBuilder<DateTime> builder, TimeZoneInfo timeZone) =>
        builder.AddRule(DateTimeRules.ConvertToTimeZone(timeZone));

    /// <summary>Converts the value to <paramref name="timeZone"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> ConvertToTimeZone(this PropertyRuleBuilder<DateTimeOffset> builder, TimeZoneInfo timeZone) =>
        builder.AddRule(DateTimeOffsetRules.ConvertToTimeZone(timeZone));

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<DateTime> DefaultIfMinValue(this PropertyRuleBuilder<DateTime> builder, DateTime defaultValue) =>
        builder.AddRule(DateTimeRules.DefaultIfMinValue(defaultValue));

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<DateTime> DefaultIfMaxValue(this PropertyRuleBuilder<DateTime> builder, DateTime defaultValue) =>
        builder.AddRule(DateTimeRules.DefaultIfMaxValue(defaultValue));

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> DefaultIfMinValue(this PropertyRuleBuilder<DateTimeOffset> builder, DateTimeOffset defaultValue) =>
        builder.AddRule(DateTimeOffsetRules.DefaultIfMinValue(defaultValue));

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<DateTimeOffset> DefaultIfMaxValue(this PropertyRuleBuilder<DateTimeOffset> builder, DateTimeOffset defaultValue) =>
        builder.AddRule(DateTimeOffsetRules.DefaultIfMaxValue(defaultValue));

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<DateOnly> DefaultIfMinValue(this PropertyRuleBuilder<DateOnly> builder, DateOnly defaultValue) =>
        builder.AddRule(DateOnlyRules.DefaultIfMinValue(defaultValue));

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<DateOnly> DefaultIfMaxValue(this PropertyRuleBuilder<DateOnly> builder, DateOnly defaultValue) =>
        builder.AddRule(DateOnlyRules.DefaultIfMaxValue(defaultValue));

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<TimeOnly> DefaultIfMinValue(this PropertyRuleBuilder<TimeOnly> builder, TimeOnly defaultValue) =>
        builder.AddRule(TimeOnlyRules.DefaultIfMinValue(defaultValue));

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<TimeOnly> DefaultIfMaxValue(this PropertyRuleBuilder<TimeOnly> builder, TimeOnly defaultValue) =>
        builder.AddRule(TimeOnlyRules.DefaultIfMaxValue(defaultValue));

    /// <summary>Replaces the type's MinValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<TimeSpan> DefaultIfMinValue(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan defaultValue) =>
        builder.AddRule(TimeSpanRules.DefaultIfMinValue(defaultValue));

    /// <summary>Replaces the type's MaxValue with <paramref name="defaultValue"/>.</summary>
    public static PropertyRuleBuilder<TimeSpan> DefaultIfMaxValue(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan defaultValue) =>
        builder.AddRule(TimeSpanRules.DefaultIfMaxValue(defaultValue));
}
