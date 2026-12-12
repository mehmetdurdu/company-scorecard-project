using Microsoft.EntityFrameworkCore;
using static CompanyScorecard.IntegrationTests.Database.TestDatabase;

namespace CompanyScorecard.IntegrationTests.Database;

/// <summary>AC-6, the application layer alone: a superuser connection, where Row-Level Security does not apply.</summary>
public class ApplicationIsolationTests(TestDatabase database)
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private ProbeDbContext As(Guid? organization) => ProbeDbContext.For(database.AdminConnection, organization);

    [Fact]
    public async Task Connection_really_bypasses_row_level_security()
    {
        var foreign = await database.AddRecordAsync(OrganizationB, "b");
        await using var db = As(OrganizationA);

        Assert.True(await db.Records.IgnoreQueryFilters().AnyAsync(r => r.Id == foreign, Token));
    }

    [Fact]
    public async Task Filter_follows_the_organization_of_each_context_on_the_same_cached_model()
    {
        var a = await database.AddRecordAsync(OrganizationA, "a");
        var b = await database.AddRecordAsync(OrganizationB, "b");
        await using var asA = As(OrganizationA);
        await using var asB = As(OrganizationB);
        await using var asNobody = As(null);

        Assert.Same(asA.Model, asB.Model);
        Assert.Equal([a], await asA.Records.Where(r => r.Id == a || r.Id == b).Select(r => r.Id).ToListAsync(Token));
        Assert.Equal([b], await asB.Records.Where(r => r.Id == a || r.Id == b).Select(r => r.Id).ToListAsync(Token));
        Assert.Empty(await asNobody.Records.ToListAsync(Token));
    }

    [Fact]
    public async Task Own_record_can_be_added_changed_and_deleted()
    {
        var id = Guid.CreateVersion7();
        await using var db = As(OrganizationA);
        var record = new Record { Id = id, OrganizationId = OrganizationA, Name = "new" };

        db.Add(record);
        await db.SaveChangesAsync(Token);
        record.Name = "changed";
        await db.SaveChangesAsync(Token);
        Assert.Equal((OrganizationA, "changed"), await database.FindRecordAsync(id));

        db.Remove(record);
        await db.SaveChangesAsync(Token);
        Assert.Null(await database.FindRecordAsync(id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Foreign_record_is_refused_before_it_reaches_the_database(bool synchronous)
    {
        var foreign = await database.AddRecordAsync(OrganizationB, "b");
        Record Foreign(Guid id) => new() { Id = id, OrganizationId = OrganizationB, Name = "stolen" };

        await AssertRefusedAsync<InvalidOperationException>(db => db.Add(Foreign(Guid.CreateVersion7())), synchronous);
        await AssertRefusedAsync<InvalidOperationException>(db => db.Update(Foreign(foreign)), synchronous);
        await AssertRefusedAsync<InvalidOperationException>(db => db.Remove(Foreign(foreign)), synchronous);

        Assert.Equal((OrganizationB, "b"), await database.FindRecordAsync(foreign));
    }

    [Fact]
    public async Task Foreign_key_paired_with_the_own_organization_matches_no_row()
    {
        var foreign = await database.AddRecordAsync(OrganizationB, "b");
        Record Disguised() => new() { Id = foreign, OrganizationId = OrganizationA, Name = "stolen" };

        await AssertRefusedAsync<DbUpdateConcurrencyException>(db => db.Update(Disguised()));
        await AssertRefusedAsync<DbUpdateConcurrencyException>(db => db.Remove(Disguised()));

        Assert.Equal((OrganizationB, "b"), await database.FindRecordAsync(foreign));
    }

    [Fact]
    public async Task Own_record_cannot_be_moved_to_another_organization()
    {
        var own = await database.AddRecordAsync(OrganizationA, "a");

        await AssertRefusedAsync<InvalidOperationException>(
            db => db.Records.Single(r => r.Id == own).OrganizationId = OrganizationB);

        Assert.Equal((OrganizationA, "a"), await database.FindRecordAsync(own));
    }

    [Fact]
    public async Task Bulk_update_and_delete_leave_foreign_records_alone()
    {
        var foreign = await database.AddRecordAsync(OrganizationB, "b");
        await using var db = As(OrganizationA);

        Assert.Equal(0, await db.Records.Where(r => r.Id == foreign)
            .ExecuteUpdateAsync(r => r.SetProperty(x => x.Name, "stolen"), Token));
        Assert.Equal(0, await db.Records.Where(r => r.Id == foreign).ExecuteDeleteAsync(Token));

        Assert.Equal((OrganizationB, "b"), await database.FindRecordAsync(foreign));
    }

    [Fact]
    public async Task Without_a_context_nothing_can_be_written()
    {
        await using var db = As(null);
        db.Add(new Record { Id = Guid.CreateVersion7(), OrganizationId = OrganizationA, Name = "x" });

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync(Token));
    }

    private async Task AssertRefusedAsync<TException>(Action<ProbeDbContext> change, bool synchronous = false)
        where TException : Exception
    {
        await using var db = As(OrganizationA);
        change(db);
        if (synchronous)
        {
            Assert.Throws<TException>(() => db.SaveChanges());
        }
        else
        {
            await Assert.ThrowsAsync<TException>(() => db.SaveChangesAsync(Token));
        }
    }
}
