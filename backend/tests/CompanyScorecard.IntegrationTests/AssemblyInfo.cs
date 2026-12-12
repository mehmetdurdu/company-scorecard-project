// Every test here needs the container: check's fast and full-only steps split on this category
// (docs/testing.md), and the assembly-level trait leaves no test out.
[assembly: Trait("Category", "Integration")]
[assembly: AssemblyFixture(typeof(CompanyScorecard.IntegrationTests.Database.TestDatabase))]
[assembly: Xunit.v3.Parallelization(Mode = Xunit.Sdk.ParallelMode.None)]
