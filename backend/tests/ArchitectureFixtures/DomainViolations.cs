#pragma warning disable IDE0130 // several namespaces on purpose: each is one violation

// Rule 5: one violation per root namespace.
namespace Fixtures.DomainAspNet.Sales.Domain
{
    public class Quote { public string Path(Microsoft.AspNetCore.Http.HttpContext context) => context.Request.Path; }
}

namespace Fixtures.DomainEfCore.Sales.Domain
{
    public class Quote { public int Count(Microsoft.EntityFrameworkCore.DbContext db) => db.ChangeTracker.Entries().Count(); }
}

namespace Fixtures.DomainDateTimeNow.Sales.Domain
{
    public class Quote { public DateTime At() => DateTime.Now; }
}

namespace Fixtures.DomainDateTimeUtcNow.Sales.Domain
{
    public class Quote { public DateTime At() => DateTime.UtcNow; }
}

namespace Fixtures.DomainDateTimeToday.Sales.Domain
{
    public class Quote { public DateTime At() => DateTime.Today; }
}

namespace Fixtures.DomainDateTimeOffsetNow.Sales.Domain
{
    public class Quote { public DateTimeOffset At() => DateTimeOffset.Now; }
}

namespace Fixtures.DomainDateTimeOffsetUtcNow.Sales.Domain
{
    public class Quote { public DateTimeOffset At() => DateTimeOffset.UtcNow; }
}

namespace Fixtures.DomainSystemTimeProvider.Sales.Domain
{
    public class Quote { public TimeProvider Clock() => TimeProvider.System; }
}

// The clock hidden where the compiler moves code to a generated type.
namespace Fixtures.DomainClockInLambda.Sales.Domain
{
    public class Quote { public Func<int, DateTime> Clock() => days => DateTime.UtcNow.AddDays(days); }
}

namespace Fixtures.DomainClockInAsync.Sales.Domain
{
    public class Quote
    {
        public async Task<DateTime> At()
        {
            await Task.Yield();
            return DateTime.UtcNow;
        }
    }
}

// SharedKernel is domain code; SharedKernel.Persistence is not.
namespace Fixtures.SharedKernelClock.SharedKernel
{
    public class Money { public DateTime At() => DateTime.UtcNow; }
}

namespace Fixtures.PersistenceIsNotDomain.SharedKernel.Persistence
{
    public class Store { public int Count(Microsoft.EntityFrameworkCore.DbContext db) => db.ChangeTracker.Entries().Count(); }
}
