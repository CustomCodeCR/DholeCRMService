using System.Security.Claims;
using System.Text.Json;
using Dhole.Crm.Api.Endpoints;
using Dhole.Crm.Domain;
using Dhole.Crm.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Crm.IntegrationTests;

[TestClass]
public sealed class FinanceAnalyticsTests
{
    [TestMethod]
    public async Task CreditAnalyticsEnforcesCurrentAccountAccessCurrencyAndStatus()
    {
        var cs=Environment.GetEnvironmentVariable("CRM_TEST_POSTGRES");
        if(string.IsNullOrWhiteSpace(cs)) {Assert.Inconclusive("CRM_TEST_POSTGRES required");return;}
        await using var db=new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(cs).Options);
        await db.Database.MigrateAsync();
        await using var tx=await db.Database.BeginTransactionAsync();
        var actor=Guid.NewGuid();
        Account Make(Guid owner)=>new(){DisplayName="Analytics "+Guid.NewGuid(),LegalName="Analytics",ExecutiveUserId=owner,CreatedByUserId=owner};
        var own=Make(actor);var hidden=Make(Guid.NewGuid());var crc=Make(actor);var pending=Make(actor);
        db.Accounts.AddRange(own,hidden,crc,pending);
        CreditProfile Profile(Account a,string currency,string status)=>new(){AccountId=a.Id,CreatedByUserId=actor,CreditEnabled=true,CreditLimit=123m,CurrencyCode=currency,Status=status,EffectiveFrom=DateTime.UtcNow.AddDays(-1)};
        db.CreditProfiles.AddRange(Profile(own,"USD","Approved"),Profile(hidden,"USD","Approved"),Profile(crc,"CRC","Approved"),Profile(pending,"USD","PendingApproval"));
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        var http=new DefaultHttpContext{User=new ClaimsPrincipal(new ClaimsIdentity([new Claim("user_id",actor.ToString())],"test"))};
        http.Items["crm.effective-scopes"]=new HashSet<string>{"crm.credit.read"};
        var result=await FinanceAnalyticsEndpoints.CreditProfilesAsync(db,http,"USD",1,100,default);
        var value=((IValueHttpResult)result).Value;
        var json=JsonSerializer.SerializeToElement(value,new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.AreEqual(1,json.GetProperty("total").GetInt32());
        var row=json.GetProperty("items")[0];
        Assert.AreEqual(own.Id,row.GetProperty("accountId").GetGuid());
        Assert.AreEqual(123m,row.GetProperty("creditLimit").GetDecimal());
        Assert.IsFalse(row.TryGetProperty("paymentConditions",out _));
        http.Items["crm.effective-scopes"]=new HashSet<string>();
        var denied=await FinanceAnalyticsEndpoints.CreditProfilesAsync(db,http,"USD",1,100,default);
        Assert.AreEqual(403,((IStatusCodeHttpResult)denied).StatusCode);
    }
}
