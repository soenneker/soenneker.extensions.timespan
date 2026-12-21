using AwesomeAssertions;
using Soenneker.Tests.Unit;
using Soenneker.Utils.TimeZones;

namespace Soenneker.Extensions.TimeSpan.Tests;

public class TimeSpanExtensionTests : UnitTest
{
    private readonly System.DateTime _utcNow;

    public TimeSpanExtensionTests()
    {
        _utcNow = System.DateTime.UtcNow;
    }

    [Test]
    public void Durations_preserve_sign_and_clock_time_uses_exact_ticks()
    {
        System.TimeSpan.FromMinutes(-90).ToDisplayFormat().Should().Be("-1h 30m");
        System.TimeSpan.MinValue.ToDisplayFormat().Should().Be("-" + System.TimeSpan.MaxValue.ToDisplayFormat());
        System.TimeSpan.FromMilliseconds(1).ToDisplayFormat(false).Should().Be("1 millisecond");
        System.TimeSpan.FromTicks(10_000_000L * System.TimeSpan.TicksPerDay - 1).ToShortTime().Should().Be("11:59 PM");
    }

    [Test]
    [Arguments(0, 0, "12:00 AM")] // Midnight
    [Arguments(1, 15, "1:15 AM")] // Early morning
    [Arguments(12, 0, "12:00 PM")] // Noon
    [Arguments(13, 30, "1:30 PM")] // Early afternoon
    [Arguments(23, 59, "11:59 PM")] // Just before midnight
    [Arguments(24, 0, "12:00 AM")] // Exactly 24 hours (should roll over to midnight)
    [Arguments(25, 45, "1:45 AM")] // Past 24 hours, next day early morning
    [Arguments(-1, -15, "10:45 PM")] // Negative time, should calculate backwards from midnight
    public void ToShortTime_ShouldReturnExpectedResult(int hours, int minutes, string expected)
    {
        // Arrange
        System.TimeSpan timeSpan = System.TimeSpan.FromHours(hours) + System.TimeSpan.FromMinutes(minutes);

        // Act
        string result = timeSpan.ToShortTime();

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    [Arguments(4, 3, 5, true)] // Checking 4am is between 3am and 5am (All Eastern)
    [Arguments(6, 3, 5, false)] // Checking 6am is between 3am and 5am (All Eastern)
    [Arguments(14, 13, 15, true)] // Checking +12 hour times
    [Arguments(16, 13, 15, false)] // Checking +12 hour times
    [Arguments(22, 5, 21, false)] // Candidate and End time is in next day (UTC)
    [Arguments(21, 5, 22, true)] // Candidate and End time is in next day (UTC)
    [Arguments(3, 5, 22, false)] // End time is in next day (UTC)
    [Arguments(7, 5, 22, true)] // End time is in next day (UTC)
    [Arguments(3, 21, 23, false)] // Range clock is in next day (UTC)
    [Arguments(22, 21, 23, true)] // Entire clock is in next day (UTC)
    [Arguments(22, 20, 21, false)] // Entire clock is in next day (UTC), higher
    [Arguments(20, 20, 20, false)] // Equals
    public void IsBetween_ShouldReturnExpected(int candidateHourEastern, int startHourEastern, int endHourEastern, bool assertion)
    {
        System.TimeSpan startTime = new System.TimeSpan(startHourEastern, 0, 0).ToUtcFromTz(_utcNow, Tz.Eastern);
        System.TimeSpan endTime = new System.TimeSpan(endHourEastern, 0, 0).ToUtcFromTz(_utcNow, Tz.Eastern);
        System.TimeSpan candidate = new System.TimeSpan(candidateHourEastern, 0, 0).ToUtcFromTz(_utcNow, Tz.Eastern);

        bool result = candidate.IsBetween(startTime, endTime);

        result.Should().Be(assertion);
    }

    [Test]
    [Arguments(6, 0, 1, 0)]
    [Arguments(15, 23, 10, 23)]
    [Arguments(2, 55, 21, 55)]
    public void ConvertUtcTimeSpanToEasternBeforeOffsetChange_ShouldMatchExpected(int candidateHourUtc, int candidateMinuteEasternUtc, int expectedHour, int expectedMinute)
    {
        var startTime = new System.TimeSpan(candidateHourUtc, candidateMinuteEasternUtc, 0);

        System.DateTime utcNow = new System.DateTime(_utcNow.Year, 1, 20);
        utcNow = System.DateTime.SpecifyKind(utcNow, System.DateTimeKind.Utc);

        System.TimeSpan result = startTime.ToTzFromUtc(utcNow, Tz.Eastern);

        result.Hours.Should().Be(expectedHour);
        result.Minutes.Should().Be(expectedMinute);
        result.Days.Should().Be(0);
    }

    [Test]
    [Arguments(6, 0, 2, 0)]
    [Arguments(15, 23, 11, 23)]
    [Arguments(2, 55, 22, 55)]
    public void ConvertUtcTimeSpanToEasternAfterOffsetChange_ShouldMatchExpected(int candidateHourUtc, int candidateMinuteEasternUtc, int expectedHour, int expectedMinute)
    {
        var timespan = new System.TimeSpan(candidateHourUtc, candidateMinuteEasternUtc, 0);

        System.DateTime utcNow = new System.DateTime(_utcNow.Year, 6, 20);
        utcNow = System.DateTime.SpecifyKind(utcNow, System.DateTimeKind.Utc);

        System.TimeSpan result = timespan.ToTzFromUtc(utcNow, Tz.Eastern);

        result.Hours.Should().Be(expectedHour);
        result.Minutes.Should().Be(expectedMinute);
        result.Days.Should().Be(0);
    }

    [Test]
    [Arguments(6, 0, 11, 0)]
    [Arguments(15, 23, 20, 23)]
    [Arguments(20, 55, 1, 55)]
    public void ConvertEasternTimeSpanToUtcBeforeOffsetChange_ShouldMatchExpected(int candidateHourEastern, int candidateMinuteEastern, int expectedHour, int expectedMinute)
    {
        var startTime = new System.TimeSpan(candidateHourEastern, candidateMinuteEastern, 0);

        System.DateTime utcNow = new System.DateTime(_utcNow.Year, 1, 20);
        utcNow = System.DateTime.SpecifyKind(utcNow, System.DateTimeKind.Utc);

        System.TimeSpan result = startTime.ToUtcFromTz(utcNow, Tz.Eastern);

        result.Hours.Should().Be(expectedHour);
        result.Minutes.Should().Be(expectedMinute);
        result.Days.Should().Be(0);
    }

    [Test]
    [Arguments(6, 0, 10, 0)]
    [Arguments(15, 23, 19, 23)]
    [Arguments(20, 55, 0, 55)]
    public void ConvertEasternTimeSpanToUtcAfterOffsetChange_ShouldMatchExpected(int candidateHourEastern, int candidateMinuteEastern, int expectedHour, int expectedMinute)
    {
        var startTime = new System.TimeSpan(candidateHourEastern, candidateMinuteEastern, 0);

        System.DateTime utcNow = new System.DateTime(_utcNow.Year, 6, 20);
        utcNow = System.DateTime.SpecifyKind(utcNow, System.DateTimeKind.Utc);

        System.TimeSpan result = startTime.ToUtcFromTz(utcNow, Tz.Eastern);

        result.Hours.Should().Be(expectedHour);
        result.Minutes.Should().Be(expectedMinute);
        result.Days.Should().Be(0);
    }

    [Test]
    public void ToShortTime_ShouldGiveExpectedResult()
    {
        var timeSpan = new System.TimeSpan(1, 1, 1, 1);
        string result = timeSpan.ToShortTime();
        result.Should().Be("1:01 AM");
    }

    [Test]
    public void ToTzFromUtc_PreservesFractionalHourOffset()
    {
        System.TimeZoneInfo timeZone = System.TimeZoneInfo.CreateCustomTimeZone("UTC+05:30", System.TimeSpan.FromMinutes(330), "UTC+05:30", "UTC+05:30");
        var instant = new System.DateTime(2026, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);

        System.TimeSpan result = System.TimeSpan.FromHours(20).ToTzFromUtc(instant, timeZone);

        result.Should().Be(System.TimeSpan.FromHours(1.5));
    }

    [Test]
    public void ToUtcFromTz_NormalizesValuesBelowNegativeOneDay()
    {
        System.TimeZoneInfo utc = System.TimeZoneInfo.Utc;
        var instant = new System.DateTime(2026, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);

        System.TimeSpan result = System.TimeSpan.FromHours(-50).ToUtcFromTz(instant, utc);

        result.Should().Be(System.TimeSpan.FromHours(22));
    }

    [Test]
    [Arguments(-1, "-1ms", "-1 millisecond")]
    [Arguments(999, "999ms", "999 milliseconds")]
    [Arguments(1000, "1s", "1 second")]
    [Arguments(-59999, "-59s", "-59 seconds")]
    [Arguments(60000, "1m 0s", "1 minute, 0 seconds")]
    [Arguments(121000, "2m 1s", "2 minutes, 1 second")]
    [Arguments(3660000, "1h 1m", "1 hour, 1 minute")]
    [Arguments(90000000, "1d 1h", "1 day, 1 hour")]
    public void Display_units_keep_sign_and_pluralization(int milliseconds, string compact, string longForm)
    {
        var duration = System.TimeSpan.FromMilliseconds(milliseconds);
        duration.ToDisplayFormat().Should().Be(compact);
        duration.ToDisplayFormat(false).Should().Be(longForm);
    }

    [Test]
    public void Display_years_handle_the_full_tick_range()
    {
        System.TimeSpan.FromDays(366).ToDisplayFormat(false).Should().Be("1 year, 1 day");
        System.TimeSpan.MaxValue.ToDisplayFormat().Should().Be("29247y 44d");
        System.TimeSpan.MinValue.ToDisplayFormat(false).Should().Be("-29247 years, 44 days");
    }
}
