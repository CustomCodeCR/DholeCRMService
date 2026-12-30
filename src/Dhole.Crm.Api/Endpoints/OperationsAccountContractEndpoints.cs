using Dhole.Crm.Domain;
using Dhole.Crm.Infrastructure.Persistence;
using Dhole.Crm.Infrastructure.References;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Crm.Api.Endpoints;

/// <summary>
/// CRM-owned, read-only, internal acceptance projection. Both routes require
/// a dedicated scoped service credential, or an explicitly configured active
/// service reader during migration. The commercial actor is never the CRM reader.
/// Name recovery never guesses: exactly one active account must match.
/// </summary>
internal static class OperationsAccountContractEndpoints
{
    public static IEndpointRouteBuilder MapOperationsAccountContract(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/internal/crm/operations/accounts/{accountId:guid}", async (
            Guid accountId, HttpContext http, IConfiguration configuration,
            IAuthReferenceService auth, CrmDbContext db, ILoggerFactory loggerFactory, CancellationToken ct) =>
        {
            var denial = await VerifyReaderAsync(http, configuration, auth, loggerFactory, ct);
            if (denial is not null) return denial;
            if (accountId == Guid.Empty) return Results.BadRequest();
            return await ProjectAccountAsync(db, auth, accountId, loggerFactory, ct);
        });

        app.MapGet("/api/internal/crm/operations/account-identity", ResolveIdentityAsync);

        // Only the trusted Operations service can assert the case/account binding after its
        // own case ACL check. Auth still verifies the requesting user's current read scope.
        app.MapGet("/api/internal/crm/operations/accounts/{accountId:guid}/contacts", async (
            Guid accountId, HttpContext http, IConfiguration configuration,
            IAuthReferenceService auth, CrmDbContext db, CancellationToken ct, Guid? divisionId, bool? includeDirectory) =>
        {
            if (!CrmOperationsIntegrationAccessPolicy.HasServiceKey(configuration["Auth:Client:InternalServiceKey"],
                    http.Request.Headers["X-Dhole-Service-Key"].ToString())) return Results.Unauthorized();
            if (!Guid.TryParse(http.Request.Headers["X-Dhole-Operations-Actor"].ToString(), out var actor)
                || actor == Guid.Empty) return Results.Forbid();
            AuthUserReference? user;
            try { user = await auth.GetActiveAsync(actor, ct); }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                return Results.Problem(statusCode: 503, title: "CRM Auth verification unavailable");
            }
            if (user is null || !user.Active ||
                !user.Scopes.Contains("operations.case.read", StringComparer.OrdinalIgnoreCase)) return Results.Forbid();
            if (!await db.Accounts.AsNoTracking().AnyAsync(x => x.Id == accountId && x.ArchivedAt == null, ct))
                return Results.NotFound();
            return await ContactEndpoints.ProjectOperationsContactsAsync(accountId, db, ct, divisionId, includeDirectory == true);
        });

        // Legacy Pricing quotes may contain a saved client name but no CRM
        // account GUID. Recover only when CRM confirms one exact active match.
        // Ambiguous/nonexistent names remain pending; no phantom accounts.
        app.MapGet("/api/internal/crm/operations/accounts/by-name", async (
            string? name, HttpContext http, IConfiguration configuration,
            IAuthReferenceService auth, CrmDbContext db, ILoggerFactory loggerFactory, CancellationToken ct) =>
        {
            var denial = await VerifyReaderAsync(http, configuration, auth, loggerFactory, ct);
            if (denial is not null) return denial;
            var normalized = name?.Trim();
            if (string.IsNullOrWhiteSpace(normalized) || normalized.Length > 200)
                return Results.BadRequest();

            var matches = await db.Accounts.AsNoTracking()
                .Where(a => a.ArchivedAt == null && a.Status == "Active"
                    && a.DisplayName.Trim().ToLower() == normalized.ToLower())
                .Select(a => a.Id)
                .Take(2)
                .ToArrayAsync(ct);
            if (matches.Length == 0) return Results.NotFound();
            if (matches.Length > 1)
                return Results.Conflict(new { code = "CRM_ACCOUNT_NAME_AMBIGUOUS" });
            return await ProjectAccountAsync(db, auth, matches[0], loggerFactory, ct);
        });
        return app;
    }

    private static async Task<IResult> ResolveIdentityAsync(
        Guid? referenceId, Guid? leadId, HttpContext http, IConfiguration configuration,
        IAuthReferenceService auth, CrmDbContext db, ILoggerFactory loggerFactory, CancellationToken ct)
    {
        var denial = await VerifyReaderAsync(http, configuration, auth, loggerFactory, ct);
        if (denial is not null) return denial;

        var reference = referenceId.GetValueOrDefault();
        var lead = leadId.GetValueOrDefault();
        if (reference == Guid.Empty && lead == Guid.Empty)
            return Results.BadRequest(new { code = "CRM_ACCOUNT_REFERENCE_MISSING" });

        var accounts = db.Accounts.AsNoTracking();
        var divisions = db.Set<AccountDivision>().AsNoTracking();
        var conversions = db.Leads.AsNoTracking().Where(x => x.ConvertedAccountId.HasValue);
        var matches = reference == Guid.Empty ? Array.Empty<Guid>() : await accounts.Where(x => x.Id == reference).Select(x => x.Id)
            .Union(divisions.Where(x => x.Id == reference).Select(x => x.AccountId))
            .Union(conversions.Where(x => x.Id == reference).Select(x => x.ConvertedAccountId!.Value))
            .ToArrayAsync(ct);
        Guid? converted = lead == Guid.Empty ? null : await conversions.Where(x => x.Id == lead)
            .Select(x => x.ConvertedAccountId).SingleOrDefaultAsync(ct);
        if (matches.Length > 1 || (matches.Length == 1 && converted.HasValue && matches[0] != converted))
            return Results.Conflict(new { code = "CRM_ACCOUNT_IDENTITY_AMBIGUOUS" });
        if ((reference != Guid.Empty && matches.Length == 0) || (lead != Guid.Empty && !converted.HasValue))
            return Results.NotFound(new { code = "CRM_ACCOUNT_NOT_FOUND" });

        var accountId = matches.Length == 1 ? matches[0] : converted!.Value;
        var accountName = await accounts.Where(x => x.Id == accountId && x.ArchivedAt == null && x.Status == "Active")
            .Select(x => x.DisplayName).SingleOrDefaultAsync(ct);
        if (accountName is null) return Results.NotFound(new { code = "CRM_ACCOUNT_NOT_FOUND" });
        var aliases = await divisions.Where(x => x.AccountId == accountId).Select(x => x.Id)
            .Union(conversions.Where(x => x.ConvertedAccountId == accountId).Select(x => x.Id)).ToArrayAsync(ct);
        http.Response.Headers.CacheControl = "no-store";
        return Results.Ok(new { accountId, accountName, aliases });
    }

    private static async Task<IResult?> VerifyReaderAsync(
        HttpContext http, IConfiguration configuration, IAuthReferenceService auth,
        ILoggerFactory loggerFactory, CancellationToken ct)
    {
        var configuredKey = configuration["OperationsIntegration:Acceptance:Key"];
        var legacyKey = configuration["Auth:Client:InternalServiceKey"];
        var logger = loggerFactory.CreateLogger("Crm.OperationsAcceptance");
        if (!http.Request.Headers.TryGetValue("X-Dhole-Service-Key", out var supplied) || supplied.Count != 1)
            return Results.Unauthorized();

        if (!string.IsNullOrWhiteSpace(configuredKey))
        {
            if (CrmOperationsIntegrationAccessPolicy.HasServiceKey(legacyKey, configuredKey))
                return Unavailable(logger, "CRM_ACCEPTANCE_CREDENTIAL_NOT_DISTINCT",
                    "CRM acceptance service credential must be distinct");
            if (!CrmOperationsIntegrationAccessPolicy.HasServiceKey(configuredKey, supplied[0]))
                return Results.Unauthorized();
            var scoped = CrmOperationsIntegrationAccessPolicy.HasAcceptanceProjectionScope(
                configuration.GetSection("OperationsIntegration:Acceptance:Scopes").GetChildren().Select(item => item.Value));
            logger.LogInformation("Internal acceptance projection: scoped service authorized {Authorized}, path {Path}",
                scoped, http.Request.Path.Value);
            return scoped ? null : Results.StatusCode(StatusCodes.Status403Forbidden);
        }

        // Migration compatibility requires an explicitly configured active service
        // reader. Never use the accepting seller as an authorization fallback.
        if (!CrmOperationsIntegrationAccessPolicy.HasServiceKey(legacyKey, supplied[0]))
            return Results.Unauthorized();
        var configuredReader = configuration["OperationsIntegration:ReaderUserId"];
        if (!Guid.TryParse(configuredReader, out var readerId) || readerId == Guid.Empty)
            return Unavailable(logger, "CRM_ACCEPTANCE_READER_NOT_PROVISIONED",
                "CRM acceptance service reader not provisioned");

        AuthUserReference? reader;
        try
        {
            reader = await auth.GetActiveAsync(readerId, ct);
        }
        catch (Exception error) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("Acceptance reader verification failed: {ErrorType}", error.GetType().Name);
            return Unavailable(logger, "CRM_AUTH_READER_UNAVAILABLE", "CRM Auth reader verification unavailable");
        }
        var authorized = reader is not null && reader.Id == readerId && reader.Active &&
            reader.Scopes.Contains(CrmOperationsIntegrationAccessPolicy.ReaderScope, StringComparer.OrdinalIgnoreCase);
        logger.LogInformation("Internal acceptance account projection: reader {ReaderId}, configured {Configured}, authorized {Authorized}, path {Path}",
            readerId, !string.IsNullOrWhiteSpace(configuredReader), authorized, http.Request.Path.Value);
        return authorized ? null : Results.StatusCode(StatusCodes.Status403Forbidden);
    }

    private static IResult Unavailable(ILogger logger, string code, string title)
    {
        // A machine-readable failure lets the acceptance worker distinguish invalid
        // provisioning from temporary Auth outages without leaking credential values.
        logger.LogWarning("Internal acceptance projection unavailable: {Code}", code);
        return Results.Problem(title: title, statusCode: StatusCodes.Status503ServiceUnavailable,
            extensions: new Dictionary<string, object?> { ["code"] = code });
    }

    private static async Task<IResult> ProjectAccountAsync(
        CrmDbContext db, IAuthReferenceService auth, Guid accountId, ILoggerFactory loggerFactory, CancellationToken ct)
    {
        var account = await db.Accounts.AsNoTracking()
            .Where(a => a.Id == accountId && a.ArchivedAt == null && a.Status == "Active")
            .Select(a => new { a.Id, a.DisplayName, a.ExecutiveUserId,
                a.IsCastroFallasExecutive })
            .SingleOrDefaultAsync(ct);
        if (account is null) return Results.NotFound();
        // Institutional seller identity is independent of the historical accountable
        // owner (which may have left Auth). Do not resolve or invent a seller user.
        if (account.IsCastroFallasExecutive)
            return Results.Ok(new {
                accountId = account.Id,
                accountName = account.DisplayName,
                executiveUserId = account.ExecutiveUserId,
                executiveName = "Castro Fallas",
                institutionalExecutive = true
            });
        if (account.ExecutiveUserId == Guid.Empty)
            return Results.Conflict(new { code = "CRM_EXECUTIVE_UNASSIGNED" });

        AuthUserReference? executive;
        try
        {
            executive = await auth.GetActiveAsync(account.ExecutiveUserId, ct);
        }
        catch (Exception error) when (!ct.IsCancellationRequested)
        {
            var logger = loggerFactory.CreateLogger("Crm.OperationsAcceptance");
            logger.LogWarning("Acceptance executive verification failed: {ErrorType}", error.GetType().Name);
            return Unavailable(logger, "CRM_AUTH_EXECUTIVE_UNAVAILABLE", "CRM Auth executive verification unavailable");
        }
        if (executive is null || !executive.Active || executive.Id != account.ExecutiveUserId)
            return Results.Conflict(new { code = "CRM_EXECUTIVE_INACTIVE" });

        return Results.Ok(new {
            accountId = account.Id,
            accountName = account.DisplayName,
            executiveUserId = account.ExecutiveUserId,
            executiveName = executive.DisplayName,
            institutionalExecutive = account.IsCastroFallasExecutive
        });
    }
}
