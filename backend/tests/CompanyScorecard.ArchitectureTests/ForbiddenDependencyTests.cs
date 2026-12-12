using System.Reflection;
using System.Runtime.CompilerServices;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using Assembly = System.Reflection.Assembly;

namespace CompanyScorecard.ArchitectureTests;

public class ForbiddenDependencyTests
{
    private const string Root = "CompanyScorecard";

    // From the folders under backend/src, not from a list: a module that is not loaded fails here.
    private static readonly Assembly[] s_productAssemblies =
    [
        .. Directory.GetDirectories(typeof(ForbiddenDependencyTests).Assembly
                .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == "SourceRoot").Value!)
            .Where(d => Directory.EnumerateFiles(d, "*.csproj").Any())
            .Select(d => Assembly.Load(Path.GetFileName(d))),
    ];

    private static readonly Architecture s_product = new ArchLoader().LoadAssemblies(s_productAssemblies).Build();

    private static readonly Architecture s_fixtures =
        new ArchLoader().LoadAssemblies(Assembly.Load("ArchitectureFixtures")).Build();

    private static readonly ForbiddenDependencies s_rules = new(s_product, Root);

    private static ForbiddenDependencies Violating(string fixture) => new(s_fixtures, $"Fixtures.{fixture}");

    [Fact]
    public void Namespaces_start_with_the_assembly_name() =>
        Assert.Empty(s_productAssemblies.SelectMany(TypesOutsideTheirAssembly));

    [Fact]
    public void Namespace_check_sees_internal_types() => Assert.Contains(
        "Fixtures.WrongNamespace.Hidden", TypesOutsideTheirAssembly(Assembly.Load("ArchitectureFixtures")));

    // The rules place a type by its namespace, so a misplaced one, internal included, would escape them all.
    private static IEnumerable<string> TypesOutsideTheirAssembly(Assembly assembly) =>
        from type in assembly.GetTypes()
        where !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false)
        let name = assembly.GetName().Name
        where type.Namespace != name && type.Namespace?.StartsWith($"{name}.", StringComparison.Ordinal) != true
        select type.FullName;

    [Fact]
    public void Rule1_modules_use_each_other_through_Contracts_only() => Assert.Empty(s_rules.ModuleInternals());

    [Fact]
    public void Rule1_catches_access_to_an_internal_type() =>
        Assert.NotEmpty(Violating("InternalAccess").ModuleInternals());

    [Fact]
    public void Rule2_modules_have_no_cycle_and_Revenue_does_not_know_Sales() => Assert.Empty(s_rules.ModuleDirection());

    [Theory]
    [InlineData("Cycle", "cycle through")]
    [InlineData("RevenueToSales", "Revenue -> Sales")]
    public void Rule2_catches(string fixture, string violation) =>
        Assert.Contains(Violating(fixture).ModuleDirection(), v => v.StartsWith(violation, StringComparison.Ordinal));

    [Fact]
    public void Rule3_Scorecard_writes_nothing_and_only_Digest_uses_it()
    {
        Assert.Empty(s_rules.ScorecardWrites());
        Assert.Empty(s_rules.ScorecardDependents());
    }

    [Fact]
    public void Rule3_catches_database_access_in_Scorecard() =>
        Assert.NotEmpty(Violating("ScorecardWrites").ScorecardWrites());

    [Fact]
    public void Rule3_catches_a_dependent_other_than_Digest()
    {
        var violations = Violating("DependsOnScorecard").ScorecardDependents();

        Assert.NotEmpty(violations);
        Assert.All(violations, v => Assert.Contains(".Targets.", v, StringComparison.Ordinal));
    }

    [Fact]
    public void Rule4_Import_does_not_touch_the_database() => Assert.Empty(s_rules.ImportWrites());

    [Fact]
    public void Rule4_catches_database_access_in_Import() => Assert.NotEmpty(Violating("ImportWrites").ImportWrites());

    [Fact]
    public void Rule5_domain_code_is_free_of_frameworks_and_clock()
    {
        Assert.NotEmpty(s_rules.DomainTypes);
        Assert.Empty(s_rules.DomainPurity());
    }

    [Theory]
    [InlineData("DomainAspNet")]
    [InlineData("DomainEfCore")]
    [InlineData("DomainDateTimeNow")]
    [InlineData("DomainDateTimeUtcNow")]
    [InlineData("DomainDateTimeToday")]
    [InlineData("DomainDateTimeOffsetNow")]
    [InlineData("DomainDateTimeOffsetUtcNow")]
    [InlineData("DomainSystemTimeProvider")]
    [InlineData("DomainClockInLambda")]
    [InlineData("DomainClockInAsync")]
    [InlineData("SharedKernelClock")]
    public void Rule5_catches(string fixture) => Assert.NotEmpty(Violating(fixture).DomainPurity());

    [Fact]
    public void Rule5_leaves_SharedKernel_Persistence_out() => Assert.Empty(Violating("PersistenceIsNotDomain").DomainTypes);
}
