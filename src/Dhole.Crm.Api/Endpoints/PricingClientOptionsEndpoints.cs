using Dhole.Crm.Infrastructure.Persistence;
using Dhole.Crm.Infrastructure.References;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Crm.Api.Endpoints;

// A single, permission-filtered picker for Pricing; do not query Auth directly from Web.
internal static class PricingClientOptionsEndpoints
{
    private sealed class OptionRow
    {
        public string Kind { get; init; } = "";
        public Guid Id { get; init; }
        public string DisplayName { get; init; } = "";
        public string LegalName { get; init; } = "";
        public string? TaxId { get; init; }
        public Guid? CountryId { get; init; }
        public Guid ExecutiveUserId { get; init; }
        public bool IsCastroFallasExecutive { get; init; }
    }

    public static RouteGroupBuilder MapPricingClientOptions(this RouteGroupBuilder group)
    {
        group.MapGet("/pricing-client-options", List);
        group.MapGet("/operations/accounts/{accountId:guid}", OperationsAccount);
        group.MapGet("/operations/accounts/{accountId:guid}/contacts", OperationsContacts);
        group.MapGet("/operations/customer-options", CustomerOptions);
        group.MapGet("/operations/customer-options/{accountId:guid}", VerifyCustomer);

        return group;
    }

    private static IQueryable<Dhole.Crm.Domain.Account> OperationalAccounts(CrmDbContext db, HttpContext http) =>
        CrmAccess.Scope(http, "operations.crm.account.select")
            ? db.Accounts.Where(a => a.ArchivedAt == null && a.Status == "Active")
            : CrmAccess.VisibleAccounts(db, http);

    private static bool CanSelectCustomer(HttpContext http) =>
        CrmAccess.Scope(http, "operations.crm.account.select") &&
        (CrmAccess.Scope(http, "operations.case.change-account") ||
         CrmAccess.Scope(http, "operations.case.change-division"));

    // Only operationally selectable active accounts; a division always belongs to
    // exactly one account. Search and validation use the same authorized query.
    private static async Task<IResult> CustomerOptions(CrmDbContext db, HttpContext http,
        string? q, Guid? divisionId, int? page, int? pageSize, CancellationToken ct)
    {
        if (!CanSelectCustomer(http)) return CrmAccess.Denied();
        if (q?.Length > 220 || divisionId == Guid.Empty) return Results.BadRequest();
        var accounts = OperationalAccounts(db, http).AsNoTracking();
        var divisions = db.Set<Dhole.Crm.Domain.AccountDivision>().AsNoTracking().Where(d => d.IsActive);
        if (divisionId.HasValue)
            accounts = accounts.Where(a => divisions.Any(d => d.AccountId == a.Id && d.Id == divisionId));
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLowerInvariant();
            var isId = Guid.TryParse(q, out var id);
            accounts = accounts.Where(a => a.DisplayName.ToLower().Contains(term) ||
                a.LegalName.ToLower().Contains(term) || (a.TaxId != null && a.TaxId.ToLower().Contains(term)) ||
                (isId && a.Id == id) ||
                divisions.Any(d => d.AccountId == a.Id && d.Name.ToLower().Contains(term)));
        }
        var limit = Math.Clamp(pageSize ?? 25, 1, 100);
        var current = Math.Clamp(page ?? 1, 1, 100000);
        var total = await accounts.CountAsync(ct);
        var rows = await accounts.OrderBy(a => a.DisplayName).ThenBy(a => a.Id)
            .Skip((current - 1) * limit).Take(limit)
            .Select(a => new { a.Id, a.DisplayName, a.LegalName, a.TaxId }).ToArrayAsync(ct);
        var ids = rows.Select(a => a.Id).ToArray();
        var available = await divisions.Where(d => ids.Contains(d.AccountId))
            .OrderBy(d => d.Name).Select(d => new { d.Id, d.AccountId, d.Name }).ToArrayAsync(ct);
        return Results.Ok(new { total, page = current, pageSize = limit,
            items = rows.Select(a => new { a.Id, a.DisplayName, a.LegalName, a.TaxId,
                divisions = available.Where(d => d.AccountId == a.Id && (!divisionId.HasValue || d.Id == divisionId)) }) });
    }

    private static async Task<IResult> VerifyCustomer(Guid accountId, Guid? divisionId,
        CrmDbContext db, HttpContext http, CancellationToken ct)
    {
        if (!CanSelectCustomer(http) || !CrmAccess.Scope(http, "operations.crm.contact.read")) return CrmAccess.Denied();
        if (accountId == Guid.Empty || divisionId == Guid.Empty) return Results.BadRequest();
        var account = await OperationalAccounts(db, http).AsNoTracking().Where(a => a.Id == accountId)
            .Select(a => new { a.Id, a.DisplayName }).SingleOrDefaultAsync(ct);
        if (account is null) return Results.NotFound(new { code = "CRM_ACCOUNT_NOT_AVAILABLE" });
        var available = db.Set<Dhole.Crm.Domain.AccountDivision>().AsNoTracking()
            .Where(d => d.AccountId == accountId && d.IsActive);
        var division = divisionId.HasValue
            ? await available.Where(d => d.Id == divisionId.Value)
                .Select(d => new { d.Id, d.Name }).SingleOrDefaultAsync(ct)
            : null;
        if (divisionId.HasValue && division is null)
            return Results.BadRequest(new { code = "CRM_DIVISION_NOT_AVAILABLE" });
        // A general account without a division remains valid, including historical cases.
        // Return canonical identity and explicitly attest the requested combination.
        var memberships = db.Set<Dhole.Crm.Domain.AccountDivisionContact>().AsNoTracking();
        var contactIds = await (from link in db.AccountContacts.AsNoTracking()
            join contact in db.Contacts.AsNoTracking() on link.ContactId equals contact.Id
            where link.AccountId == accountId && link.ActiveTo == null && link.IsOperationsContact &&
                contact.ArchivedAt == null && contact.Status == "Active" &&
                (!divisionId.HasValue || !memberships.Any(m => m.AccountId == accountId && m.ContactId == contact.Id) ||
                 memberships.Any(m => m.AccountId == accountId && m.ContactId == contact.Id && m.DivisionId == divisionId))
            select contact.Id).ToArrayAsync(ct);
        return Results.Ok(new { accountId = account.Id, accountName = account.DisplayName,
            divisionId = division?.Id, divisionName = division?.Name, contactIds });
    }

    private static async Task<IResult> OperationsAccount(Guid accountId, CrmDbContext db, HttpContext http,
        IAuthReferenceService auth, CancellationToken ct)
    {
        if (!CrmAccess.Scope(http, "operations.crm.account.select") && !CrmDataEndpoints.HasRead(http, "account"))
            return CrmAccess.Denied();
        var account = await OperationalAccounts(db, http).AsNoTracking().Where(a => a.Id == accountId)
            .Select(a => new { a.Id, a.DisplayName, a.LegalName, a.CountryId, a.ExecutiveUserId, a.IsCastroFallasExecutive })
            .SingleOrDefaultAsync(ct);
        if (account is null) return Results.NotFound();
        var executive = account.IsCastroFallasExecutive ? "Castro Fallas"
            : (await auth.GetActiveAsync(account.ExecutiveUserId, ct))?.DisplayName;
        return Results.Ok(new { account.Id, account.DisplayName, account.LegalName, account.CountryId,
            account.ExecutiveUserId, account.IsCastroFallasExecutive, executiveName = executive,
            divisions = await AccountDivisionEndpoints.Summaries(accountId, db, ct) });
    }

    private static async Task<IResult> OperationsContacts(Guid accountId, CrmDbContext db, HttpContext http, CancellationToken ct, Guid? divisionId, bool? includeDirectory)
    {
        var scoped = CrmAccess.Scope(http, "operations.crm.account.select") &&
            CrmAccess.Scope(http, "operations.crm.contact.read");
        if (!scoped && !CrmAccess.Scope(http, "crm.contact.read")) return CrmAccess.Denied();
        var accounts = scoped ? OperationalAccounts(db, http) : CrmAccess.VisibleAccounts(db, http);
        if (!await accounts.AnyAsync(a => a.Id == accountId, ct)) return CrmAccess.Denied();
        return await ContactEndpoints.ProjectOperationsContactsAsync(accountId, db, ct, divisionId, includeDirectory == true);
    }

    private static async Task<IResult> List(CrmDbContext db, HttpContext http,
        IAuthReferenceService auth, string? mode, string? q, Guid? selectedClientId, Guid? sellerUserId,
        int? page, int? pageSize, string? originPartyRole, string? selectedPartyIds, bool? includeRoadDocumentAddress, bool? caseFilter, CancellationToken ct)
    {
        if (mode is not ("request" or "create" or "operations"))
            return CrmDataEndpoints.Bad("Invalid pricing client mode");
        var operations = mode == "operations";
        var partyRole = originPartyRole?.Trim().ToLowerInvariant();
        if (partyRole is not null && (!operations || partyRole is not ("shipper" or "consignee" or "notify")))
            return CrmDataEndpoints.Bad("Invalid Origin party role");
        Guid[]? partyIds = null;
        if (selectedPartyIds is not null)
        {
            if (partyRole is null || selectedPartyIds.Length > 1000 || selectedClientId.HasValue)
                return CrmDataEndpoints.Bad("Invalid Origin party selection");
            var tokens = selectedPartyIds.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length is < 1 or > 25 || tokens.Any(token => !Guid.TryParse(token, out var id) || id == Guid.Empty))
                return CrmDataEndpoints.Bad("Invalid Origin party selection");
            partyIds = tokens.Select(Guid.Parse).Distinct().ToArray();
        }
        // Only explicit, role-filtered linked-account lookups may request business addresses.
        // Never expose addresses in the general picker or contact-address directory.
        if (includeRoadDocumentAddress == true && (partyRole is null || partyIds is null))
            return CrmDataEndpoints.Bad("Road document address requires selected Origin parties");
        var operationsSelect = operations && CrmAccess.Scope(http, "operations.crm.account.select");
        var accountsAllowed = operationsSelect || CrmDataEndpoints.HasRead(http, "account");
        var leadsAllowed = !operations && CrmDataEndpoints.HasRead(http, "lead");
        if (!accountsAllowed && !leadsAllowed) return CrmAccess.Denied();
        if (q?.Length > 220) return CrmDataEndpoints.Bad("Search too long");
        var actor = CrmAccess.UserId(http);
        var leadReadAll = CrmAccess.Scope(http, "crm.lead.read-all");
        if (sellerUserId.HasValue && sellerUserId != actor &&
            !CrmAccess.Scope(http, "crm.account.read-all") &&
            !CrmAccess.Scope(http, "crm.lead.read-all"))
            return CrmAccess.Denied();

        var visible = operationsSelect
            ? db.Accounts.Where(a => a.ArchivedAt == null && a.Status == "Active")
            : CrmAccess.VisibleAccounts(db, http);
        if (caseFilter == true)
        {
            if (!operations || partyRole is not null || selectedClientId.HasValue || sellerUserId.HasValue ||
                !CrmAccess.Scope(http, "operations.case.read"))
                return CrmAccess.Denied();

            var candidates = visible.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                candidates = CaseAccountSearch.Apply(candidates, q, CrmDataEndpoints.NormalizeTax(q) ?? "");
            }
            var currentPage = Math.Clamp(page ?? 1, 1, 100000);
            var limit = Math.Clamp(pageSize ?? 25, 1, 100);
            var count = await candidates.CountAsync(ct);
            var items = await candidates.OrderBy(a => a.DisplayName).ThenBy(a => a.Id)
                .Skip((currentPage - 1) * limit).Take(limit)
                .Select(a => new { a.Id, a.DisplayName, a.LegalName, a.TaxId }).ToArrayAsync(ct);
            return Results.Ok(new { items, total = count, page = currentPage, pageSize = limit });
        }
        if (partyRole is not null)
        {
            var token = "," + partyRole + ",";
            visible = visible.Where(a => a.ArchivedAt == null && a.Status == "Active" &&
                a.RelationshipTypeCode != null &&
                ("," + a.RelationshipTypeCode.ToLower().Replace(" ", "") + ",").Contains(token));
            if (partyIds is not null)
                visible = visible.Where(a => partyIds.Contains(a.Id));
        }
        var accounts = visible.AsNoTracking()
            .Where(a => accountsAllowed)
            .Select(a => new OptionRow {
                Kind = "account", Id = a.Id, DisplayName = a.DisplayName,
                LegalName = a.LegalName, TaxId = a.TaxId, CountryId = a.CountryId,
                ExecutiveUserId = a.ExecutiveUserId,
                IsCastroFallasExecutive = a.IsCastroFallasExecutive
            });
        var leads = db.Leads.AsNoTracking()
            .Where(x => leadsAllowed && x.ArchivedAt == null && x.ConvertedAt == null &&
                (leadReadAll || x.ExecutiveUserId == actor))
            .Select(x => new OptionRow {
                Kind = "lead", Id = x.Id, DisplayName = x.CompanyName ?? x.Name,
                LegalName = x.CompanyName ?? x.Name, TaxId = x.TaxId, CountryId = x.CountryId,
                // A lead's operational Auth owner is not its institutional commercial owner.
                // Preserve the flag so Pricing labels Castro Fallas rather than the creator.
                ExecutiveUserId = x.ExecutiveUserId,
                IsCastroFallasExecutive = x.IsCastroFallasExecutive
            });
        var options = accounts.Concat(leads);
        // Quotation editing must re-resolve its linked CRM account/lead by ID.
        // Keep the existing visibility and seller filters: this is not a privileged lookup.
        if (selectedClientId.HasValue)
            options = options.Where(x => x.Id == selectedClientId.Value);
        else if (partyIds is null && !string.IsNullOrWhiteSpace(q))
        {
            var search = q.Trim().ToLowerInvariant();
            options = options.Where(x => x.DisplayName.ToLower().Contains(search) ||
                x.LegalName.ToLower().Contains(search) ||
                (x.TaxId != null && x.TaxId.ToLower().Contains(search)));
        }
        if (sellerUserId.HasValue)
            options = options.Where(x => x.IsCastroFallasExecutive ||
                x.ExecutiveUserId == sellerUserId.Value);

        var p = Math.Clamp(page ?? 1, 1, 100000);
        var size = Math.Clamp(pageSize ?? 25, 1, 100);
        var total = await options.CountAsync(ct);
        var rows = await options.OrderBy(x => x.DisplayName).ThenBy(x => x.Id)
            .Skip((p - 1) * size).Take(size).ToArrayAsync(ct);
        var ids = rows.Where(x => !x.IsCastroFallasExecutive && x.ExecutiveUserId != Guid.Empty)
            .Select(x => x.ExecutiveUserId).Distinct().ToArray();
        var names = await Task.WhenAll(ids.Select(async id =>
        {
            var person = await auth.GetActiveAsync(id, ct);
            return (id, name: person?.DisplayName?.Trim() ?? "Vendedor no disponible");
        }));
        var byId = names.ToDictionary(x => x.id, x => x.name);
        var roadAddresses = new Dictionary<Guid, string>();
        if (includeRoadDocumentAddress == true)
        {
            var accountIds = rows.Where(x => x.Kind == "account").Select(x => x.Id).ToArray();
            var registered = await db.Addresses.AsNoTracking()
                .Where(a => accountIds.Contains(a.AccountId) && a.ContactId == null)
                .Select(a => new { a.AccountId, a.AddressType, a.AddressText, a.Admin3Name, a.Admin2Name,
                    a.Admin1Name, a.PostalCode, a.CountryCode }).ToArrayAsync(ct);
            foreach (var group in registered.GroupBy(a => a.AccountId))
                roadAddresses[group.Key] = Dhole.Crm.Application.RoadDocumentAddressResolver.Resolve(group.Select(a =>
                    (a.AddressType, Dhole.Crm.Application.RoadDocumentAddressResolver.Compose(a.AddressText,
                        a.Admin3Name, a.Admin2Name, a.Admin1Name, a.PostalCode, a.CountryCode))));
        }
        return Results.Ok(new {
            originPartyRole = partyRole,
            items = rows.Select(x => new {
                kind = x.Kind, id = x.Id, displayName = x.DisplayName,
                legalName = x.LegalName, taxId = x.TaxId, countryId = x.CountryId,
                roadDocumentAddress = includeRoadDocumentAddress == true && x.Kind == "account"
                    ? roadAddresses.GetValueOrDefault(x.Id, "") : null,
                executiveUserId = x.ExecutiveUserId,
                isCastroFallasExecutive = x.IsCastroFallasExecutive,
                executiveName = x.IsCastroFallasExecutive ? "Castro Fallas" :
                    byId.GetValueOrDefault(x.ExecutiveUserId, "Vendedor no disponible")
            }), total, page = p, pageSize = size
        });
    }

}
