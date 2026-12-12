using CompanyScorecard.SharedKernel;

namespace CompanyScorecard.UnitTests;

public class QuarterTests
{
    private static Period PeriodAt(string instant, string zone) =>
        Period.Of(LocalDay.At(
            DateTimeOffset.Parse(instant, System.Globalization.CultureInfo.InvariantCulture),
            TimeZoneInfo.FindSystemTimeZoneById(zone)));

    [Theory]
    [InlineData("2026-12-31T20:59:00Z", 2026, 4)] // 23:59 in Istanbul
    [InlineData("2026-12-31T21:00:00Z", 2027, 1)] // 00:00 in Istanbul
    public void Quarter_turns_at_midnight_in_Istanbul(string instant, int year, int number) =>
        Assert.Equal(new Quarter(year, number), PeriodAt(instant, "Europe/Istanbul").Quarter);

    [Fact]
    public void Same_instant_is_a_different_quarter_in_another_time_zone()
    {
        const string instant = "2026-12-31T21:00:00Z";

        Assert.Equal(new Quarter(2027, 1), PeriodAt(instant, "Europe/Istanbul").Quarter);
        Assert.Equal(new Quarter(2026, 4), PeriodAt(instant, "Europe/London").Quarter);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 1)]
    [InlineData(4, 2)]
    [InlineData(6, 2)]
    [InlineData(7, 3)]
    [InlineData(9, 3)]
    [InlineData(10, 4)]
    [InlineData(12, 4)]
    public void Months_map_to_calendar_quarters(int month, int quarter) =>
        Assert.Equal(new Quarter(2026, quarter), new Period(2026, month).Quarter);

    [Fact]
    public void Last_six_months_cross_the_year_boundary_in_order() =>
        Assert.Equal(
            [new(2026, 9), new(2026, 10), new(2026, 11), new(2026, 12), new(2027, 1), new(2027, 2)],
            new Period(2027, 2).LastMonths(6));
}
