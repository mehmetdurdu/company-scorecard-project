namespace CompanyScorecard.SharedKernel;

/// <summary>Dönem: a calendar month (docs/domain.md).</summary>
public readonly record struct Period(int Year, int Month)
{
    public Quarter Quarter => new(Year, ((Month - 1) / 3) + 1);

    public static Period Of(DateOnly day) => new(day.Year, day.Month);

    public Period AddMonths(int months) => Of(new DateOnly(Year, Month, 1).AddMonths(months));

    /// <summary>The last <paramref name="count"/> months in order, this one included.</summary>
    public IReadOnlyList<Period> LastMonths(int count)
    {
        var current = this;
        return [.. Enumerable.Range(0, count).Select(i => current.AddMonths(i - count + 1))];
    }
}
