namespace CompanyScorecard.SharedKernel;

/// <summary>"Today" is decided by the organization's time zone (docs/conventions.md, Data rules).</summary>
public static class LocalDay
{
    public static DateOnly At(DateTimeOffset instant, TimeZoneInfo zone) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, zone).DateTime);
}
