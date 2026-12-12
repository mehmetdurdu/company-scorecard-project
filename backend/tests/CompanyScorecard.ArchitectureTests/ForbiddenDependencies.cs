using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;

namespace CompanyScorecard.ArchitectureTests;

/// <summary>
/// docs/architecture.md, Forbidden dependencies. Every rule takes the root namespace it judges, so
/// the same code runs on the product (CompanyScorecard) and on the deliberate violations (Fixtures.*).
/// A module is the first namespace segment after the root. Each rule returns its violations.
/// </summary>
internal sealed class ForbiddenDependencies(Architecture architecture, string root)
{
    private const string SharedKernel = "SharedKernel";

    // Not modules: the shared kernel may be used by all, the API host composes all.
    private static readonly string[] s_notModules = [SharedKernel, "Api"];

    private static readonly string[] s_database =
        ["Microsoft.EntityFrameworkCore", "Microsoft.Data", "System.Data", "Npgsql"];

    private static readonly string[] s_clock =
    [
        "System.DateTime::get_Now", "System.DateTime::get_UtcNow", "System.DateTime::get_Today",
        "System.DateTimeOffset::get_Now", "System.DateTimeOffset::get_UtcNow",
        "System.TimeProvider::get_System",
    ];

    public IReadOnlyList<IType> DomainTypes => [.. Own.Where(IsDomain)];

    private IEnumerable<IType> Own => architecture.Types.Where(t => IsUnder(t.Namespace.FullName, root));

    /// <summary>1: a module uses another module only through its Contracts.</summary>
    public IReadOnlyList<string> ModuleInternals() => Report(
        ModuleDependencies().Where(d => !IsContracts(d.Target)));

    /// <summary>2: no cycle between modules, and Revenue never depends on Sales.</summary>
    public IReadOnlyList<string> ModuleDirection()
    {
        var edges = ModuleDependencies()
            .Select(d => (From: Module(d.Origin)!, To: Module(d.Target)!)).Distinct().ToList();

        bool Reaches(string from, string to, HashSet<string> seen) =>
            edges.Where(e => e.From == from).Any(e => e.To == to || (seen.Add(e.To) && Reaches(e.To, to, seen)));

        return
        [
            .. edges.Select(e => e.From).Distinct().Where(m => Reaches(m, m, [])).Select(m => $"cycle through {m}"),
            .. edges.Where(e => e is ("Revenue", "Sales")).Select(_ => "Revenue -> Sales"),
        ];
    }

    /// <summary>3: Scorecard writes nothing, so it has no database access at all.</summary>
    public IReadOnlyList<string> ScorecardWrites() => DatabaseAccess("Scorecard");

    /// <summary>3: only Digest may depend on Scorecard.</summary>
    public IReadOnlyList<string> ScorecardDependents() => Report(
        ModuleDependencies().Where(d => Module(d.Target) == "Scorecard" && Module(d.Origin) != "Digest"));

    /// <summary>4: Import goes through Contracts, never to the database.</summary>
    public IReadOnlyList<string> ImportWrites() => DatabaseAccess("Import");

    /// <summary>5: domain code knows neither ASP.NET Core nor EF Core nor the system clock.</summary>
    public IReadOnlyList<string> DomainPurity() =>
    [
        .. Report(Dependencies(DomainTypes).Where(d =>
            IsUnder(d.Target.Namespace.FullName, "Microsoft.AspNetCore") || IsDatabase(d.Target))),
        .. DomainTypes.SelectMany(t => t.Dependencies).OfType<MethodCallDependency>()
            .Where(d => s_clock.Any(c => d.TargetMember.FullName.Contains(c, StringComparison.Ordinal)))
            .Select(d => $"{d.Origin.FullName} reads the clock: {d.TargetMember.FullName}").Distinct(),
    ];

    private IReadOnlyList<string> DatabaseAccess(string module) => Report(
        Dependencies(Own.Where(t => Module(t) == module)).Where(d => IsDatabase(d.Target)));

    private IEnumerable<ITypeDependency> ModuleDependencies() => Dependencies(Own.Where(t => Module(t) is not null))
        .Where(d => Module(d.Target) is { } target && target != Module(d.Origin));

    private static IEnumerable<ITypeDependency> Dependencies(IEnumerable<IType> types) =>
        types.SelectMany(t => t.Dependencies);

    private string? Module(IType type)
    {
        var name = Segments(type).FirstOrDefault();
        return name is null || s_notModules.Contains(name) ? null : name;
    }

    private bool IsContracts(IType type) => Segments(type).ElementAtOrDefault(1) == "Contracts";

    /// <summary>Domain code: SharedKernel without Persistence, and every module's Domain namespace.</summary>
    private bool IsDomain(IType type) => Segments(type) switch
    {
        [SharedKernel, "Persistence", ..] => false,
        [SharedKernel, ..] => true,
        [_, "Domain", ..] => true,
        _ => false,
    };

    private bool IsDatabase(IType type) =>
        s_database.Any(d => IsUnder(type.Namespace.FullName, d))
        || IsUnder(type.Namespace.FullName, $"{root}.{SharedKernel}.Persistence");

    private string[] Segments(IType type) => IsUnder(type.Namespace.FullName, root)
        ? type.Namespace.FullName[root.Length..].Split('.', StringSplitOptions.RemoveEmptyEntries)
        : [];

    private static bool IsUnder(string name, string parent) =>
        name == parent || name.StartsWith(parent + ".", StringComparison.Ordinal);

    private static IReadOnlyList<string> Report(IEnumerable<ITypeDependency> dependencies) =>
        [.. dependencies.Select(d => $"{d.Origin.FullName} -> {d.Target.FullName}").Distinct()];
}
