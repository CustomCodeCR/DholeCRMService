using Dhole.Crm.Domain;
using Dhole.Crm.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Crm.IntegrationTests;

[TestClass]
public sealed class CrmCaseAccountSearchTests
{
    [TestMethod]
    public async Task SearchMatchesCommercialLegalAndTaxIdentityBeforePagingAndRespectsScope()
    {
        var connection = Environment.GetEnvironmentVariable("CRM_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(connection))
        {
            Assert.Inconclusive("CRM_TEST_POSTGRES required");
            return;
        }
        await using var db = new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(connection).Options);
        await db.Database.MigrateAsync();
        var actor = Guid.NewGuid();
        var client = new Account
        {
            DisplayName = "Comercial José", LegalName = "Razón Jurídica Álvarez",
            TaxId = "3-101-123" + Guid.NewGuid().ToString("N")[..8], ExecutiveUserId = actor, CreatedByUserId = actor
        };
        var other = new Account
        {
            DisplayName = "Comercial José", LegalName = "Razón Jurídica Álvarez",
            ExecutiveUserId = Guid.NewGuid(), CreatedByUserId = Guid.NewGuid()
        };
        db.Accounts.AddRange(client, other);
        await db.SaveChangesAsync();
        var visible = db.Accounts.AsNoTracking().Where(a => a.ExecutiveUserId == actor);
        foreach (var term in new[] { "JOSE", "Juridica", "a\u0301lvarez", "101-123" })
        {
            var tax = term.Replace("-", "").ToUpperInvariant();
            var query = CaseAccountSearch.Apply(visible, term, tax);
            Assert.AreEqual(1, await query.CountAsync());
            Assert.AreEqual(client.Id, await query.OrderBy(a => a.DisplayName).Take(1).Select(a => a.Id).SingleAsync());
        }
    }
}
