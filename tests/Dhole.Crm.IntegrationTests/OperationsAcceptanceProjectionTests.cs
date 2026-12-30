using System.Net;
using System.Text.Json;
using Dhole.Crm.Api.Endpoints;
using Dhole.Crm.Domain;
using Dhole.Crm.Infrastructure.Persistence;
using Dhole.Crm.Infrastructure.References;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dhole.Crm.IntegrationTests;

[TestClass]
public sealed class OperationsAcceptanceProjectionTests
{
    private sealed class ExecutiveDirectory(Guid executive) : IAuthReferenceService
    {
        public bool Active { get; set; } = true;
        public Guid Reader { get; set; }
        public string[] ReaderScopes { get; set; } = [];
        public bool ReaderUnavailable { get; set; }
        public bool ExecutiveUnavailable { get; set; }
        public Task<AuthUserReference?> GetActiveAsync(Guid userId, CancellationToken ct)
        {
            if ((userId == executive && ExecutiveUnavailable) || (userId == Reader && ReaderUnavailable))
                return Task.FromException<AuthUserReference?>(new TaskCanceledException("Auth lookup timed out"));
            return Task.FromResult<AuthUserReference?>(userId == executive && Active ? new(userId, true, [], DisplayName: "Executive") :
                userId == Reader && Reader != Guid.Empty ? new(userId, true, ReaderScopes, DisplayName: "Service reader") : null);
        }
    }

    [TestMethod]
    public async Task ScopedTechnicalCallerProjectsExecutiveWithoutSellerPrivileges()
    {
        var connection = Environment.GetEnvironmentVariable("CRM_TEST_POSTGRES")
            ?? throw new InvalidOperationException("CRM_TEST_POSTGRES must be configured");
        var seller = Guid.NewGuid();
        var executive = Guid.NewGuid();
        var account = new Account { DisplayName = "Acceptance " + Guid.NewGuid(), LegalName = "Acceptance test", ExecutiveUserId = executive, CreatedByUserId = seller };
        await using (var db = new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(connection).Options))
        {
            await db.Database.MigrateAsync();
            db.Accounts.Add(account);
            await db.SaveChangesAsync();
        }
        var corporate = new Account { DisplayName = "Institutional " + Guid.NewGuid(), LegalName = "Institutional test",
            ExecutiveUserId = Guid.Empty, CreatedByUserId = seller, IsCastroFallasExecutive = true };
        var formerOwner = new Account { DisplayName = "Institutional former owner " + Guid.NewGuid(), LegalName = "Institutional test",
            ExecutiveUserId = executive, CreatedByUserId = seller, IsCastroFallasExecutive = true };
        await using (var db = new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(connection).Options))
        {
            db.Accounts.AddRange(corporate, formerOwner);
            await db.SaveChangesAsync();
        }
        var division = new AccountDivision { AccountId = account.Id, Name = "Logística", NormalizedName = "LOGÍSTICA" };
        var lead = new Lead { Name = "Converted", ExecutiveUserId = executive, CreatedByUserId = seller,
            ConvertedAccountId = account.Id, ConvertedAt = DateTime.UtcNow };
        var homonym = new Account { DisplayName = account.DisplayName, LegalName = account.LegalName,
            ExecutiveUserId = executive, CreatedByUserId = seller, TaxId = "fixture-" + Guid.NewGuid().ToString("N") };
        await using (var db = new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(connection).Options))
        {
            db.AddRange(division, lead, homonym);
            await db.SaveChangesAsync();
        }
        var directory = new ExecutiveDirectory(executive);
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string,string?> {
            ["Auth:Client:InternalServiceKey"] = "test-shared-key",
            ["OperationsIntegration:Acceptance:Key"] = "test-projection-key",
            ["OperationsIntegration:Acceptance:Scopes:0"] = CrmOperationsIntegrationAccessPolicy.AcceptanceProjectionScope
        });
        builder.Services.AddDbContext<CrmDbContext>(options => options.UseNpgsql(connection));
        builder.Services.AddSingleton<IAuthReferenceService>(directory);
        await using var app = builder.Build();
        app.MapOperationsAccountContract();
        await app.StartAsync();
        using var client = app.GetTestClient();
        async Task<HttpResponseMessage> Query(string? key, Guid? target = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/internal/crm/operations/accounts/{(target ?? account.Id):D}");
            if (key is not null) request.Headers.Add("X-Dhole-Service-Key", key);
            request.Headers.Add("X-Dhole-Accepted-By", seller.ToString("D"));
            return await client.SendAsync(request);
        }
        static async Task AssertUnavailable(HttpResponseMessage result, string code)
        {
            Assert.AreEqual(HttpStatusCode.ServiceUnavailable, result.StatusCode);
            using var problem = JsonDocument.Parse(await result.Content.ReadAsStringAsync());
            Assert.AreEqual(code, problem.RootElement.GetProperty("code").GetString());
        }
        using var missing = await Query(null);
        Assert.AreEqual(HttpStatusCode.Unauthorized, missing.StatusCode);
        using var shared = await Query("test-shared-key");
        Assert.AreEqual(HttpStatusCode.Unauthorized, shared.StatusCode);
        using var valid = await Query("test-projection-key");
        Assert.AreEqual(HttpStatusCode.OK, valid.StatusCode);
        using var body = JsonDocument.Parse(await valid.Content.ReadAsStringAsync());
        Assert.AreEqual(executive, body.RootElement.GetProperty("executiveUserId").GetGuid());
        async Task<HttpResponseMessage> Identity(Guid reference, Guid convertedLead = default, string? key = "test-projection-key")
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"/api/internal/crm/operations/account-identity?referenceId={reference:D}&leadId={convertedLead:D}");
            if (key is not null) request.Headers.Add("X-Dhole-Service-Key", key);
            return await client.SendAsync(request);
        }
        foreach (var (reference, convertedLead, expected) in new[] {
            (account.Id, Guid.Empty, account.Id), (division.Id, Guid.Empty, account.Id),
            (Guid.Empty, lead.Id, account.Id), (lead.Id, Guid.Empty, account.Id),
            (homonym.Id, Guid.Empty, homonym.Id) })
        {
            using var identity = await Identity(reference, convertedLead);
            Assert.AreEqual(HttpStatusCode.OK, identity.StatusCode);
            using var resolved = JsonDocument.Parse(await identity.Content.ReadAsStringAsync());
            Assert.AreEqual(expected, resolved.RootElement.GetProperty("accountId").GetGuid());
        }
        using var noIdentityKey = await Identity(division.Id, key: null);
        Assert.AreEqual(HttpStatusCode.Unauthorized, noIdentityKey.StatusCode);
        using var ambiguous = await Identity(homonym.Id, lead.Id);
        Assert.AreEqual(HttpStatusCode.Conflict, ambiguous.StatusCode);
        using var missingIdentity = await Identity(Guid.Empty);
        Assert.AreEqual(HttpStatusCode.BadRequest, missingIdentity.StatusCode);
        using var unknown = await Identity(Guid.NewGuid());
        Assert.AreEqual(HttpStatusCode.NotFound, unknown.StatusCode);
        directory.ExecutiveUnavailable = true;
        using var timedOutExecutive = await Query("test-projection-key");
        await AssertUnavailable(timedOutExecutive, "CRM_AUTH_EXECUTIVE_UNAVAILABLE");
        directory.ExecutiveUnavailable = false;
        using var recoveredExecutive = await Query("test-projection-key");
        Assert.AreEqual(HttpStatusCode.OK, recoveredExecutive.StatusCode);
        directory.Active = false;
        using var inactive = await Query("test-projection-key");
        Assert.AreEqual(HttpStatusCode.Conflict, inactive.StatusCode);
        using var conflict = JsonDocument.Parse(await inactive.Content.ReadAsStringAsync());
        Assert.AreEqual("CRM_EXECUTIVE_INACTIVE", conflict.RootElement.GetProperty("code").GetString());
        // Both an unset owner and an inactive historical owner are institutional sellers.
        foreach (var institutional in new[] { corporate, formerOwner })
        {
            using var projected = await Query("test-projection-key", institutional.Id);
            Assert.AreEqual(HttpStatusCode.OK, projected.StatusCode);
            using var projection = JsonDocument.Parse(await projected.Content.ReadAsStringAsync());
            Assert.IsTrue(projection.RootElement.GetProperty("institutionalExecutive").GetBoolean());
            Assert.AreEqual("Castro Fallas", projection.RootElement.GetProperty("executiveName").GetString());
            Assert.AreEqual(institutional.ExecutiveUserId, projection.RootElement.GetProperty("executiveUserId").GetGuid());
        }
        app.Configuration["OperationsIntegration:Acceptance:Scopes:0"] = "crm.account.read-all";
        using var humanScope = await Query("test-projection-key");
        Assert.AreEqual(HttpStatusCode.Forbidden, humanScope.StatusCode);
        directory.Active = true;
        app.Configuration["OperationsIntegration:Acceptance:Key"] = "test-shared-key";
        using var credentialCollision = await Query("test-shared-key");
        await AssertUnavailable(credentialCollision, "CRM_ACCEPTANCE_CREDENTIAL_NOT_DISTINCT");
        app.Configuration["OperationsIntegration:Acceptance:Key"] = "";
        using var noReader = await Query("test-shared-key");
        await AssertUnavailable(noReader, "CRM_ACCEPTANCE_READER_NOT_PROVISIONED");
        directory.Reader = Guid.NewGuid();
        app.Configuration["OperationsIntegration:ReaderUserId"] = directory.Reader.ToString("D");
        directory.ReaderScopes = ["crm.account.read-all"];
        using var broadReader = await Query("test-shared-key");
        Assert.AreEqual(HttpStatusCode.Forbidden, broadReader.StatusCode);
        directory.ReaderScopes = [CrmOperationsIntegrationAccessPolicy.ReaderScope];
        directory.ReaderUnavailable = true;
        using var timedOutReader = await Query("test-shared-key");
        await AssertUnavailable(timedOutReader, "CRM_AUTH_READER_UNAVAILABLE");
        directory.ReaderUnavailable = false;
        using var scopedReader = await Query("test-shared-key");
        Assert.AreEqual(HttpStatusCode.OK, scopedReader.StatusCode);
    }
}
