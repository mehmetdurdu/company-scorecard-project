#pragma warning disable IDE0130, SA1403 // several namespaces on purpose: each is one violation
using Microsoft.EntityFrameworkCore;

// Rule 1: Sales reaches a type of Customers that is not in its Contracts.
namespace Fixtures.InternalAccess.Customers
{
    public class CustomerRow { public string Name { get; set; } = ""; }
}

namespace Fixtures.InternalAccess.Sales
{
    public class QuoteReader { public string Read(Customers.CustomerRow row) => row.Name; }
}

// Rule 2: a cycle that goes through Contracts only.
namespace Fixtures.Cycle.Customers.Contracts
{
    public interface ICustomers { string Name(Guid id); }
}

namespace Fixtures.Cycle.Customers
{
    public class CustomerService(Expenses.Contracts.IExpenses expenses) { public decimal Total() => expenses.Total(); }
}

namespace Fixtures.Cycle.Expenses.Contracts
{
    public interface IExpenses { decimal Total(); }
}

namespace Fixtures.Cycle.Expenses
{
    public class ExpenseService(Customers.Contracts.ICustomers customers) { public string Name(Guid id) => customers.Name(id); }
}

// Rule 2: the wrong direction, without a cycle.
namespace Fixtures.RevenueToSales.Sales.Contracts
{
    public interface IQuotes { decimal Amount(Guid id); }
}

namespace Fixtures.RevenueToSales.Revenue
{
    public class JobService(Sales.Contracts.IQuotes quotes) { public decimal Amount(Guid id) => quotes.Amount(id); }
}

// Rule 3: Scorecard has database access, so it could write.
namespace Fixtures.ScorecardWrites.Scorecard
{
    public class ScorecardStore(DbContext db) { public int Save() => db.SaveChanges(); }
}

// Rule 3: a module other than Digest depends on Scorecard.
namespace Fixtures.DependsOnScorecard.Scorecard.Contracts
{
    public interface IScorecard { decimal Actual(); }
}

namespace Fixtures.DependsOnScorecard.Targets
{
    public class TargetService(Scorecard.Contracts.IScorecard scorecard) { public decimal Actual() => scorecard.Actual(); }
}

namespace Fixtures.DependsOnScorecard.Digest
{
    public class DigestMail(Scorecard.Contracts.IScorecard scorecard) { public decimal Actual() => scorecard.Actual(); }
}

// Rule 4: Import reaches the database itself.
namespace Fixtures.ImportWrites.Import
{
    public class ExcelImport(System.Data.Common.DbConnection connection) { public void Run() => connection.Open(); }
}

// A type outside its assembly's namespace; internal, because most module types are.
namespace Fixtures.WrongNamespace
{
    internal sealed class Hidden;
}
