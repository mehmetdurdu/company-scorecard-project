namespace CompanyScorecard.Identity.Domain;

/// <summary>Kurum: the tenant itself, so its id is the tenant boundary.</summary>
internal sealed class Organization
{
    public const string DefaultTimeZoneId = "Europe/Istanbul";

    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public string TimeZoneId { get; init; } = DefaultTimeZoneId;
}
