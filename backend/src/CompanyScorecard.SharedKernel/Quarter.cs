namespace CompanyScorecard.SharedKernel;

/// <summary>A calendar quarter; Number is 1 to 4.</summary>
public readonly record struct Quarter(int Year, int Number);
