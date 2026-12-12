using System.Diagnostics.Contracts;

namespace Soenneker.Extensions.TimeSpan;

/// <summary>
/// A collection of helpful TimeSpan extension methods
/// </summary>
public static class TimeSpanExtension
{
    /// <summary>
    /// Converts a <see cref="System.TimeSpan"/> to a short time string representation.
    /// </summary>
    /// <param name="timeSpan">The <see cref="System.TimeSpan"/> to convert.</param>
    /// <returns>A string representing the time in short time format (e.g., "10:00 PM").</returns>
    /// <remarks>
    /// Wraps positive and negative durations into a single day and displays the hour and minute.
    /// </remarks>
    [Pure]
    public static string ToShortTime(this System.TimeSpan timeSpan)
    {
        // Ensure the TimeSpan is within a 24-hour period to handle cases where TimeSpan is longer than a day.
        int totalMinutes = (int)(AdjustClockTime(timeSpan, 0).Ticks / System.TimeSpan.TicksPerMinute);
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        // Format hours in 12-hour format, adjusting 0 to 12 for readability.
        int displayHours = hours % 12;

        if (displayHours == 0)
            displayHours = 12; // Adjust for 12 AM/PM readability

        // Determine AM or PM based on the original hour value.
        string amPm = hours < 12 ? "AM" : "PM";

        // Return the formatted string.
        return $"{displayHours}:{minutes:00} {amPm}";
    }

    /// <summary>
    /// Adjusts a <see cref="System.TimeSpan"/> from a specific time zone to UTC by subtracting the time zone's offset from UTC.
    /// DateTimeOffset overload.
    /// </summary>
    /// <returns>Adjusts a <see cref="System.TimeSpan"/> from a specific time zone to UTC by subtracting the time zone's offset from UTC. DateTimeOffset overload.</returns>
    [Pure]
    public static System.TimeSpan ToUtcFromTz(this System.TimeSpan timeSpan, System.DateTimeOffset utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, -offset.Ticks);
    }

    /// <summary>
    /// Converts a UTC <see cref="System.TimeSpan"/> to a specific time zone by adding the time zone's offset from UTC.
    /// DateTimeOffset overload.
    /// </summary>
    /// <returns>Converts a UTC <see cref="System.TimeSpan"/> to a specific time zone by adding the time zone's offset from UTC. DateTimeOffset overload.</returns>
    [Pure]
    public static System.TimeSpan ToTzFromUtc(this System.TimeSpan timeSpan, System.DateTimeOffset utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, offset.Ticks);
    }

    /// <summary>
    /// Determines whether the specified <see cref="System.TimeSpan"/> falls within a given range, inclusive of the start and exclusive of the end.
    /// </summary>
    /// <param name="timeSpan">The <see cref="System.TimeSpan"/> to check.</param>
    /// <param name="start">The start of the range.</param>
    /// <param name="end">The end of the range.</param>
    /// <returns>True if <paramref name="timeSpan"/> is between <paramref name="start"/> and <paramref name="end"/>; otherwise, false.</returns>
    /// <remarks>
    /// This method accounts for ranges that cross over midnight, treating the start and end times as a continuous interval.
    /// </remarks>
    [Pure]
    public static bool IsBetween(this System.TimeSpan timeSpan, System.TimeSpan start, System.TimeSpan end)
    {
        // Normal case, e.g., 8am-2pm
        if (start < end || start == end)
            return start <= timeSpan && timeSpan < end;

        // Reverse case, e.g. 10pm-2am
        return start <= timeSpan || timeSpan < end;
    }

    /// <summary>
    /// Adjusts a <see cref="System.TimeSpan"/> from a specific time zone to UTC by subtracting the time zone's offset from UTC.
    /// </summary>
    /// <param name="timeSpan">The original <see cref="System.TimeSpan"/> to adjust.</param>
    /// <param name="utcNow">The current UTC <see cref="System.DateTime"/>, used to calculate the time zone's offset from UTC.</param>
    /// <param name="timeZoneInfo">The <see cref="System.TimeZoneInfo"/> representing the original time zone.</param>
    /// <returns>A <see cref="System.TimeSpan"/> adjusted to UTC.</returns>
    /// <remarks>
    /// This method calculates the difference between the time zone and UTC as of the specified <paramref name="utcNow"/>.
    /// It adjusts the <paramref name="timeSpan"/> to account for this difference, ensuring the result is within a 24-hour period.
    /// </remarks>
    [Pure]
    public static System.TimeSpan ToUtcFromTz(this System.TimeSpan timeSpan, System.DateTime utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, -offset.Ticks);
    }

    /// <summary>
    /// Converts a UTC <see cref="System.TimeSpan"/> to a specific time zone by adding the time zone's offset from UTC.
    /// </summary>
    /// <param name="timeSpan">The UTC <see cref="System.TimeSpan"/> to convert.</param>
    /// <param name="utcNow">The current UTC <see cref="System.DateTime"/>, used to calculate the time zone's offset from UTC.</param>
    /// <param name="timeZoneInfo">The <see cref="System.TimeZoneInfo"/> representing the target time zone.</param>
    /// <returns>A <see cref="System.TimeSpan"/> adjusted to the specified time zone, normalized to a 24-hour period.</returns>
    /// <remarks>
    /// This method calculates the difference between UTC and the specified time zone as of the <paramref name="utcNow"/> provided. 
    /// It then adjusts the <paramref name="timeSpan"/> by this offset, ensuring the result does not exceed a 24-hour period, 
    /// effectively normalizing days in the process. This is particularly useful for converting times between zones without 
    /// changing dates or handling cases where time zone differences may lead to a time span exceeding a single day's length.
    /// </remarks>
    [Pure]
    public static System.TimeSpan ToTzFromUtc(this System.TimeSpan timeSpan, System.DateTime utcNow, System.TimeZoneInfo timeZoneInfo)
    {
        System.TimeSpan offset = timeZoneInfo.GetUtcOffset(utcNow);
        return AdjustClockTime(timeSpan, offset.Ticks);
    }

    private static System.TimeSpan AdjustClockTime(System.TimeSpan timeSpan, long offsetTicks)
    {
        const long ticksPerDay = System.TimeSpan.TicksPerDay;

        long normalizedTicks = timeSpan.Ticks % ticksPerDay;
        if (normalizedTicks < 0)
            normalizedTicks += ticksPerDay;

        long adjustedTicks = (normalizedTicks + offsetTicks) % ticksPerDay;
        if (adjustedTicks < 0)
            adjustedTicks += ticksPerDay;

        return new System.TimeSpan(adjustedTicks);
    }


    /// <summary>
    /// Formats a duration using its two most significant units, in compact or human-readable form.
    /// </summary>
    /// <param name="timeSpan">The duration to format.</param>
    /// <param name="compact">True for abbreviated units such as <c>2h 5m</c>; false for full unit names.</param>
    /// <returns>The formatted duration.</returns>
    [Pure]
    public static string ToDisplayFormat(this System.TimeSpan timeSpan, bool compact = true)
    {
        if (timeSpan.Ticks <= -System.TimeSpan.TicksPerMillisecond)
        {
            // MinValue's magnitude exceeds MaxValue by one tick, below display precision.
            var magnitude = timeSpan == System.TimeSpan.MinValue ? System.TimeSpan.MaxValue : timeSpan.Negate();
            return "-" + magnitude.ToDisplayFormat(compact);
        }

        long ticks = timeSpan.Ticks;

        if (ticks < System.TimeSpan.TicksPerMillisecond)
            return "0s";

        if (ticks < System.TimeSpan.TicksPerSecond)
        {
            double milliseconds = timeSpan.TotalMilliseconds;
            return compact ? $"{milliseconds}ms" : $"{milliseconds} {(milliseconds == 1 ? "millisecond" : "milliseconds")}";
        }

        int seconds = timeSpan.Seconds;
        if (ticks < System.TimeSpan.TicksPerMinute)
            return compact ? $"{seconds}s" : $"{seconds} {(seconds == 1 ? "second" : "seconds")}";

        int minutes = timeSpan.Minutes;
        if (ticks < System.TimeSpan.TicksPerHour)
            return compact
                ? $"{minutes}m {seconds}s"
                : $"{minutes} {(minutes == 1 ? "minute" : "minutes")}, {seconds} {(seconds == 1 ? "second" : "seconds")}";

        int hours = timeSpan.Hours;
        if (ticks < System.TimeSpan.TicksPerDay)
            return compact
                ? $"{hours}h {minutes}m"
                : $"{hours} {(hours == 1 ? "hour" : "hours")}, {minutes} {(minutes == 1 ? "minute" : "minutes")}";

        int totalDays = timeSpan.Days;
        if (totalDays < 365)
            return compact
                ? $"{totalDays}d {hours}h"
                : $"{totalDays} {(totalDays == 1 ? "day" : "days")}, {hours} {(hours == 1 ? "hour" : "hours")}";

        int years = totalDays / 365;
        int days = totalDays % 365;

        return compact ? $"{years}y {days}d" : $"{years} {(years == 1 ? "year" : "years")}, {days} {(days == 1 ? "day" : "days")}";
    }

    /// <summary>
    /// Converts a time span into a string formatted as hours, minutes, and seconds.
    /// </summary>
    /// <param name="timeSpan">Represents a duration of time that will be formatted into a string.</param>
    /// <returns>A string representation of the time span in the format 'hh:mm:ss'.</returns>
    [Pure]
    public static string ToHourMinuteSecondString(this System.TimeSpan timeSpan)
    {
        return timeSpan.ToString(@"hh\:mm\:ss");
    }

    /// <summary>
    /// Converts a time span into a string formatted as hours, minutes, and seconds.
    /// </summary>
    /// <param name="timeSpan">Represents a duration of time that will be formatted into a string.</param>
    /// <returns>A string representation of the time span in the format 'hh:mm:ss'.</returns>
    [Pure]
    public static string ToMinuteSecondString(this System.TimeSpan timeSpan)
    {
        return timeSpan.ToString(@"mm\:ss");
    }
}
