using System.Data;
using Dhole.Crm.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Crm.Api.Endpoints;

/// <summary>Live financial data owned by CRM. The parent CRM group refreshes effective scopes
/// from Auth on every request. These endpoints never represent ledger balances or invoices.</summary>
public static class FinanceAnalyticsEndpoints
{
    internal static RouteGroupBuilder MapFinanceAnalytics(this RouteGroupBuilder group)
    {
        group.MapGet("/analytics/credit-profiles", CreditProfilesAsync);
        group.MapGet("/analytics/credit-contracts", CreditContractsAsync);
        return group;
    }

    public static async Task<IResult> CreditProfilesAsync(CrmDbContext db,HttpContext h,
        string? currency,int? page,int? pageSize,CancellationToken ct)
    {
        if(CrmAccess.UserId(h)==Guid.Empty || !CrmAccess.Scope(h,"crm.credit.read"))
            return CrmAccess.Denied();
        if(currency is null || currency.Length!=3 || !currency.All(char.IsAsciiLetterUpper) ||
            !ValidPage(page,pageSize))return CrmDataEndpoints.Bad("Invalid currency or page");
        var n=page??1;var size=pageSize??100;
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead,ct);
        var visible=CrmAccess.VisibleAccounts(db,h).Select(x=>x.Id);
        // Only currently approved, enabled credit. Never sum obsolete versions or mix currencies.
        var query=db.CreditProfiles.AsNoTracking().Where(x=>visible.Contains(x.AccountId) &&
            x.Status=="Approved" && x.CreditEnabled && x.CurrencyCode==currency &&
            x.EffectiveFrom<=DateTime.UtcNow);
        var total=await query.CountAsync(ct);
        var items=await query.OrderBy(x=>x.Id).Skip((n-1)*size).Take(size)
            .Select(x=>new {x.Id,x.AccountId,x.CurrencyCode,x.CreditLimit,x.CreditDays,
                x.MonthlyFinancingPct,x.LateInterestMonthlyPct,x.Status,x.CreditEnabled,
                x.EffectiveFrom,x.ReviewAt,x.ApprovedAt,x.CreatedAt,x.UpdatedAt,x.RowVersion})
            .ToListAsync(ct);
        await tx.CommitAsync(ct);
        h.Response.Headers.CacheControl="no-store";
        return Results.Ok(new {total,page=n,pageSize=size,items});
    }

    public static async Task<IResult> CreditContractsAsync(CrmDbContext db,HttpContext h,
        int? page,int? pageSize,CancellationToken ct)
    {
        if(CrmAccess.UserId(h)==Guid.Empty || !CrmAccess.Scope(h,"crm.contract.read"))
            return CrmAccess.Denied();
        if(!ValidPage(page,pageSize))return CrmDataEndpoints.Bad("Invalid page");
        var n=page??1;var size=pageSize??100;
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead,ct);
        var visible=CrmAccess.VisibleAccounts(db,h).Select(x=>x.Id);
        var query=db.CreditContracts.AsNoTracking().Where(x=>visible.Contains(x.AccountId));
        var total=await query.CountAsync(ct);
        var items=await query.OrderBy(x=>x.Id).Skip((n-1)*size).Take(size)
            .Select(x=>new {x.Id,x.AccountId,x.CreditProfileId,x.Status,x.StartDate,
                x.RenewalDate,x.ExpiryDate,x.AutoRenew,x.CreatedAt,x.UpdatedAt,x.RowVersion})
            .ToListAsync(ct);
        await tx.CommitAsync(ct);
        h.Response.Headers.CacheControl="no-store";
        return Results.Ok(new {total,page=n,pageSize=size,items});
    }

    private static bool ValidPage(int? page,int? size)=>
        (page is null or >=1 and <=1000000) && (size is null or >=1 and <=100);
}
