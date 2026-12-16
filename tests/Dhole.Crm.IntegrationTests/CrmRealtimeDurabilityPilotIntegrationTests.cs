using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.TestHost;
using System.Net;
using Dhole.Crm.Infrastructure.Persistence;
using Dhole.Crm.Domain;
using Microsoft.Extensions.Configuration;
using Dhole.Crm.Infrastructure.Realtime;
using Dhole.Crm.Workers.Realtime;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using StackExchange.Redis;

namespace Dhole.Crm.IntegrationTests;

/// <summary>
/// F2 candidate acceptance on REAL PostgreSQL and Redis (CI provides both).
/// An inconclusive or skipped test does not satisfy the F2 gate.
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class CrmRealtimeDurabilityPilotIntegrationTests
{
    private static string SharedPostgres => Environment.GetEnvironmentVariable("CRM_TEST_POSTGRES")
        ?? throw new InvalidOperationException("CRM_TEST_POSTGRES required (real PostgreSQL).");

    private string? isolatedDatabase;
    private string Postgres => new NpgsqlConnectionStringBuilder(SharedPostgres)
    {
        Database = isolatedDatabase ?? throw new InvalidOperationException("Isolated test database required."),
        Pooling = false
    }.ConnectionString;

    [TestInitialize]
    public async Task CreateIsolatedDatabaseAsync()
    {
        // The dispatcher intentionally claims all ready rows. Other integration
        // tests and preceding scenarios must not supply its acceptance events.
        var name = "crm_rt_ci_" + Guid.NewGuid().ToString("N");
        await using var connection = new NpgsqlConnection(SharedPostgres);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand($"CREATE DATABASE {name}", connection);
        await command.ExecuteNonQueryAsync();
        isolatedDatabase = name;
    }

    [TestCleanup]
    public async Task DropIsolatedDatabaseAsync()
    {
        if (isolatedDatabase is not { } name) return;
        // Only the database created by this test instance; never the configured database.
        await using var connection = new NpgsqlConnection(SharedPostgres);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand($"DROP DATABASE {name} WITH (FORCE)", connection);
        await command.ExecuteNonQueryAsync();
        isolatedDatabase = null;
    }

    private static string Redis => Environment.GetEnvironmentVariable("CRM_TEST_REDIS")
        ?? throw new InvalidOperationException("CRM_TEST_REDIS required (real Redis).");

    private static string Envelope(Guid eventId) => JsonSerializer.Serialize(new
    {
        eventId,
        eventType = "crm.account.updated.v1",
        schemaVersion = 1,
        aggregateType = "account",
        aggregateId = eventId.ToString("D"),
        aggregateVersion = 1,
        occurredAtUtc = DateTimeOffset.UtcNow,
        producer = "DholeCRMService",
        correlationId = $"ci-{eventId:N}",
        audienceRef = $"crm:account:{eventId:D}",
        payload = new { changedFields = new[] { "status" }, aggregateVersion = 1 }
    });

    private async Task<CrmDbContext> OpenAsync()
    {
        var db = new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(Postgres).Options);
        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("""
CREATE TABLE IF NOT EXISTS crm.crm_realtime_pilot_test_effects (
   id uuid PRIMARY KEY,
   applied_count integer NOT NULL DEFAULT 0
);
""");
        return db;
    }

    private async Task<long> ScalarAsync(string sql, Guid eventId)
    {
        await using var c = new NpgsqlConnection(Postgres);
        await c.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, c);
        cmd.Parameters.AddWithValue("id", eventId);
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    private static async Task AppendCommittedAsync(CrmDbContext db, Guid eventId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync(
            "INSERT INTO crm.crm_realtime_pilot_test_effects(id, applied_count) VALUES ({0}, 0)",
            eventId);
        await CrmRealtimeOutboxWriter.AppendAsync(db, eventId, Envelope(eventId));
        await tx.CommitAsync();
    }

    private static async Task ApplyProjection(
        NpgsqlConnection connection, NpgsqlTransaction transaction,
        JsonElement envelope, CancellationToken ct)
    {
        var id = Guid.Parse(envelope.GetProperty("aggregateId").GetString()!);
        await using var cmd = new NpgsqlCommand("""
UPDATE crm.crm_realtime_pilot_test_effects
SET applied_count = applied_count + 1 WHERE id = @id;
""", connection, transaction);
        cmd.Parameters.AddWithValue("id", id);
        Assert.AreEqual(1, await cmd.ExecuteNonQueryAsync(ct));
    }

    private sealed class FailureWriter : ICrmRealtimeStreamWriter
    {
        public Task<string> AddAsync(string stream, Guid eventId, string envelope, CancellationToken ct)
            => throw new RedisConnectionException(ConnectionFailureType.UnableToConnect,
                "simulated Redis outage - no data removed from PostgreSQL");
    }

    [TestMethod]
    public async Task One_thousand_commits_yield_one_thousand_logical_events_and_idempotent_replay()
    {
        await using var db = await OpenAsync();
        using var redis = await ConnectionMultiplexer.ConnectAsync(Redis);
        var database = redis.GetDatabase();
        var ids = new HashSet<Guid>();
        for (var i = 0; i < 1000; i++)
        {
            var id = Guid.NewGuid();
            ids.Add(id);
            await AppendCommittedAsync(db, id);
        }

        // Isolate this acceptance's consumer group from unrelated CI tests
        // without changing the production stream configured by the writer.
        var stream = "dhole.crm.realtime.f2ci." + Guid.NewGuid().ToString("N");
        await using (var acceptanceConnection = new NpgsqlConnection(Postgres))
        {
            await acceptanceConnection.OpenAsync();
            await using var command = new NpgsqlCommand("""
UPDATE crm.crm_realtime_outbox
SET stream_name = @stream WHERE event_id = ANY(@ids);
""", acceptanceConnection);
            command.Parameters.AddWithValue("stream", stream);
            command.Parameters.AddWithValue("ids", ids.ToArray());
            Assert.AreEqual(1000, await command.ExecuteNonQueryAsync());
        }

        var processor = new CrmRealtimeOutboxProcessor(Postgres,
            new CrmRedisRealtimeStreamWriter(database), NullLogger.Instance);
        var published = 0;
        for (var i = 0; i < 20 && published < 1000; i++)
        {
            var batch = await processor.DispatchOnceAsync(100);
            published += batch.Published;
            Assert.AreEqual(0, batch.DeadLettered);
            Assert.AreEqual(0, batch.Retried);
            if (batch.Claimed == 0) break;
        }
        Assert.AreEqual(1000, published, "All 1000 committed events must publish.");

        var group = "crm-f2-ci-" + Guid.NewGuid().ToString("N");
        var inbox = new CrmRealtimeInboxStore(Postgres);
        var consumer = new CrmRealtimeInboxConsumer(database, inbox,
            stream, group, "stable-consumer");
        var acknowledged = 0;
        for (var i = 0; i < 20 && acknowledged < 1000; i++)
        {
            var n = await consumer.ConsumeOnceAsync(ApplyProjection, 100);
            acknowledged += n;
            if (n == 0) break;
        }
        Assert.AreEqual(1000, acknowledged, "All 1000 entries must be ACKed after commit.");

        // Duplicate publishing after PostgreSQL crash-after-XADD is allowed.
        // The same event ID must NOT run the projection twice.
        foreach (var id in ids.Take(100))
            await database.StreamAddAsync(stream, new[]
            {
                new NameValueEntry("event_id", id.ToString("D")),
                new NameValueEntry("event_type", "crm.account.updated.v1"),
                new NameValueEntry("payload_json", Envelope(id))
            });
        var duplicatesAcked = 0;
        for (var i = 0; i < 5 && duplicatesAcked < 100; i++)
            duplicatesAcked += await consumer.ConsumeOnceAsync(ApplyProjection, 100);
        Assert.AreEqual(100, duplicatesAcked);

        await using var connection = new NpgsqlConnection(Postgres);
        await connection.OpenAsync();
        await using var query = new NpgsqlCommand("""
SELECT count(*) FILTER (WHERE o.status = 'Published') AS published,
       count(*) FILTER (WHERE e.applied_count = 1) AS exactly_once,
       count(*) FILTER (WHERE i.event_id IS NOT NULL) AS inbox
FROM crm.crm_realtime_outbox o
JOIN crm.crm_realtime_pilot_test_effects e ON e.id = o.event_id
LEFT JOIN crm.crm_realtime_inbox i ON i.event_id = o.event_id AND i.consumer_name = @group
WHERE o.event_id = ANY(@ids);
""", connection);
        query.Parameters.AddWithValue("ids", ids.ToArray());
        query.Parameters.AddWithValue("group", group);
        await using var reader = await query.ExecuteReaderAsync();
        Assert.IsTrue(await reader.ReadAsync());
        Assert.AreEqual(1000L, reader.GetInt64(0));
        Assert.AreEqual(1000L, reader.GetInt64(1));
        Assert.AreEqual(1000L, reader.GetInt64(2));
    }

    [TestMethod]
    public async Task Rolled_back_business_write_never_produces_an_outbox_event()
    {
        await using var db = await OpenAsync();
        var eventId = Guid.NewGuid();
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            await db.Database.ExecuteSqlRawAsync(
                "INSERT INTO crm.crm_realtime_pilot_test_effects(id, applied_count) VALUES ({0},0)", eventId);
            await CrmRealtimeOutboxWriter.AppendAsync(db, eventId, Envelope(eventId));
            await tx.RollbackAsync();
        }
        Assert.AreEqual(0L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_outbox WHERE event_id=@id", eventId));
        Assert.AreEqual(0L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", eventId));
    }

    [TestMethod]
    public async Task Writing_without_explicit_business_transaction_is_forbidden()
    {
        await using var db = await OpenAsync();
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            CrmRealtimeOutboxWriter.AppendAsync(db, Guid.NewGuid(), Envelope(Guid.NewGuid())));
    }

    [TestMethod]
    public async Task Redis_failure_does_not_undo_committed_business_state_and_can_retry()
    {
        await using var db = await OpenAsync();
        var id = Guid.NewGuid();
        await AppendCommittedAsync(db, id);
        var failing = new CrmRealtimeOutboxProcessor(Postgres, new FailureWriter(), NullLogger.Instance);
        var first = await failing.DispatchOnceAsync(1);
        Assert.AreEqual(1, first.Retried);
        Assert.AreEqual(0, first.Published);
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", id));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_outbox WHERE event_id=@id AND status='Pending'", id));
        await db.Database.ExecuteSqlRawAsync(
            "UPDATE crm.crm_realtime_outbox SET next_attempt_at = now() WHERE event_id = {0}", id);
        using var redis = await ConnectionMultiplexer.ConnectAsync(Redis);
        var retrying = new CrmRealtimeOutboxProcessor(Postgres,
            new CrmRedisRealtimeStreamWriter(redis.GetDatabase()), NullLogger.Instance);
        var result = await retrying.DispatchOnceAsync(1);
        Assert.AreEqual(1, result.Published);
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_outbox WHERE event_id=@id AND status='Published'", id));
    }

    [TestMethod]
    public async Task Failing_delivery_after_five_attempts_is_durable_deadletter()
    {
        await using var db = await OpenAsync();
        var id = Guid.NewGuid();
        await AppendCommittedAsync(db, id);
        var failing = new CrmRealtimeOutboxProcessor(Postgres, new FailureWriter(), NullLogger.Instance);
        for (var i = 0; i < 5; i++)
        {
            var result = await failing.DispatchOnceAsync(1);
            Assert.AreEqual(1, i == 4 ? result.DeadLettered : result.Retried);
            await db.Database.ExecuteSqlRawAsync(
                "UPDATE crm.crm_realtime_outbox SET next_attempt_at = now() WHERE event_id = {0}", id);
        }
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_outbox WHERE event_id=@id AND status='DeadLetter' AND attempt_count=5", id));
    }

    [TestMethod]
    public async Task Redis_pending_entry_replayed_after_commit_before_ack_does_not_repeat_effect()
    {
        await using var db = await OpenAsync();
        using var redis = await ConnectionMultiplexer.ConnectAsync(Redis);
        var cache = redis.GetDatabase();
        var id = Guid.NewGuid();
        await AppendCommittedAsync(db, id);
        // Consume the committed producer outbox so no pending entries pollute
        // the 1000-event acceptance test regardless of MSTest ordering.
        var publisher = new CrmRealtimeOutboxProcessor(Postgres,
            new CrmRedisRealtimeStreamWriter(cache), NullLogger.Instance);
        Assert.AreEqual(1, (await publisher.DispatchOnceAsync(1)).Published);
        var group = "crm-f2-replay-" + Guid.NewGuid().ToString("N");
        var stream = CrmRealtimeOutboxWriter.CrmStream;
        var payload = Envelope(id);
        await cache.StreamAddAsync(stream, new[] {
            new NameValueEntry("event_id", id.ToString("D")),
            new NameValueEntry("event_type", "crm.account.updated.v1"),
            new NameValueEntry("payload_json", payload)
        });
        await cache.StreamCreateConsumerGroupAsync(stream, group, "$", createStream: true);
        // Simulate: effect and Inbox COMMIT succeed, process dies BEFORE XACK.
        await cache.StreamAddAsync(stream, new[] {
            new NameValueEntry("event_id", id.ToString("D")),
            new NameValueEntry("event_type", "crm.account.updated.v1"),
            new NameValueEntry("payload_json", payload)
        });
        var delivery = await cache.StreamReadGroupAsync(stream, group, "stable-consumer", ">", 1);
        Assert.HasCount(1, delivery, "Expected one pending stream delivery.");
        var inbox = new CrmRealtimeInboxStore(Postgres);
        Assert.IsTrue(await inbox.ApplyOnceAsync(id, group,
            async (connection, tx, ct) => {
                using var doc = JsonDocument.Parse(payload);
                await ApplyProjection(connection, tx, doc.RootElement, ct);
            }));
        // No XACK. Stable consumer must read its own pending and dedupe.
        var consumer = new CrmRealtimeInboxConsumer(cache, inbox, stream, group, "stable-consumer");
        Assert.AreEqual(1, await consumer.ConsumeOnceAsync(ApplyProjection, 100));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT applied_count FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", id));
    }
    [TestMethod]
    public async Task Lost_Redis_stream_can_republish_Postgres_events_without_duplicate_projection()
    {
        await using var db = await OpenAsync();
        using var connection = await ConnectionMultiplexer.ConnectAsync(Redis);
        var redis = connection.GetDatabase();
        var eventId = Guid.NewGuid();
        var stream = "dhole.crm.realtime.f2loss." + Guid.NewGuid().ToString("N");
        var group = "crm-f2-loss-" + Guid.NewGuid().ToString("N");
        await AppendCommittedAsync(db, eventId);
        await db.Database.ExecuteSqlRawAsync(
            "UPDATE crm.crm_realtime_outbox SET stream_name = {0} WHERE event_id = {1}", stream, eventId);
        var publisher = new CrmRealtimeOutboxProcessor(Postgres,
            new CrmRedisRealtimeStreamWriter(redis), NullLogger.Instance);
        Assert.AreEqual(1, (await publisher.DispatchOnceAsync(1)).Published);

        var inbox = new CrmRealtimeInboxStore(Postgres);
        var initial = new CrmRealtimeInboxConsumer(redis, inbox, stream, group, "stable-consumer");
        Assert.AreEqual(1, await initial.ConsumeOnceAsync(ApplyProjection));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT applied_count FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", eventId));

        // Simulate complete loss of Redis Stream and consumer group after
        // PostgreSQL marked the event Published. Database Outbox survives.
        Assert.IsTrue(await redis.KeyDeleteAsync(stream));
        var recovery = new CrmRealtimeOutboxRecovery(Postgres);
        var since = DateTimeOffset.UtcNow.AddMinutes(-10);
        var until = DateTimeOffset.UtcNow.AddMinutes(10);
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            recovery.RequeuePublishedWindowAsync(stream, since, until,
                "CI-approval-rejected", explicitlyApproved: false));
        Assert.AreEqual(1, await recovery.RequeuePublishedWindowAsync(stream, since, until,
            "CI-approved-redis-loss", explicitlyApproved: true));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT replay_count FROM crm.crm_realtime_outbox WHERE event_id=@id", eventId));

        Assert.AreEqual(1, (await publisher.DispatchOnceAsync(1)).Published);
        var recovered = new CrmRealtimeInboxConsumer(redis, inbox, stream, group, "stable-consumer");
        Assert.AreEqual(1, await recovered.ConsumeOnceAsync(ApplyProjection));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT applied_count FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", eventId));
    }

    [TestMethod]
    public async Task Abandoned_consumer_pending_entry_is_reclaimed_by_new_worker()
    {
        await using var db = await OpenAsync();
        using var connection = await ConnectionMultiplexer.ConnectAsync(Redis);
        var redis = connection.GetDatabase();
        var eventId = Guid.NewGuid();
        var stream = "dhole.crm.realtime.f2claim." + Guid.NewGuid().ToString("N");
        var group = "crm-f2-claim-" + Guid.NewGuid().ToString("N");
        await AppendCommittedAsync(db, eventId);
        await db.Database.ExecuteSqlRawAsync(
            "UPDATE crm.crm_realtime_outbox SET stream_name = {0} WHERE event_id = {1}", stream, eventId);
        var publisher = new CrmRealtimeOutboxProcessor(Postgres,
            new CrmRedisRealtimeStreamWriter(redis), NullLogger.Instance);
        Assert.AreEqual(1, (await publisher.DispatchOnceAsync(1)).Published);

        await redis.StreamCreateConsumerGroupAsync(stream, group, "0-0", createStream: true);
        // The former worker reads the event but dies before DB commit or XACK.
        var pending = await redis.StreamReadGroupAsync(stream, group, "dead-worker", ">", 1);
        Assert.HasCount(1, pending);
        var inbox = new CrmRealtimeInboxStore(Postgres);
        var replacement = new CrmRealtimeInboxConsumer(redis, inbox, stream, group, "replacement-worker");
        // Zero idle is ONLY for deterministic test; default in production is 30s.
        Assert.AreEqual(1, await replacement.ConsumeOnceAsync(ApplyProjection,
            count: 100, pendingMinIdleMs: 0));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT applied_count FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", eventId));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_inbox WHERE event_id=@id", eventId));
    }

    [TestMethod]
    public async Task Producer_rejects_sensitive_fields_nested_inside_minimal_payload()
    {
        await using var db = await OpenAsync();
        var eventId = Guid.NewGuid();
        var bad = Envelope(eventId).Replace(
            "\"changedFields\":[\"status\"]",
            "\"changedFields\":[\"status\"],\"email\":\"private@example.invalid\"",
            StringComparison.Ordinal);
        await using var tx = await db.Database.BeginTransactionAsync();
        await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
            CrmRealtimeOutboxWriter.AppendAsync(db, eventId, bad));
        await tx.RollbackAsync();
        Assert.AreEqual(0L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_outbox WHERE event_id=@id", eventId));
    }

    [TestMethod]
    public async Task Producer_rejects_missing_version_contract_inside_business_transaction()
    {
        await using var db = await OpenAsync();
        var eventId = Guid.NewGuid();
        var bad = Envelope(eventId).Replace(
            "\"schemaVersion\":1", "\"schemaVersion\":0", StringComparison.Ordinal);
        await using var tx = await db.Database.BeginTransactionAsync();
        await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
            CrmRealtimeOutboxWriter.AppendAsync(db, eventId, bad));
        await tx.RollbackAsync();
        Assert.AreEqual(0L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_outbox WHERE event_id=@id", eventId));
    }

    [TestMethod]
    public async Task Http_mutation_commits_with_durable_outbox_even_while_realtime_publisher_fails()
    {
        // Real PostgreSQL + real ASP.NET TestServer HTTP pipeline; Redis writer
        // deliberately fails at the transport boundary. This proves isolation
        // for the pilot's HTTP write, not unmodified CRM business endpoints.
        await using var prepared = await OpenAsync();
        var id = Guid.NewGuid();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        await using var app = builder.Build();
        app.MapPost("/f2/commit", async () =>
        {
            await using var db = await OpenAsync();
            await AppendCommittedAsync(db, id);
            return Microsoft.AspNetCore.Http.Results.StatusCode(201);
        });
        app.MapGet("/f2/read", async () =>
        {
            var exists = await ScalarAsync(
                "SELECT count(*) FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", id);
            return Microsoft.AspNetCore.Http.Results.StatusCode(exists == 1 ? 200 : 404);
        });
        await app.StartAsync();
        using var client = app.GetTestClient();
        var response = await client.PostAsync("/f2/commit",
            new StringContent("{}"));
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        var failing = new CrmRealtimeOutboxProcessor(
            Postgres, new FailureWriter(), NullLogger.Instance);
        var result = await failing.DispatchOnceAsync(1);
        Assert.AreEqual(1, result.Retried);
        Assert.AreEqual(HttpStatusCode.OK,
            (await client.GetAsync("/f2/read")).StatusCode);
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_outbox WHERE event_id=@id AND status='Pending'", id));
        Assert.AreEqual(1L, await ScalarAsync(
            "SELECT count(*) FROM crm.crm_realtime_pilot_test_effects WHERE id=@id", id));
    }


    [TestMethod]
    public void F5_CRM_pilot_requires_all_release_flags_and_matching_release_id()
    {
        var flags = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["Features:UniversalRealtimeEnabled"] = "true",
                ["Realtime:Outbox:Enabled"] = "true",
                ["Realtime:BatchApproved"] = "false",
                ["Realtime:ReleaseId"] = CrmAccountRealtimeCommit.ReleaseId
            }).Build();
        Assert.IsFalse(CrmAccountRealtimeCommit.IsEnabled(flags),
            "F5 candidate must remain OFF without formal batch approval.");
        flags["Realtime:BatchApproved"] = "true";
        Assert.IsTrue(CrmAccountRealtimeCommit.IsEnabled(flags));
        flags["Realtime:ReleaseId"] = "unexpected-release";
        Assert.IsFalse(CrmAccountRealtimeCommit.IsEnabled(flags),
            "A different release must never activate this pilot.");
        flags["Realtime:ReleaseId"] = CrmAccountRealtimeCommit.ReleaseId;
        flags["Realtime:Outbox:Enabled"] = "false";
        Assert.IsFalse(CrmAccountRealtimeCommit.IsEnabled(flags));
    }

    [TestMethod]
    public async Task F5_real_CRM_account_updates_commit_20_versions_and_exactly_20_outbox_events()
    {
        await using var db = await OpenAsync();
        var actor = Guid.NewGuid();
        var account = new Account
        {
            DisplayName = "Realtime CRM account 0",
            LegalName = "Realtime CRM account",
            ExecutiveUserId = actor,
            CreatedByUserId = actor,
            CategoryType = "CUSTOMER",
            CategoryCode = "D"
        };
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        for (var iteration = 1; iteration <= 20; iteration++)
        {
            var current = await db.Accounts.SingleAsync(x => x.Id == account.Id);
            current.DisplayName = $"Realtime CRM account {iteration}";
            current.RowVersion++;
            current.UpdatedAt = DateTime.UtcNow;
            current.UpdatedByUserId = actor;
            await CrmAccountRealtimeCommit.PersistUpdatedAccountAsync(
                db, current, $"f5-account-{iteration}");
            db.ChangeTracker.Clear();
        }

        var readBack = await db.Accounts.AsNoTracking().SingleAsync(x => x.Id == account.Id);
        Assert.AreEqual("Realtime CRM account 20", readBack.DisplayName);
        Assert.AreEqual(21L, readBack.RowVersion);
        Assert.AreEqual(20L, await ScalarAsync("""
SELECT count(*) FROM crm.crm_realtime_outbox
WHERE (envelope_json->>'aggregateId')::uuid = @id
  AND envelope_json->>'eventType' = 'crm.account.updated.v1'
  AND envelope_json->>'audienceRef' = 'crm:account:' || @id::text;
""", account.Id));
        Assert.AreEqual(20L, await ScalarAsync("""
SELECT count(*) FROM crm.crm_account_change_history
WHERE account_id = @id AND action_code = 'UPDATED';
""", account.Id));
        Assert.AreEqual(20L, await ScalarAsync("""
SELECT count(DISTINCT (envelope_json->>'aggregateVersion'))
FROM crm.crm_realtime_outbox
WHERE (envelope_json->>'aggregateId')::uuid = @id;
""", account.Id));
    }

}
