using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Dhole.Crm.Api.Endpoints;
using Dhole.Crm.Domain;
using Dhole.Crm.Infrastructure.DependencyInjection;
using Dhole.Crm.Infrastructure.Persistence;
using Dhole.Crm.Infrastructure.References;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Dhole.Crm.IntegrationTests;

[TestClass]
public sealed class CrmLeadLocationGeographyIntegrationTests
{
    private static string Postgres => Environment.GetEnvironmentVariable("CRM_TEST_POSTGRES")
        ?? throw new InvalidOperationException("CRM_TEST_POSTGRES must be a real CI PostgreSQL connection");

    private sealed class F5AuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-F5-CI-Actor", out var raw) ||
                !Guid.TryParse(raw.ToString(), out var actor))
                return Task.FromResult(AuthenticateResult.Fail("CI actor missing"));
            var claims = new[] { new Claim("user_id", actor.ToString("D")) };
            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(
                    new ClaimsIdentity(claims, Scheme.Name)), Scheme.Name)));
        }
    }

    private sealed class F5AuthReferences(Guid owner, Guid reader, Guid forbidden) : IAuthReferenceService
    {
        public Task<AuthUserReference?> GetActiveAsync(Guid id, CancellationToken ct)
        {
            string[]? scopes =
                id == owner ? ["crm.account.update", "crm.account.read", "crm.account.create", "crm.account.archive", "crm.account.assign", "crm.lead.read", "crm.lead.update", "dhole.crm.lead-addresses.view", "dhole.crm.lead-addresses.create", "dhole.crm.lead-addresses.edit"] :
                id == reader ? ["crm.account.read-all", "crm.lead.read-all"] :
                id == forbidden ? ["crm.account.read"] : null;
            return Task.FromResult(scopes is null
                ? null : new AuthUserReference(id, true, scopes));
        }
    }

    private sealed class F5ConfigReferences : IConfigReferenceService
    {
        public Task<bool> IsActiveCountryAsync(Guid id, CancellationToken ct) => Task.FromResult(true);
        public Task<bool> IsCostaRicaCountryAsync(Guid id, CancellationToken ct) => Task.FromResult(false);
        public Task<bool> IsActiveCodeAsync(string group, string code, CancellationToken ct) => Task.FromResult(true);
        public Task<bool> IsActiveCurrencyIsoAsync(string code, CancellationToken ct) => Task.FromResult(true);
        public Task<IReadOnlyList<ActiveCurrencyOption>> GetActiveCurrencyOptionsAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<ActiveCurrencyOption>>([]);
    }

    private static HttpRequestMessage Request(HttpMethod method, string path, Guid actor, object? body = null)
    {
        var msg = new HttpRequestMessage(method, path);
        msg.Headers.Add("X-F5-CI-Actor", actor.ToString("D"));
        if (body is not null) msg.Content = JsonContent.Create(body);
        return msg;
    }

    [TestMethod]
    public async Task Prospect_location_geography_persists_without_map_and_legacy_patch_preserves_it()
    {
        var owner = Guid.NewGuid();
        var lead = new Lead { Name = "Geography " + Guid.NewGuid().ToString("N"), ExecutiveUserId = owner, CreatedByUserId = owner };
        await using (var seed = new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(Postgres).Options))
        {
            await seed.Database.MigrateAsync();
            seed.Leads.Add(lead);
            await seed.SaveChangesAsync();
        }
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> {
            ["ConnectionStrings:Postgres"] = Postgres, ["Features:CrmEnabled"] = "true",
            ["Features:UniversalRealtimeEnabled"] = "true", ["Realtime:Outbox:Enabled"] = "true",
            ["Realtime:BatchApproved"] = "true", ["Realtime:ReleaseId"] = "rt-20261107-01"
        });
        builder.Services.AddCrmInfrastructure();
        builder.Services.AddMemoryCache();
        builder.Services.AddHttpClient();
        builder.Services.AddSingleton<IAuthReferenceService>(new F5AuthReferences(owner, Guid.NewGuid(), Guid.NewGuid()));
        builder.Services.AddSingleton<IConfigReferenceService>(new F5ConfigReferences());
        builder.Services.AddAuthentication("F5-CI").AddScheme<AuthenticationSchemeOptions, F5AuthenticationHandler>("F5-CI", _ => { });
        builder.Services.AddAuthorization();
        await using var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapCrmDataEndpoints();
        await app.StartAsync();
        using var client = app.GetTestClient();
        var country = Guid.NewGuid();
        using var create = Request(HttpMethod.Post, $"/api/crm/leads/{lead.Id:D}/addresses", owner,
            new LeadAddressRequest("WORK", "Oficina", country, "CR", Admin1Code:"1", Admin1Name:"San José", Admin2Code:"02", Admin2Name:"Escazú", Admin3Code:"01", Admin3Name:"Escazú"));
        using var created = await client.SendAsync(create);
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode, await created.Content.ReadAsStringAsync());
        var address = await created.Content.ReadFromJsonAsync<LeadAddress>() ?? throw new InvalidOperationException("Missing address");
        using var patch = Request(HttpMethod.Patch, $"/api/crm/lead-addresses/{address.Id:D}", owner,
            new LeadAddressPatchRequest(address.RowVersion, "WORK", "Oficina nueva", UpdateGeography:true, CountryId:country, CountryCode:"CR", Admin1Code:"1", Admin1Name:"San José", Admin2Code:"02", Admin2Name:"Escazú", Admin3Code:"03", Admin3Name:"San Rafael", PostalCode:"10203"));
        using var patched = await client.SendAsync(patch);
        Assert.AreEqual(HttpStatusCode.OK, patched.StatusCode, await patched.Content.ReadAsStringAsync());
        var updated = await patched.Content.ReadFromJsonAsync<LeadAddress>() ?? throw new InvalidOperationException("Missing address");
        Assert.AreEqual("03", updated.Admin3Code);
        Assert.AreEqual("10203", updated.PostalCode);
        Assert.IsNull(updated.LocationLatitude);
        using var legacy = Request(HttpMethod.Patch, $"/api/crm/lead-addresses/{address.Id:D}", owner,
            new LeadAddressPatchRequest(updated.RowVersion, "WORK", "Señas nuevas"));
        using var saved = await client.SendAsync(legacy);
        Assert.AreEqual(HttpStatusCode.OK, saved.StatusCode, await saved.Content.ReadAsStringAsync());
        using var read = Request(HttpMethod.Get, $"/api/crm/leads/{lead.Id:D}/addresses", owner);
        using var response = await client.SendAsync(read);
        var rows = await response.Content.ReadFromJsonAsync<LeadAddress[]>() ?? [];
        Assert.AreEqual("San Rafael", rows.Single().Admin3Name);
        Assert.AreEqual(country, rows.Single().CountryId!.Value);
    }

}
