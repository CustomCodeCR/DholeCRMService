using Dhole.Crm.Domain;
using Dhole.Crm.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using System.Text.Json;

namespace Dhole.Crm.IntegrationTests;

[TestClass]
public sealed class CrmAnalyticsCaptureTests
{
    private static async Task<string[]> EventsAsync(CrmDbContext db, Guid id)
    {
        var connection = (NpgsqlConnection)db.Database.GetDbConnection();
        await using var cmd = connection.CreateCommand();
        cmd.Transaction = (NpgsqlTransaction?)db.Database.CurrentTransaction?.GetDbTransaction();
        cmd.CommandText = """
SELECT envelope_json::text FROM crm.crm_realtime_outbox
WHERE stream_name = 'dhole.analytics.ingestion.events'
AND envelope_json->>'recordId' = @id
ORDER BY created_at, event_id
""";
        cmd.Parameters.AddWithValue("id", id.ToString("D"));
        var values = new List<string>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) values.Add(reader.GetString(0));
        return values.ToArray();
    }

    [TestMethod]
    public async Task CapturesEfAndSqlChangesWithoutPersonalDataAndRollsBack()
    {
        var connection = Environment.GetEnvironmentVariable("CRM_TEST_POSTGRES")
            ?? throw new InvalidOperationException("CRM_TEST_POSTGRES required.");
        await using var db = new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(connection).Options);
        await db.Database.MigrateAsync();
        await db.Database.OpenConnectionAsync();
        var id = Guid.NewGuid();
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            await db.Database.ExecuteSqlRawAsync("SET LOCAL dhole.analytics_crm_capture = 'off'");
            var account = new Account
            {
                Id = id, DisplayName = "private-test-name", LegalName = "private-test-name",
                CreatedByUserId = Guid.NewGuid(), ExecutiveUserId = Guid.NewGuid()
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();
            Assert.AreEqual(0, (await EventsAsync(db,id)).Length);
            await db.Database.ExecuteSqlRawAsync("SET LOCAL dhole.analytics_crm_capture = 'on'");
            account.Status = "Inactive";
            account.RowVersion++;
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE crm.crm_accounts SET status = status WHERE id = {id}");
            await db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM crm.crm_accounts WHERE id = {id}");
            var events = await EventsAsync(db,id);
            Assert.AreEqual(2,events.Length);
            var actions = new List<string>();
            foreach (var raw in events)
            {
                using var doc = JsonDocument.Parse(raw);
                var root = doc.RootElement;
                Assert.AreEqual(id, root.GetProperty("recordId").GetGuid());
                Assert.AreEqual("account",root.GetProperty("entityKind").GetString());
                Assert.AreEqual("crm.analytics.record.changed.v1",root.GetProperty("eventType").GetString());
                Assert.IsFalse(raw.Contains("private-test-name",StringComparison.Ordinal));
                CollectionAssert.AreEquivalent(new[] {"eventId","eventType","eventName","sourceService",
                    "schemaVersion","occurredAtUtc","entityKind","recordId","action"},
                    root.EnumerateObject().Select(x=>x.Name).ToArray());
                actions.Add(root.GetProperty("action").GetString()!);
            }
            CollectionAssert.AreEquivalent(new[] {"updated","deleted"},actions.ToArray());
            await tx.RollbackAsync();
        }
        Assert.AreEqual(0,(await EventsAsync(db,id)).Length);
        db.ChangeTracker.Clear();
        Assert.IsFalse(await db.Accounts.AnyAsync(x=>x.Id==id));
    }
}
