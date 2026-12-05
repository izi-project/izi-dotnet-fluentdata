namespace Izi.FluentData.Transformer.Rules.Extensions;

public static class DateTimeRuleExtensions
{
    public static PropertyRuleBuilder<DateTime> AddYears(this PropertyRuleBuilder<DateTime> builder, int years) =>
        builder.AddRule(DateTimeRules.AddYears(years));

    public static PropertyRuleBuilder<DateTime> AddMonths(this PropertyRuleBuilder<DateTime> builder, int months) =>
        builder.AddRule(DateTimeRules.AddMonths(months));

    public static PropertyRuleBuilder<DateTimeOffset> AddYears(this PropertyRuleBuilder<DateTimeOffset> builder, int years) =>
        builder.AddRule(DateTimeOffsetRules.AddYears(years));

    public static PropertyRuleBuilder<DateTimeOffset> AddMonths(this PropertyRuleBuilder<DateTimeOffset> builder, int months) =>
        builder.AddRule(DateTimeOffsetRules.AddMonths(months));

    public static PropertyRuleBuilder<DateOnly> AddYears(this PropertyRuleBuilder<DateOnly> builder, int years) =>
        builder.AddRule(DateOnlyRules.AddYears(years));

    public static PropertyRuleBuilder<DateOnly> AddMonths(this PropertyRuleBuilder<DateOnly> builder, int months) =>
        builder.AddRule(DateOnlyRules.AddMonths(months));

    public static PropertyRuleBuilder<DateTime> AddDays(this PropertyRuleBuilder<DateTime> builder, double days) =>
        builder.AddRule(DateTimeRules.AddDays(days));

    public static PropertyRuleBuilder<DateTimeOffset> AddDays(this PropertyRuleBuilder<DateTimeOffset> builder, double days) =>
        builder.AddRule(DateTimeOffsetRules.AddDays(days));

    public static PropertyRuleBuilder<DateOnly> AddDays(this PropertyRuleBuilder<DateOnly> builder, int days) =>
        builder.AddRule(DateOnlyRules.AddDays(days));

    public static PropertyRuleBuilder<TimeSpan> AddDays(this PropertyRuleBuilder<TimeSpan> builder, double days) =>
        builder.AddRule(TimeSpanRules.AddDays(days));

    public static PropertyRuleBuilder<DateTime> AddHours(this PropertyRuleBuilder<DateTime> builder, double hours) =>
        builder.AddRule(DateTimeRules.AddHours(hours));

    public static PropertyRuleBuilder<DateTimeOffset> AddHours(this PropertyRuleBuilder<DateTimeOffset> builder, double hours) =>
        builder.AddRule(DateTimeOffsetRules.AddHours(hours));

    public static PropertyRuleBuilder<TimeOnly> AddHours(this PropertyRuleBuilder<TimeOnly> builder, double hours) =>
        builder.AddRule(TimeOnlyRules.AddHours(hours));

    public static PropertyRuleBuilder<TimeSpan> AddHours(this PropertyRuleBuilder<TimeSpan> builder, double hours) =>
        builder.AddRule(TimeSpanRules.AddHours(hours));

    public static PropertyRuleBuilder<DateTime> AddMinutes(this PropertyRuleBuilder<DateTime> builder, double minutes) =>
        builder.AddRule(DateTimeRules.AddMinutes(minutes));

    public static PropertyRuleBuilder<DateTimeOffset> AddMinutes(this PropertyRuleBuilder<DateTimeOffset> builder, double minutes) =>
        builder.AddRule(DateTimeOffsetRules.AddMinutes(minutes));

    public static PropertyRuleBuilder<TimeOnly> AddMinutes(this PropertyRuleBuilder<TimeOnly> builder, double minutes) =>
        builder.AddRule(TimeOnlyRules.AddMinutes(minutes));

    public static PropertyRuleBuilder<TimeSpan> AddMinutes(this PropertyRuleBuilder<TimeSpan> builder, double minutes) =>
        builder.AddRule(TimeSpanRules.AddMinutes(minutes));

    public static PropertyRuleBuilder<DateTime> AddSeconds(this PropertyRuleBuilder<DateTime> builder, double seconds) =>
        builder.AddRule(DateTimeRules.AddSeconds(seconds));

    public static PropertyRuleBuilder<DateTimeOffset> AddSeconds(this PropertyRuleBuilder<DateTimeOffset> builder, double seconds) =>
        builder.AddRule(DateTimeOffsetRules.AddSeconds(seconds));

    public static PropertyRuleBuilder<TimeOnly> AddSeconds(this PropertyRuleBuilder<TimeOnly> builder, double seconds) =>
        builder.AddRule(TimeOnlyRules.AddSeconds(seconds));

    public static PropertyRuleBuilder<TimeSpan> AddSeconds(this PropertyRuleBuilder<TimeSpan> builder, double seconds) =>
        builder.AddRule(TimeSpanRules.AddSeconds(seconds));

    public static PropertyRuleBuilder<DateTime> AddMilliseconds(this PropertyRuleBuilder<DateTime> builder, double milliseconds) =>
        builder.AddRule(DateTimeRules.AddMilliseconds(milliseconds));

    public static PropertyRuleBuilder<DateTimeOffset> AddMilliseconds(this PropertyRuleBuilder<DateTimeOffset> builder, double milliseconds) =>
        builder.AddRule(DateTimeOffsetRules.AddMilliseconds(milliseconds));

    public static PropertyRuleBuilder<TimeOnly> AddMilliseconds(this PropertyRuleBuilder<TimeOnly> builder, double milliseconds) =>
        builder.AddRule(TimeOnlyRules.AddMilliseconds(milliseconds));

    public static PropertyRuleBuilder<TimeSpan> AddMilliseconds(this PropertyRuleBuilder<TimeSpan> builder, double milliseconds) =>
        builder.AddRule(TimeSpanRules.AddMilliseconds(milliseconds));

    public static PropertyRuleBuilder<DateTime> Add(this PropertyRuleBuilder<DateTime> builder, TimeSpan value) =>
        builder.AddRule(DateTimeRules.Add(value));

    public static PropertyRuleBuilder<DateTimeOffset> Add(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan value) =>
        builder.AddRule(DateTimeOffsetRules.Add(value));

    public static PropertyRuleBuilder<TimeOnly> Add(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan value) =>
        builder.AddRule(TimeOnlyRules.Add(value));

    public static PropertyRuleBuilder<TimeSpan> Add(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan value) =>
        builder.AddRule(TimeSpanRules.Add(value));

    public static PropertyRuleBuilder<DateTime> Subtract(this PropertyRuleBuilder<DateTime> builder, TimeSpan value) =>
        builder.AddRule(DateTimeRules.Subtract(value));

    public static PropertyRuleBuilder<DateTimeOffset> Subtract(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan value) =>
        builder.AddRule(DateTimeOffsetRules.Subtract(value));

    public static PropertyRuleBuilder<TimeSpan> Subtract(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan value) =>
        builder.AddRule(TimeSpanRules.Subtract(value));

    public static PropertyRuleBuilder<TimeOnly> Subtract(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan value) =>
        builder.AddRule(TimeOnlyRules.Subtract(value));

    public static PropertyRuleBuilder<TimeSpan> Negate(this PropertyRuleBuilder<TimeSpan> builder) =>
        builder.AddRule(TimeSpanRules.Negate());

    public static PropertyRuleBuilder<TimeSpan> Duration(this PropertyRuleBuilder<TimeSpan> builder) =>
        builder.AddRule(TimeSpanRules.Duration());

    public static PropertyRuleBuilder<DateTime> StartOfDay(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfDay());

    public static PropertyRuleBuilder<DateTimeOffset> StartOfDay(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfDay());

    public static PropertyRuleBuilder<DateTime> EndOfDay(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfDay());

    public static PropertyRuleBuilder<DateTimeOffset> EndOfDay(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfDay());

    public static PropertyRuleBuilder<DateTime> StartOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeRules.StartOfWeek(firstDayOfWeek));

    public static PropertyRuleBuilder<DateTimeOffset> StartOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.StartOfWeek(firstDayOfWeek));

    public static PropertyRuleBuilder<DateOnly> StartOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateOnlyRules.StartOfWeek(firstDayOfWeek));

    public static PropertyRuleBuilder<DateTime> EndOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeRules.EndOfWeek(firstDayOfWeek));

    public static PropertyRuleBuilder<DateTimeOffset> EndOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.EndOfWeek(firstDayOfWeek));

    public static PropertyRuleBuilder<DateOnly> EndOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek firstDayOfWeek) =>
        builder.AddRule(DateOnlyRules.EndOfWeek(firstDayOfWeek));

    public static PropertyRuleBuilder<DateTime> StartOfMonth(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfMonth());

    public static PropertyRuleBuilder<DateTimeOffset> StartOfMonth(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfMonth());

    public static PropertyRuleBuilder<DateOnly> StartOfMonth(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.StartOfMonth());

    public static PropertyRuleBuilder<DateTime> EndOfMonth(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfMonth());

    public static PropertyRuleBuilder<DateTimeOffset> EndOfMonth(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfMonth());

    public static PropertyRuleBuilder<DateOnly> EndOfMonth(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.EndOfMonth());

    public static PropertyRuleBuilder<DateTime> StartOfQuarter(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfQuarter());

    public static PropertyRuleBuilder<DateTimeOffset> StartOfQuarter(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfQuarter());

    public static PropertyRuleBuilder<DateOnly> StartOfQuarter(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.StartOfQuarter());

    public static PropertyRuleBuilder<DateTime> EndOfQuarter(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfQuarter());

    public static PropertyRuleBuilder<DateTimeOffset> EndOfQuarter(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfQuarter());

    public static PropertyRuleBuilder<DateOnly> EndOfQuarter(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.EndOfQuarter());

    public static PropertyRuleBuilder<DateTime> StartOfYear(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.StartOfYear());

    public static PropertyRuleBuilder<DateTimeOffset> StartOfYear(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.StartOfYear());

    public static PropertyRuleBuilder<DateOnly> StartOfYear(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.StartOfYear());

    public static PropertyRuleBuilder<DateTime> EndOfYear(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.EndOfYear());

    public static PropertyRuleBuilder<DateTimeOffset> EndOfYear(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.EndOfYear());

    public static PropertyRuleBuilder<DateOnly> EndOfYear(this PropertyRuleBuilder<DateOnly> builder) =>
        builder.AddRule(DateOnlyRules.EndOfYear());

    public static PropertyRuleBuilder<DateTime> RoundTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeRules.RoundTo(interval));

    public static PropertyRuleBuilder<DateTimeOffset> RoundTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeOffsetRules.RoundTo(interval));

    public static PropertyRuleBuilder<TimeOnly> RoundTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval) =>
        builder.AddRule(TimeOnlyRules.RoundTo(interval));

    public static PropertyRuleBuilder<TimeSpan> RoundTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval) =>
        builder.AddRule(TimeSpanRules.RoundTo(interval));

    public static PropertyRuleBuilder<DateTime> TruncateTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeRules.TruncateTo(interval));

    public static PropertyRuleBuilder<DateTimeOffset> TruncateTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeOffsetRules.TruncateTo(interval));

    public static PropertyRuleBuilder<TimeOnly> TruncateTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval) =>
        builder.AddRule(TimeOnlyRules.TruncateTo(interval));

    public static PropertyRuleBuilder<TimeSpan> TruncateTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval) =>
        builder.AddRule(TimeSpanRules.TruncateTo(interval));

    public static PropertyRuleBuilder<DateTime> CeilingTo(this PropertyRuleBuilder<DateTime> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeRules.CeilingTo(interval));

    public static PropertyRuleBuilder<DateTimeOffset> CeilingTo(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan interval) =>
        builder.AddRule(DateTimeOffsetRules.CeilingTo(interval));

    public static PropertyRuleBuilder<TimeOnly> CeilingTo(this PropertyRuleBuilder<TimeOnly> builder, TimeSpan interval) =>
        builder.AddRule(TimeOnlyRules.CeilingTo(interval));

    public static PropertyRuleBuilder<TimeSpan> CeilingTo(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan interval) =>
        builder.AddRule(TimeSpanRules.CeilingTo(interval));

    public static PropertyRuleBuilder<DateTime> WithYear(this PropertyRuleBuilder<DateTime> builder, int year) =>
        builder.AddRule(DateTimeRules.WithYear(year));

    public static PropertyRuleBuilder<DateTimeOffset> WithYear(this PropertyRuleBuilder<DateTimeOffset> builder, int year) =>
        builder.AddRule(DateTimeOffsetRules.WithYear(year));

    public static PropertyRuleBuilder<DateOnly> WithYear(this PropertyRuleBuilder<DateOnly> builder, int year) =>
        builder.AddRule(DateOnlyRules.WithYear(year));

    public static PropertyRuleBuilder<DateTime> WithMonth(this PropertyRuleBuilder<DateTime> builder, int month) =>
        builder.AddRule(DateTimeRules.WithMonth(month));

    public static PropertyRuleBuilder<DateTimeOffset> WithMonth(this PropertyRuleBuilder<DateTimeOffset> builder, int month) =>
        builder.AddRule(DateTimeOffsetRules.WithMonth(month));

    public static PropertyRuleBuilder<DateOnly> WithMonth(this PropertyRuleBuilder<DateOnly> builder, int month) =>
        builder.AddRule(DateOnlyRules.WithMonth(month));

    public static PropertyRuleBuilder<DateTime> WithDay(this PropertyRuleBuilder<DateTime> builder, int day) =>
        builder.AddRule(DateTimeRules.WithDay(day));

    public static PropertyRuleBuilder<DateTimeOffset> WithDay(this PropertyRuleBuilder<DateTimeOffset> builder, int day) =>
        builder.AddRule(DateTimeOffsetRules.WithDay(day));

    public static PropertyRuleBuilder<DateOnly> WithDay(this PropertyRuleBuilder<DateOnly> builder, int day) =>
        builder.AddRule(DateOnlyRules.WithDay(day));

    public static PropertyRuleBuilder<DateTime> WithHour(this PropertyRuleBuilder<DateTime> builder, int hour) =>
        builder.AddRule(DateTimeRules.WithHour(hour));

    public static PropertyRuleBuilder<DateTimeOffset> WithHour(this PropertyRuleBuilder<DateTimeOffset> builder, int hour) =>
        builder.AddRule(DateTimeOffsetRules.WithHour(hour));

    public static PropertyRuleBuilder<TimeOnly> WithHour(this PropertyRuleBuilder<TimeOnly> builder, int hour) =>
        builder.AddRule(TimeOnlyRules.WithHour(hour));

    public static PropertyRuleBuilder<DateTime> WithMinute(this PropertyRuleBuilder<DateTime> builder, int minute) =>
        builder.AddRule(DateTimeRules.WithMinute(minute));

    public static PropertyRuleBuilder<DateTimeOffset> WithMinute(this PropertyRuleBuilder<DateTimeOffset> builder, int minute) =>
        builder.AddRule(DateTimeOffsetRules.WithMinute(minute));

    public static PropertyRuleBuilder<TimeOnly> WithMinute(this PropertyRuleBuilder<TimeOnly> builder, int minute) =>
        builder.AddRule(TimeOnlyRules.WithMinute(minute));

    public static PropertyRuleBuilder<DateTime> WithSecond(this PropertyRuleBuilder<DateTime> builder, int second) =>
        builder.AddRule(DateTimeRules.WithSecond(second));

    public static PropertyRuleBuilder<DateTimeOffset> WithSecond(this PropertyRuleBuilder<DateTimeOffset> builder, int second) =>
        builder.AddRule(DateTimeOffsetRules.WithSecond(second));

    public static PropertyRuleBuilder<TimeOnly> WithSecond(this PropertyRuleBuilder<TimeOnly> builder, int second) =>
        builder.AddRule(TimeOnlyRules.WithSecond(second));

    public static PropertyRuleBuilder<DateTime> WithMillisecond(this PropertyRuleBuilder<DateTime> builder, int millisecond) =>
        builder.AddRule(DateTimeRules.WithMillisecond(millisecond));

    public static PropertyRuleBuilder<DateTimeOffset> WithMillisecond(this PropertyRuleBuilder<DateTimeOffset> builder, int millisecond) =>
        builder.AddRule(DateTimeOffsetRules.WithMillisecond(millisecond));

    public static PropertyRuleBuilder<TimeOnly> WithMillisecond(this PropertyRuleBuilder<TimeOnly> builder, int millisecond) =>
        builder.AddRule(TimeOnlyRules.WithMillisecond(millisecond));

    public static PropertyRuleBuilder<DateTime> SetTimeOfDay(this PropertyRuleBuilder<DateTime> builder, TimeOnly timeOfDay) =>
        builder.AddRule(DateTimeRules.SetTimeOfDay(timeOfDay));

    public static PropertyRuleBuilder<DateTimeOffset> SetTimeOfDay(this PropertyRuleBuilder<DateTimeOffset> builder, TimeOnly timeOfDay) =>
        builder.AddRule(DateTimeOffsetRules.SetTimeOfDay(timeOfDay));

    public static PropertyRuleBuilder<DateTime> SetDate(this PropertyRuleBuilder<DateTime> builder, DateOnly date) =>
        builder.AddRule(DateTimeRules.SetDate(date));

    public static PropertyRuleBuilder<DateTimeOffset> SetDate(this PropertyRuleBuilder<DateTimeOffset> builder, DateOnly date) =>
        builder.AddRule(DateTimeOffsetRules.SetDate(date));

    public static PropertyRuleBuilder<DateTime> NextDayOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeRules.NextDayOfWeek(dayOfWeek));

    public static PropertyRuleBuilder<DateTime> PreviousDayOfWeek(this PropertyRuleBuilder<DateTime> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeRules.PreviousDayOfWeek(dayOfWeek));

    public static PropertyRuleBuilder<DateTime> AddBusinessDays(this PropertyRuleBuilder<DateTime> builder, int count, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeRules.AddBusinessDays(count, holidays));

    public static PropertyRuleBuilder<DateTime> NextBusinessDay(this PropertyRuleBuilder<DateTime> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeRules.NextBusinessDay(holidays));

    public static PropertyRuleBuilder<DateTime> PreviousBusinessDay(this PropertyRuleBuilder<DateTime> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeRules.PreviousBusinessDay(holidays));

    public static PropertyRuleBuilder<DateTimeOffset> NextDayOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.NextDayOfWeek(dayOfWeek));

    public static PropertyRuleBuilder<DateTimeOffset> PreviousDayOfWeek(this PropertyRuleBuilder<DateTimeOffset> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateTimeOffsetRules.PreviousDayOfWeek(dayOfWeek));

    public static PropertyRuleBuilder<DateTimeOffset> AddBusinessDays(this PropertyRuleBuilder<DateTimeOffset> builder, int count, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeOffsetRules.AddBusinessDays(count, holidays));

    public static PropertyRuleBuilder<DateTimeOffset> NextBusinessDay(this PropertyRuleBuilder<DateTimeOffset> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeOffsetRules.NextBusinessDay(holidays));

    public static PropertyRuleBuilder<DateTimeOffset> PreviousBusinessDay(this PropertyRuleBuilder<DateTimeOffset> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateTimeOffsetRules.PreviousBusinessDay(holidays));

    public static PropertyRuleBuilder<DateOnly> NextDayOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateOnlyRules.NextDayOfWeek(dayOfWeek));

    public static PropertyRuleBuilder<DateOnly> PreviousDayOfWeek(this PropertyRuleBuilder<DateOnly> builder, DayOfWeek dayOfWeek) =>
        builder.AddRule(DateOnlyRules.PreviousDayOfWeek(dayOfWeek));

    public static PropertyRuleBuilder<DateOnly> AddBusinessDays(this PropertyRuleBuilder<DateOnly> builder, int count, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateOnlyRules.AddBusinessDays(count, holidays));

    public static PropertyRuleBuilder<DateOnly> NextBusinessDay(this PropertyRuleBuilder<DateOnly> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateOnlyRules.NextBusinessDay(holidays));

    public static PropertyRuleBuilder<DateOnly> PreviousBusinessDay(this PropertyRuleBuilder<DateOnly> builder, IEnumerable<DateOnly>? holidays = null) =>
        builder.AddRule(DateOnlyRules.PreviousBusinessDay(holidays));

    public static PropertyRuleBuilder<DateTime> ToUniversalTime(this PropertyRuleBuilder<DateTime> builder) =>
        builder.AddRule(DateTimeRules.ToUniversalTime());

    public static PropertyRuleBuilder<DateTimeOffset> ToUniversalTime(this PropertyRuleBuilder<DateTimeOffset> builder) =>
        builder.AddRule(DateTimeOffsetRules.ToUniversalTime());

    public static PropertyRuleBuilder<DateTime> SpecifyKind(this PropertyRuleBuilder<DateTime> builder, DateTimeKind kind) =>
        builder.AddRule(DateTimeRules.SpecifyKind(kind));

    public static PropertyRuleBuilder<DateTimeOffset> ToOffset(this PropertyRuleBuilder<DateTimeOffset> builder, TimeSpan offset) =>
        builder.AddRule(DateTimeOffsetRules.ToOffset(offset));

    public static PropertyRuleBuilder<DateTime> ConvertToTimeZone(this PropertyRuleBuilder<DateTime> builder, TimeZoneInfo timeZone) =>
        builder.AddRule(DateTimeRules.ConvertToTimeZone(timeZone));

    public static PropertyRuleBuilder<DateTimeOffset> ConvertToTimeZone(this PropertyRuleBuilder<DateTimeOffset> builder, TimeZoneInfo timeZone) =>
        builder.AddRule(DateTimeOffsetRules.ConvertToTimeZone(timeZone));

    public static PropertyRuleBuilder<DateTime> DefaultIfMinValue(this PropertyRuleBuilder<DateTime> builder, DateTime defaultValue) =>
        builder.AddRule(DateTimeRules.DefaultIfMinValue(defaultValue));

    public static PropertyRuleBuilder<DateTime> DefaultIfMaxValue(this PropertyRuleBuilder<DateTime> builder, DateTime defaultValue) =>
        builder.AddRule(DateTimeRules.DefaultIfMaxValue(defaultValue));

    public static PropertyRuleBuilder<DateTimeOffset> DefaultIfMinValue(this PropertyRuleBuilder<DateTimeOffset> builder, DateTimeOffset defaultValue) =>
        builder.AddRule(DateTimeOffsetRules.DefaultIfMinValue(defaultValue));

    public static PropertyRuleBuilder<DateTimeOffset> DefaultIfMaxValue(this PropertyRuleBuilder<DateTimeOffset> builder, DateTimeOffset defaultValue) =>
        builder.AddRule(DateTimeOffsetRules.DefaultIfMaxValue(defaultValue));

    public static PropertyRuleBuilder<DateOnly> DefaultIfMinValue(this PropertyRuleBuilder<DateOnly> builder, DateOnly defaultValue) =>
        builder.AddRule(DateOnlyRules.DefaultIfMinValue(defaultValue));

    public static PropertyRuleBuilder<DateOnly> DefaultIfMaxValue(this PropertyRuleBuilder<DateOnly> builder, DateOnly defaultValue) =>
        builder.AddRule(DateOnlyRules.DefaultIfMaxValue(defaultValue));

    public static PropertyRuleBuilder<TimeOnly> DefaultIfMinValue(this PropertyRuleBuilder<TimeOnly> builder, TimeOnly defaultValue) =>
        builder.AddRule(TimeOnlyRules.DefaultIfMinValue(defaultValue));

    public static PropertyRuleBuilder<TimeOnly> DefaultIfMaxValue(this PropertyRuleBuilder<TimeOnly> builder, TimeOnly defaultValue) =>
        builder.AddRule(TimeOnlyRules.DefaultIfMaxValue(defaultValue));

    public static PropertyRuleBuilder<TimeSpan> DefaultIfMinValue(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan defaultValue) =>
        builder.AddRule(TimeSpanRules.DefaultIfMinValue(defaultValue));

    public static PropertyRuleBuilder<TimeSpan> DefaultIfMaxValue(this PropertyRuleBuilder<TimeSpan> builder, TimeSpan defaultValue) =>
        builder.AddRule(TimeSpanRules.DefaultIfMaxValue(defaultValue));
}
