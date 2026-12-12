using CompanyScorecard.DbSetup;

// Usage: dotnet run --project backend/tools/CompanyScorecard.DbSetup [-- --organization <uuid> <name>]
// Connections come from the environment (.env.example); nothing secret is printed.
static string Connection(string name) =>
    Environment.GetEnvironmentVariable($"ConnectionStrings__{name}")
    ?? throw new InvalidOperationException($"ConnectionStrings__{name} is not set; see .env.example.");

var setup = new DatabaseSetup(Connection("Admin"), Connection("Owner"), Connection("App"));
await setup.RunAsync();
Console.WriteLine("Roles and schema are ready.");

if (args is ["--organization", var id, var name])
{
    await setup.AddOrganizationAsync(Guid.Parse(id), name);
    Console.WriteLine("Organization is ready.");
}
