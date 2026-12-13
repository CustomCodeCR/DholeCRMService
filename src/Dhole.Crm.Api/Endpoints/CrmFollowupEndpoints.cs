using Dhole.Crm.Domain;
using Dhole.Crm.Infrastructure.Persistence;
using Dhole.Crm.Infrastructure.References;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Crm.Api.Endpoints;
public sealed record FollowupPolicyRequest(long? ExpectedVersion,bool Enabled,Guid OwnerUserId,string ChannelStrategy,
    int FrequencyDays,DateTime NextDueAt,string TimezoneId,int ReminderLeadMinutes,DateTime? PausedUntil);
public sealed record FollowupCreateRequest(Guid? AccountId,Guid? LeadId,Guid? OpportunityId,
    Guid AssignedUserId,string Channel,DateTime DueAt,
    string? Subject = null,int? ReminderLeadMinutes = null,string? ReminderChannelStrategy = null,
    DateTime? StartAt = null, IReadOnlyList<Guid>? InviteeUserIds = null);
public sealed record FollowupRescheduleRequest(long ExpectedVersion,DateTime DueAt,string Reason,DateTime? StartAt = null);
// Full-detail editing is versioned and does not silently erase invitees when omitted.
public sealed record FollowupDetailsRequest(long ExpectedVersion,string Subject,
    Guid AssignedUserId,string Channel,DateTime DueAt,DateTime? StartAt,
    int? ReminderLeadMinutes,string? ReminderChannelStrategy,
    IReadOnlyList<Guid>? InviteeUserIds = null);
public sealed record FollowupCompleteRequest(long ExpectedVersion,string Outcome,DateTime? NextFollowupAt);
public sealed record FollowupCancelRequest(long ExpectedVersion,string Reason);
public sealed record FollowupReopenRequest(long ExpectedVersion,string Reason);
public sealed record FollowupInviteesRequest(IReadOnlyList<Guid> UserIds);

internal static class CrmFollowupEndpoints
{
    public static RouteGroupBuilder MapFollowups(this RouteGroupBuilder group)
    {
        group.MapGet("/accounts/{accountId:guid}/followup-policy",GetPolicy).RequireExactCrmScope("dhole.crm.followup-policies.view");
        group.MapPut("/accounts/{accountId:guid}/followup-policy",UpsertPolicy).RequireExactCrmScope("dhole.crm.followup-policies.upsert");
        group.MapGet("/followups",List).RequireExactCrmScope("dhole.crm.followups.view");
        group.MapGet("/followups/{id:guid}",Get).RequireExactCrmScope("dhole.crm.followups.view-detail");
        group.MapGet("/followups/{id:guid}/origin",GetOrigin).RequireExactCrmScope("dhole.crm.followups.view-origin");
        group.MapPost("/followups",Create).RequireExactCrmScope("dhole.crm.followups.create");
        group.MapGet("/followups/{id:guid}/invitees",ListInvitees).RequireExactCrmScope("dhole.crm.followups.view-invitees");
        group.MapPut("/followups/{id:guid}/invitees",ReplaceInvitees).RequireExactCrmScope("dhole.crm.followups.edit-invitees");
        group.MapPut("/followups/{id:guid}/details",UpdateDetails).RequireExactCrmScope("dhole.crm.followups.edit-details");
        group.MapPost("/followups/{id:guid}/reschedule",Reschedule).RequireExactCrmScope("dhole.crm.followups.reschedule");
        group.MapPost("/followups/{id:guid}/complete",Complete).RequireExactCrmScope("dhole.crm.followups.complete");
        group.MapPost("/followups/{id:guid}/reopen",Reopen).RequireExactCrmScope("dhole.crm.followups.reopen");
        group.MapPost("/followups/{id:guid}/cancel",Cancel).RequireExactCrmScope("dhole.crm.followups.cancel");
        group.MapPost("/followups/{id:guid}/archive",Archive).RequireExactCrmScope("dhole.crm.followups.archive");

        group.MapGet("/followups/{id:guid}/history",History).RequireExactCrmScope("dhole.crm.followups.view-history");
        group.MapGet("/followups/{id:guid}/parent-activity",ParentActivity).RequireExactCrmScope("dhole.crm.followups.view-parent-activity");
        group.MapGet("/reminders",ListReminders).RequireExactCrmScope("dhole.crm.reminders.view");
        group.MapGet("/messaging/outbox",ListOutbox).RequireExactCrmScope("dhole.crm.messaging.view-outbox");
        group.MapPost("/reminders/{id:guid}/replay",ReplayUndelivered).RequireExactCrmScope("dhole.crm.reminders.replay");
        return group;
    }
    private static bool Manage(HttpContext h)=>CrmAccess.Scope(h,"crm.followup.manage");
    private static bool Tasks(HttpContext h)=>CrmAccess.Scope(h,"crm.task.manage");
    private static bool CanReadCalendar(HttpContext h)=>Manage(h)||Tasks(h)||
        CrmDataEndpoints.HasRead(h,"activity")||
        CrmAccess.CanManageAgendaAcrossUsers(h)||
        CrmAccess.Scope(h,"crm.account.read-all") ||
        CrmAccess.IsCalendarAdministrator(h);
    private static bool Utc(DateTime dt)=>dt.Kind==DateTimeKind.Utc;
    // El historial legado añade una etiqueta después del identificador del padre.
    private static bool TryActivityOrigin(string? reason,out Guid activityId)
    {
        activityId=Guid.Empty;
        const string prefix="Acuerdo registrado en actividad comercial ";
        const string suffix=" (tarea de bitácora)";
        if(reason is null || !reason.StartsWith(prefix,StringComparison.Ordinal))return false;
        var encoded=reason[prefix.Length..];
        if(encoded.EndsWith(suffix,StringComparison.Ordinal)) encoded=encoded[..^suffix.Length];
        return Guid.TryParse(encoded,out activityId);
    }
    private static async Task<bool> AccountVisible(Guid id,CrmDbContext db,HttpContext h,CancellationToken ct)=>
        await CrmAccess.CanSeeAccount(db,h,id,ct);
    private static Task<bool> IsInvitee(Guid followupId,CrmDbContext db,HttpContext h,CancellationToken ct) =>
        db.FollowupInvitees.AsNoTracking().AnyAsync(x=>x.FollowupId==followupId &&
            x.UserId==CrmAccess.UserId(h),ct);
    private static async Task<bool> HasAccess(Followup x,CrmDbContext db,HttpContext h,CancellationToken ct) =>
        await IsInvitee(x.Id,db,h,ct) ||
        ((!x.AccountId.HasValue || await CrmAccess.CanSeeAccount(db,h,x.AccountId.Value,ct)) &&
        (CrmAccess.CanManageAgendaAcrossUsers(h) ||
         x.AssignedUserId==CrmAccess.UserId(h) ||
         (x.AccountId.HasValue && CrmAccess.Scope(h,"crm.account.read-all")) ||
         (x.LeadId.HasValue && CrmAccess.Scope(h,"crm.lead.read-all")) ||
         (x.OpportunityId.HasValue && CrmAccess.Scope(h,"crm.opportunity.read-all"))));
    // Calendar administrators may view other users' followups but cannot
    // reschedule, cancel or complete them without an existing write grant.
    private static Task<bool> HasCalendarAccess(Followup x,CrmDbContext db,HttpContext h,CancellationToken ct) =>
        CrmAccess.IsCalendarAdministrator(h) ? Task.FromResult(true) : HasAccess(x,db,h,ct);

    private static async Task<IResult> GetPolicy(Guid accountId,CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!(Manage(h)||CrmAccess.IsCalendarAdministrator(h)) ||
            !await CrmAccess.CanSeeCalendarAccount(db,h,accountId,ct))return CrmAccess.Denied();
        var p=await db.AccountFollowupPolicies.AsNoTracking().FirstOrDefaultAsync(x=>x.AccountId==accountId,ct);
        // Absence of a policy is the normal create state, not a broken account.
        return p is null?Results.Json((object?)null):Results.Ok(p);
    }
    private static async Task<IResult> UpsertPolicy(Guid accountId,FollowupPolicyRequest r,
        CrmDbContext db,HttpContext h,IAuthReferenceService auth,CancellationToken ct)
    {
        if(!Manage(h)||!await AccountVisible(accountId,db,h,ct))return CrmAccess.Denied();
        if(r.FrequencyDays is < 1 or > 365||r.ReminderLeadMinutes is < 0 or > 10080||
            !Utc(r.NextDueAt)||(r.PausedUntil.HasValue&&!Utc(r.PausedUntil.Value))||
            r.ChannelStrategy is not ("BOTH" or "SYSTEM" or "EMAIL")||
            string.IsNullOrWhiteSpace(r.TimezoneId)||r.TimezoneId.Length>128)
            return CrmDataEndpoints.Bad("Invalid followup schedule or channel policy");
        try { _=TimeZoneInfo.FindSystemTimeZoneById(r.TimezoneId); }
        catch(TimeZoneNotFoundException){return CrmDataEndpoints.Bad("Unknown timezone");}
        if(r.OwnerUserId==Guid.Empty||await auth.GetActiveAsync(r.OwnerUserId,ct) is null)
            return CrmDataEndpoints.Bad("Owner must be active in Auth");
        var now=DateTime.UtcNow;
        var p=await db.AccountFollowupPolicies.FirstOrDefaultAsync(x=>x.AccountId==accountId,ct);
        if(p is null)
        {
            if(r.ExpectedVersion.HasValue)return CrmDataEndpoints.Conflict("Policy is not yet present");
            p=new AccountFollowupPolicy {AccountId=accountId,CreatedByUserId=CrmAccess.UserId(h)};
            db.AccountFollowupPolicies.Add(p);
        }
        else
        {
            if(r.ExpectedVersion!=p.RowVersion)return CrmDataEndpoints.Conflict("Policy updated concurrently");
            p.RowVersion++;p.UpdatedByUserId=CrmAccess.UserId(h);p.UpdatedAt=now;
        }
        p.Enabled=r.Enabled;p.OwnerUserId=r.OwnerUserId;p.ChannelStrategy=r.ChannelStrategy;
        p.FrequencyDays=r.FrequencyDays;p.NextDueAt=r.NextDueAt;p.TimezoneId=r.TimezoneId;
        p.ReminderLeadMinutes=r.ReminderLeadMinutes;p.PausedUntil=r.PausedUntil;
        var result=await CrmDataEndpoints.Commit(db,ct);
        return result is Microsoft.AspNetCore.Http.HttpResults.Ok?Results.Ok(p):result;
    }
    private static async Task<IResult> List(CrmDbContext db,HttpContext h,Guid? accountId,Guid? leadId,string? status,
        DateTime? from,DateTime? to,Guid? ownerId,int? page,int? pageSize,CancellationToken ct)
    {
        if(!CanReadCalendar(h))return CrmAccess.Denied();
        var visibleAccountIds = CrmAccess.CalendarVisibleAccounts(db,h).Select(a=>a.Id);
        var actor=CrmAccess.UserId(h);
        var inviteeFollowupIds=db.FollowupInvitees.AsNoTracking()
            .Where(x=>x.UserId==actor).Select(x=>x.FollowupId);
        var query=db.Followups.AsNoTracking().Where(x => x.ArchivedAt == null &&
            ((!x.AccountId.HasValue || visibleAccountIds.Contains(x.AccountId.Value)) ||
             inviteeFollowupIds.Contains(x.Id)));
        var accounts=CrmAccess.Scope(h,"crm.account.read-all");
        var leads=CrmAccess.Scope(h,"crm.lead.read-all");
        var opportunities=CrmAccess.Scope(h,"crm.opportunity.read-all");
        if(!CrmAccess.IsCalendarAdministrator(h) && !CrmAccess.CanManageAgendaAcrossUsers(h))
            query=query.Where(x=>x.AssignedUserId==actor || inviteeFollowupIds.Contains(x.Id) ||
                (accounts && x.AccountId!=null) ||
                (leads && x.LeadId!=null) ||
                (opportunities && x.OpportunityId!=null));
        if(ownerId.HasValue)
        {
            if(ownerId.Value!=actor && !CrmAccess.IsCalendarAdministrator(h) &&
                !CrmAccess.CanManageAgendaAcrossUsers(h) &&
                !accounts && !leads && !opportunities)return CrmAccess.Denied();
            query=query.Where(x=>x.AssignedUserId==ownerId.Value);
        }
        if (accountId.HasValue) {
            var groupIds = await AccountGroupAccess.VisibleIdsAsync(db, h, accountId.Value, ct);
            if (groupIds.Length == 0) return CrmAccess.Denied();
            query = query.Where(x => x.AccountId.HasValue && groupIds.Contains(x.AccountId.Value));
        }
        // Prospect calendars only request tasks linked to that lead.
        if(leadId.HasValue)query=query.Where(x=>x.LeadId==leadId);
        if(!string.IsNullOrWhiteSpace(status))query=query.Where(x=>x.Status==status);
        if(from.HasValue)query=query.Where(x=>x.DueAt>=from.Value);
        if(to.HasValue)query=query.Where(x=>(x.StartAt??x.DueAt)<to.Value);
        var n=Math.Max(1,page??1);var s=Math.Clamp(pageSize??25,1,100);var total=await query.CountAsync(ct);
        return Results.Ok(new{total,page=n,pageSize=s,items=await query.OrderBy(x=>x.DueAt)
            .ThenBy(x=>x.Id).Skip((n-1)*s).Take(s).ToListAsync(ct)});
    }
    private static async Task<IResult> Get(Guid id,CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!CanReadCalendar(h))return CrmAccess.Denied();
        var x=await db.Followups.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id && x.ArchivedAt==null,ct);
        return x is null?Results.NotFound():await HasCalendarAccess(x,db,h,ct)?Results.Ok(x):CrmAccess.Denied();
    }


    private static async Task<IResult> ListInvitees(Guid id,CrmDbContext db,
        HttpContext h,CancellationToken ct)
    {
        if(!CanReadCalendar(h))return CrmAccess.Denied();
        var record=await db.Followups.AsNoTracking().FirstOrDefaultAsync(
            f=>f.Id==id && f.ArchivedAt==null,ct);
        if(record is null || !await HasCalendarAccess(record,db,h,ct))return Results.NotFound();
        return Results.Ok(await db.FollowupInvitees.AsNoTracking()
            .Where(i=>i.FollowupId==id).OrderBy(i=>i.CreatedAt).ToListAsync(ct));
    }
    private static async Task<IResult> ReplaceInvitees(Guid id,FollowupInviteesRequest request,
        CrmDbContext db,HttpContext h,IAuthReferenceService auth,CancellationToken ct)
    {
        if(!Manage(h) && !Tasks(h) && !CrmAccess.Scope(h,"crm.activity.create"))
            return CrmAccess.Denied();
        var record=await db.Followups.FirstOrDefaultAsync(f=>f.Id==id && f.ArchivedAt==null,ct);
        if(record is null)return Results.NotFound();
        if(record.AssignedUserId!=CrmAccess.UserId(h) && !CrmAccess.CanManageAgendaAcrossUsers(h))
            return CrmAccess.Denied();
        var requested=(request.UserIds??[]).Distinct().Where(x=>x!=record.AssignedUserId).ToArray();
        if(requested.Length>30 || requested.Any(x=>x==Guid.Empty))
            return CrmDataEndpoints.Bad("Invalid invited users");
        try
        {
            if(!await CrmInviteeDirectoryValidation.AllEligibleAsync(auth,requested,ct))
                return CrmDataEndpoints.Bad("Invitee needs active CRM agenda access");
        }
        catch(HttpRequestException)
        {
            return Results.Problem("No se pudo consultar el directorio Auth de invitados.",statusCode:503);
        }
        catch(OperationCanceledException) when(!ct.IsCancellationRequested)
        {
            return Results.Problem("Tiempo de espera agotado al verificar invitados.",statusCode:503);
        }
        var current=await db.FollowupInvitees.Where(x=>x.FollowupId==id).ToListAsync(ct);
        var old=current.Select(x=>x.UserId).ToHashSet();
        var next=requested.ToHashSet();
        foreach(var removed in current.Where(x=>!next.Contains(x.UserId)))
        {
            db.FollowupInvitees.Remove(removed);
            db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,
                ActorUserId=CrmAccess.UserId(h),Action="Uninvited",
                Reason="Usuario interno: "+removed.UserId,CreatedByUserId=CrmAccess.UserId(h)});
        }
        foreach(var added in requested.Where(x=>!old.Contains(x)))
        {
            var invitation=new FollowupInvitee {
                FollowupId=id,UserId=added,CreatedByUserId=CrmAccess.UserId(h)
            };
            db.FollowupInvitees.Add(invitation);
            if(record.Status is "Pending" or "Overdue")
                await CrmReminderEnqueue.QueueInvitationAsync(db,"Followup",id,
                    invitation.Id,added,record.RowVersion,CrmAccess.UserId(h),ct);
            db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,
                ActorUserId=CrmAccess.UserId(h),Action="Invited",
                Reason="Usuario interno: "+added,CreatedByUserId=CrmAccess.UserId(h)});
            if((record.Status is "Pending" or "Overdue") && record.DueAt>DateTime.UtcNow)
                await CrmReminderEnqueue.QueueAsync(db,"Followup",id,record.AccountId,
                    added,record.RowVersion,record.DueAt,record.ReminderLeadMinutes,
                    record.ReminderChannelStrategy,"crm.followup.reminder.v1",
                    CrmAccess.UserId(h),ct,isInvitee:true);
        }
        var result=await CrmDataEndpoints.Commit(db,ct);
        return result is Microsoft.AspNetCore.Http.HttpResults.Ok
            ? Results.Ok(new {userIds=requested}) : result;
    }

    // Resolve the original activity from the append-only creation history.
    // Only return its title if the caller is also allowed to read the activity.
    private static async Task<IResult> ParentActivity(Guid id,CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!CanReadCalendar(h))return CrmAccess.Denied();
        var followup=await db.Followups.AsNoTracking()
            .FirstOrDefaultAsync(x=>x.Id==id && x.ArchivedAt==null,ct);
        if(followup is null)return Results.NotFound();
        if(!await HasCalendarAccess(followup,db,h,ct))return CrmAccess.Denied();
        // Policy-generated followups have no Activity. Return their authorized
        // account policy context instead of presenting them as unexplained UUIDs.
        // These values describe the current policy, not a historical snapshot.
        if(followup.PolicyId is { } policyId)
        {
            var policy=await db.AccountFollowupPolicies.AsNoTracking()
                .Where(p=>p.Id==policyId && p.AccountId==followup.AccountId)
                .Select(p=>new {
                    p.FrequencyDays,p.TimezoneId,p.ChannelStrategy,
                    p.ReminderLeadMinutes,p.Enabled,p.PausedUntil,p.NextDueAt
                }).FirstOrDefaultAsync(ct);
            return Results.Ok(new {
                activityId=(Guid?)null,sourceType="POLICY",
                policyOccurrenceAt=followup.PolicyOccurrenceAt,policy
            });
        }
        if(!CrmDataEndpoints.HasRead(h,"activity") &&
           !CrmAccess.Scope(h,"crm.bitacora.read") &&
           !CrmAccess.Scope(h,"crm.bitacora.read-all") &&
           !CrmAccess.IsCalendarAdministrator(h))
            return Results.Ok(new{activityId=(Guid?)null,sourceType="UNAVAILABLE"});
        var origins=await db.FollowupHistories.AsNoTracking()
            .Where(x=>x.FollowupId==id && x.Action=="Created")
            .Select(x=>x.Reason).ToListAsync(ct);
        Guid? parentId=followup.OriginActivityId;
        foreach(var origin in origins)
        {
            if(parentId.HasValue)break;
            if(string.IsNullOrWhiteSpace(origin))continue;
            const string fromNote="Acuerdo de observación ";
            if(TryActivityOrigin(origin,out var directId))
            {
                parentId=directId;break;
            }
            if(origin.StartsWith(fromNote,StringComparison.Ordinal) &&
                Guid.TryParse(origin[fromNote.Length..],out var noteId))
            {
                parentId=await db.ActivityNotes.AsNoTracking()
                    .Where(x=>x.Id==noteId).Select(x=>(Guid?)x.ActivityId)
                    .FirstOrDefaultAsync(ct);
                if(parentId.HasValue)break;
            }
        }
        if(!parentId.HasValue)return Results.Ok(new{activityId=(Guid?)null,sourceType="MANUAL"});
        var activity=await db.Activities.AsNoTracking()
            .FirstOrDefaultAsync(x=>x.Id==parentId.Value && x.ArchivedAt==null,ct);
        if(activity is null) return Results.Ok(new{activityId=(Guid?)null});
        if((!CommercialAccess.ActivityOwns(h,activity) && !CrmAccess.IsCalendarAdministrator(h)) ||
           (activity.AccountId.HasValue &&
            !await CrmAccess.CanSeeCalendarAccount(db,h,activity.AccountId.Value,ct)))
            return Results.Ok(new{activityId=(Guid?)null});
        return Results.Ok(new{activityId=(Guid?)activity.Id,activitySubject=activity.Subject,
            isBitacora=activity.Status=="Completed" && !activity.ScheduledStartAt.HasValue,
            sourceType="ACTIVITY"});
    }

    private static async Task<IResult> GetOrigin(Guid id,CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!CanReadCalendar(h))return CrmAccess.Denied();
        var followup=await db.Followups.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id&&x.ArchivedAt==null,ct);
        if(followup is null)return Results.NotFound();
        if(!await HasAccess(followup,db,h,ct))return CrmAccess.Denied();
        var origin=followup.OriginActivityId;
        if(origin is null)
        {
            // Legacy follow-ups encoded the relationship in creation history.
            var reason=await db.FollowupHistories.AsNoTracking()
                .Where(x=>x.FollowupId==id&&x.Action=="Created")
                .Select(x=>x.Reason).FirstOrDefaultAsync(ct);
            const string byNote="Acuerdo de observación ";
            if(TryActivityOrigin(reason,out var activityId))
                origin=activityId;
            else if(reason?.StartsWith(byNote,StringComparison.Ordinal)==true &&
                Guid.TryParse(reason[byNote.Length..],out var noteId))
                origin=await db.ActivityNotes.AsNoTracking()
                    .Where(x=>x.Id==noteId).Select(x=>(Guid?)x.ActivityId).FirstOrDefaultAsync(ct);
        }
        if(origin is null)return Results.Json((object?)null);
        var activity=await db.Activities.AsNoTracking()
            .Where(x=>x.Id==origin&&x.ArchivedAt==null)
            .Select(x=>new{x.Id,x.Subject,x.Type,x.Status,x.ScheduledStartAt,x.AccountId,x.LeadId})
            .FirstOrDefaultAsync(ct);
        return activity is null?Results.Json((object?)null):Results.Ok(activity);
    }

    private static async Task<IResult> Create(FollowupCreateRequest r,CrmDbContext db,HttpContext h,
        IAuthReferenceService auth,CancellationToken ct)
    {
        if(!Manage(h)&&!Tasks(h)&&
            !(CrmAccess.Scope(h,"crm.activity.create") && CrmAccess.CanManageAgendaAcrossUsers(h)))
            return CrmAccess.Denied();
        if(!Utc(r.DueAt)||r.DueAt<DateTime.UtcNow.AddDays(-1)||
             (r.StartAt.HasValue && (!Utc(r.StartAt.Value) || r.StartAt.Value>=r.DueAt))||
            r.Subject?.Length>250||r.ReminderLeadMinutes is < 0 or > 10080||
            (r.ReminderChannelStrategy is not null && r.ReminderChannelStrategy is not ("BOTH" or "EMAIL" or "SYSTEM"))||
            r.Channel is not ("EMAIL" or "SYSTEM" or "PHONE" or "VISIT")||
            r.AssignedUserId==Guid.Empty)return CrmDataEndpoints.Bad("Invalid followup schedule or channel");
        if(!await CommercialAccess.SubjectCanRead(db,h,r.AccountId,r.LeadId,r.OpportunityId,ct))
            return CrmAccess.Denied();
        if(r.AssignedUserId!=CrmAccess.UserId(h)&&
           !CrmAccess.CanManageAgendaAcrossUsers(h)&&
           !CrmAccess.Scope(h,"crm.account.read-all")&&!CrmAccess.Scope(h,"crm.opportunity.assign"))
            return CrmAccess.Denied();
        var activeAssignee=await auth.GetActiveAsync(r.AssignedUserId,ct);
        if(activeAssignee is null)return CrmDataEndpoints.Bad("Assignee is not active");
        if(!CrmAccess.CanOwnAgenda(activeAssignee))
            return CrmDataEndpoints.Bad("Assignee requires crm.activity.read, crm.activity.read-all or crm.followup.manage");
        var invitedIds=r.InviteeUserIds?.Distinct().Where(x=>x!=r.AssignedUserId).ToArray() ?? [];
        if(invitedIds.Length>30 || invitedIds.Any(x=>x==Guid.Empty))
            return CrmDataEndpoints.Bad("Invalid or excessive invited users");
        try
        {
            if(!await CrmInviteeDirectoryValidation.AllEligibleAsync(auth,invitedIds,ct))
                return CrmDataEndpoints.Bad("Invitee must be an active CRM agenda user");
        }
        catch(HttpRequestException)
        {
            return Results.Problem("No se pudo consultar el directorio Auth de invitados.",statusCode:503);
        }
        catch(OperationCanceledException) when(!ct.IsCancellationRequested)
        {
            return Results.Problem("Tiempo de espera agotado al verificar invitados.",statusCode:503);
        }
        var x=new Followup {AccountId=r.AccountId,LeadId=r.LeadId,OpportunityId=r.OpportunityId,
            AssignedUserId=r.AssignedUserId,Channel=r.Channel,StartAt=r.StartAt,DueAt=r.DueAt,
            Subject=r.Subject?.Trim(),ReminderLeadMinutes=r.ReminderLeadMinutes,
            ReminderChannelStrategy=r.ReminderChannelStrategy,
            CreatedByUserId=CrmAccess.UserId(h)};
        db.Followups.Add(x);
        foreach(var invitedId in invitedIds)
            db.FollowupInvitees.Add(new FollowupInvitee {
                FollowupId=x.Id,UserId=invitedId,CreatedByUserId=CrmAccess.UserId(h)
            });
        db.FollowupHistories.Add(new FollowupHistory {FollowupId=x.Id,ActorUserId=CrmAccess.UserId(h),
            Action="Created",NewDueAt=r.DueAt,CreatedByUserId=CrmAccess.UserId(h)});
        await CrmReminderEnqueue.QueueAsync(db,"Followup",x.Id,x.AccountId,
            x.AssignedUserId,x.RowVersion,x.DueAt,x.ReminderLeadMinutes,
            x.ReminderChannelStrategy,"crm.followup.reminder.v1",x.CreatedByUserId,ct);
        foreach(var invitee in invitedIds)
            await CrmReminderEnqueue.QueueAsync(db,"Followup",x.Id,x.AccountId,
                invitee,x.RowVersion,x.DueAt,x.ReminderLeadMinutes,
                x.ReminderChannelStrategy,"crm.followup.reminder.v1",x.CreatedByUserId,ct,
                isInvitee:true);
        foreach(var guest in db.FollowupInvitees.Local.Where(entry=>entry.FollowupId==x.Id))
        {
            await CrmReminderEnqueue.QueueInvitationAsync(db,"Followup",x.Id,
                guest.Id,guest.UserId,x.RowVersion,CrmAccess.UserId(h),ct);
        }
        var ok=await CrmDataEndpoints.Commit(db,ct);
        return ok is Microsoft.AspNetCore.Http.HttpResults.Ok?
            Results.Created("/api/crm/followups/"+x.Id,x):ok;
    }
    // Reuse the same followup aggregate, permissions, optimistic concurrency and
    // durable reminder pipeline used by creation/rescheduling. No replacement row.
    private static async Task<IResult> UpdateDetails(Guid id,FollowupDetailsRequest r,
        CrmDbContext db,HttpContext h,IAuthReferenceService auth,CancellationToken ct)
    {
        if(!Manage(h)&&!Tasks(h))return CrmAccess.Denied();
        var x=await db.Followups.FindAsync([id],ct);
        if(x is null||x.ArchivedAt is not null)return Results.NotFound();
        if(!await HasAccess(x,db,h,ct))return CrmAccess.Denied();
        var actor=CrmAccess.UserId(h);
        var canManageOthers=CrmAccess.CanManageAgendaAcrossUsers(h) ||
            CrmAccess.Scope(h,"crm.account.read-all") ||
            CrmAccess.Scope(h,"crm.opportunity.assign");
        if(x.AssignedUserId!=actor&&!canManageOthers)return CrmAccess.Denied();
        if(x.RowVersion!=r.ExpectedVersion)
            return CrmDataEndpoints.Conflict("Concurrent followup update");
        if(!await CommercialAccess.SubjectCanRead(db,h,x.AccountId,x.LeadId,x.OpportunityId,ct))
            return CrmAccess.Denied();
        var now=DateTime.UtcNow;
        if(string.IsNullOrWhiteSpace(r.Subject)||r.Subject.Trim().Length>250 ||
            r.AssignedUserId==Guid.Empty ||
            r.Channel is not ("EMAIL" or "SYSTEM" or "PHONE" or "VISIT") ||
            !Utc(r.DueAt) ||
            (r.StartAt.HasValue && (!Utc(r.StartAt.Value)||r.StartAt.Value>=r.DueAt)) ||
            r.ReminderLeadMinutes is < 0 or > 10080 ||
            r.ReminderChannelStrategy is not null and not ("BOTH" or "EMAIL" or "SYSTEM") ||
            (r.DueAt!=x.DueAt && r.DueAt<now && x.Status is ("Pending" or "Overdue")))
            return CrmDataEndpoints.Bad("Invalid followup details, dates or notification options");
        if(r.AssignedUserId!=x.AssignedUserId&&!canManageOthers)
            return CrmAccess.Denied();
        if(r.AssignedUserId!=x.AssignedUserId)
        {
            var owner=await auth.GetActiveAsync(r.AssignedUserId,ct);
            if(owner is null||!CrmAccess.CanOwnAgenda(owner))
                return CrmDataEndpoints.Bad("Assignee needs active CRM agenda access");
        }
        var existing=await db.FollowupInvitees
            .Where(i=>i.FollowupId==id).ToListAsync(ct);
        var previous=existing.Select(i=>i.UserId).ToHashSet();
        var invited=r.InviteeUserIds is null
            ? previous.Where(userId=>userId!=r.AssignedUserId).ToArray()
            : r.InviteeUserIds.Distinct().Where(userId=>userId!=r.AssignedUserId).ToArray();
        if(invited.Length>30||invited.Any(userId=>userId==Guid.Empty))
            return CrmDataEndpoints.Bad("Invalid invited users");
        try
        {
            if(!await CrmInviteeDirectoryValidation.AllEligibleAsync(auth,
                invited.Where(userId=>!previous.Contains(userId)).ToArray(),ct))
                return CrmDataEndpoints.Bad("Invitee needs active CRM agenda access");
        }
        catch(HttpRequestException)
        {
            return Results.Problem("No se pudo consultar el directorio Auth de invitados.",statusCode:503);
        }
        catch(OperationCanceledException) when(!ct.IsCancellationRequested)
        {
            return Results.Problem("Tiempo de espera agotado al verificar invitados.",statusCode:503);
        }
        var next=invited.ToHashSet();
        foreach(var removed in existing.Where(i=>!next.Contains(i.UserId)))
        {
            db.FollowupInvitees.Remove(removed);
            db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,
                ActorUserId=actor,Action="Uninvited",Reason="Usuario interno: "+removed.UserId,
                CreatedByUserId=actor});
        }
        foreach(var newId in invited.Where(userId=>!previous.Contains(userId)))
        {
            var invitation=new FollowupInvitee {FollowupId=id,UserId=newId,
                CreatedByUserId=actor};
            db.FollowupInvitees.Add(invitation);
            db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,
                ActorUserId=actor,Action="Invited",Reason="Usuario interno: "+newId,
                CreatedByUserId=actor});
            if(x.Status is "Pending" or "Overdue")
                await CrmReminderEnqueue.QueueInvitationAsync(db,"Followup",id,
                    invitation.Id,newId,x.RowVersion+1,actor,ct);
        }
        var summary=new List<string>();
        if(x.Subject!=r.Subject.Trim())summary.Add("asunto");
        if(x.AssignedUserId!=r.AssignedUserId)summary.Add("responsable");
        if(x.Channel!=r.Channel)summary.Add("tipo de gestión");
        if(x.DueAt!=r.DueAt||x.StartAt!=r.StartAt)summary.Add("fechas");
        if(x.ReminderLeadMinutes!=r.ReminderLeadMinutes||
           x.ReminderChannelStrategy!=r.ReminderChannelStrategy)summary.Add("recordatorios");
        if(!previous.SetEquals(next))summary.Add("invitados");
        var oldDue=x.DueAt;
        x.Subject=r.Subject.Trim();x.AssignedUserId=r.AssignedUserId;
        x.Channel=r.Channel;x.StartAt=r.StartAt;x.DueAt=r.DueAt;
        x.ReminderLeadMinutes=r.ReminderLeadMinutes;
        x.ReminderChannelStrategy=r.ReminderChannelStrategy;
        if(x.Status=="Overdue"&&x.DueAt>now)x.Status="Pending";
        x.RowVersion++;x.UpdatedAt=now;x.UpdatedByUserId=actor;
        db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,ActorUserId=actor,
            Action="Edited",Reason=summary.Count==0?"Sin cambios de contenido":string.Join(", ",summary),
            PreviousDueAt=oldDue,NewDueAt=x.DueAt,CreatedByUserId=actor});
        // Old pending outbox messages are rejected by TargetVersion; the current
        // version must receive freshly scheduled reminders, including invitees.
        if(x.Status is ("Pending" or "Overdue") && x.DueAt>now)
        {
            await CrmReminderEnqueue.QueueAsync(db,"Followup",id,x.AccountId,
                x.AssignedUserId,x.RowVersion,x.DueAt,x.ReminderLeadMinutes,
                x.ReminderChannelStrategy,"crm.followup.reminder.v1",actor,ct);
            foreach(var invitedUserId in invited)
                await CrmReminderEnqueue.QueueAsync(db,"Followup",id,x.AccountId,
                    invitedUserId,x.RowVersion,x.DueAt,x.ReminderLeadMinutes,
                    x.ReminderChannelStrategy,"crm.followup.reminder.v1",actor,ct,
                    isInvitee:true);
        }
        var result=await CrmDataEndpoints.Commit(db,ct);
        return result is Microsoft.AspNetCore.Http.HttpResults.Ok?Results.Ok(x):result;
    }

    private static async Task<IResult> Reopen(Guid id,FollowupReopenRequest r,
        CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!Manage(h)&&!Tasks(h))return CrmAccess.Denied();
        var x=await db.Followups.FindAsync([id],ct);
        if(x is null||x.ArchivedAt!=null)return Results.NotFound();
        if(!await HasAccess(x,db,h,ct))return CrmAccess.Denied();
        if(x.RowVersion!=r.ExpectedVersion)return CrmDataEndpoints.Conflict("Concurrent followup update");
        if(x.Status!="Completed"||string.IsNullOrWhiteSpace(r.Reason)||r.Reason.Length>500)
            return CrmDataEndpoints.Bad("Only completed commitments can be reopened with a reason");
        x.Status=x.DueAt<DateTime.UtcNow?"Overdue":"Pending";
        x.CompletedAt=null;x.Outcome=null;x.NextFollowupAt=null;
        x.RowVersion++;x.UpdatedAt=DateTime.UtcNow;x.UpdatedByUserId=CrmAccess.UserId(h);
        db.FollowupHistories.Add(new FollowupHistory {
            FollowupId=id,ActorUserId=CrmAccess.UserId(h),Action="Reopened",
            Reason=r.Reason.Trim(),CreatedByUserId=CrmAccess.UserId(h)
        });
        if(x.DueAt>DateTime.UtcNow)
            await CrmReminderEnqueue.QueueAsync(db,"Followup",x.Id,x.AccountId,
                x.AssignedUserId,x.RowVersion,x.DueAt,x.ReminderLeadMinutes,
                x.ReminderChannelStrategy,"crm.followup.reminder.v1",x.CreatedByUserId,ct);
        var result=await CrmDataEndpoints.Commit(db,ct);
        return result is Microsoft.AspNetCore.Http.HttpResults.Ok?Results.Ok(x):result;
    }

    private static async Task<IResult> Reschedule(Guid id,FollowupRescheduleRequest r,CrmDbContext db,
        HttpContext h,CancellationToken ct)
    {
        if(!Manage(h)&&!Tasks(h) &&
           !(CrmAccess.Scope(h,"crm.activity.update") && await IsInvitee(id,db,h,ct)))
            return CrmAccess.Denied();
        var x=await db.Followups.FindAsync([id],ct);if(x is null)return Results.NotFound();
        if(!await HasAccess(x,db,h,ct))return CrmAccess.Denied();
        if(x.RowVersion!=r.ExpectedVersion)return CrmDataEndpoints.Conflict("Concurrent followup update");
        if(x.Status is not ("Pending" or "Overdue")||!Utc(r.DueAt)||
            r.DueAt<DateTime.UtcNow||
             (r.StartAt.HasValue && (!Utc(r.StartAt.Value) || r.StartAt.Value>=r.DueAt))||
             string.IsNullOrWhiteSpace(r.Reason)||r.Reason.Length>2000)
            return CrmDataEndpoints.Bad("Invalid reschedule");
        db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,ActorUserId=CrmAccess.UserId(h),
            Action="Rescheduled",Reason=r.Reason,PreviousDueAt=x.DueAt,NewDueAt=r.DueAt,
            CreatedByUserId=CrmAccess.UserId(h)});
        x.StartAt=r.StartAt ?? (x.StartAt<r.DueAt ? x.StartAt : null);
        x.DueAt=r.DueAt;x.Status="Pending";x.RowVersion++;
        x.UpdatedByUserId=CrmAccess.UserId(h);x.UpdatedAt=DateTime.UtcNow;
        await CrmReminderEnqueue.QueueAsync(db,"Followup",x.Id,x.AccountId,
            x.AssignedUserId,x.RowVersion,x.DueAt,x.ReminderLeadMinutes,
            x.ReminderChannelStrategy,"crm.followup.reminder.v1",x.CreatedByUserId,ct);
        var ok=await CrmDataEndpoints.Commit(db,ct);
        return ok is Microsoft.AspNetCore.Http.HttpResults.Ok?Results.Ok(x):ok;
    }
    // Completing a commitment from its parent activity is an activity-write action.
    // This covers salespeople without crm.task.manage, but never grants blanket followup mutation.
    // Older CRM commitments can identify their origin through their immutable Created history.
    private static async Task<bool> CanCompleteActivityCommitment(Followup followup,CrmDbContext db,
        HttpContext h,CancellationToken ct)
    {
        if(!CrmAccess.Scope(h,"crm.activity.update"))return false;
        Guid? origin=followup.OriginActivityId;
        if(!origin.HasValue)
        {
            var reasons=await db.FollowupHistories.AsNoTracking()
                .Where(history=>history.FollowupId==followup.Id && history.Action=="Created")
                .Select(history=>history.Reason).ToListAsync(ct);
            const string notePrefix="Acuerdo de observación ";
            foreach(var reason in reasons)
            {
                if(reason is null)continue;
                if(TryActivityOrigin(reason,out var parentId))
                {origin=parentId;break;}
                if(reason.StartsWith(notePrefix,StringComparison.Ordinal) &&
                   Guid.TryParse(reason[notePrefix.Length..],out var noteId))
                {
                    origin=await db.ActivityNotes.AsNoTracking().Where(n=>n.Id==noteId)
                        .Select(n=>(Guid?)n.ActivityId).FirstOrDefaultAsync(ct);
                    if(origin.HasValue)break;
                }
            }
        }
        if(!origin.HasValue)return false;
        var activity=await db.Activities.AsNoTracking()
            .FirstOrDefaultAsync(a=>a.Id==origin && a.ArchivedAt==null,ct);
        return activity is not null && CommercialAccess.ActivityOwns(h,activity) &&
            activity.AccountId==followup.AccountId && activity.LeadId==followup.LeadId &&
            activity.OpportunityId==followup.OpportunityId &&
            await CommercialAccess.SubjectCanRead(db,h,activity.AccountId,
                activity.LeadId,activity.OpportunityId,ct);
    }

    private static async Task<IResult> Complete(Guid id,FollowupCompleteRequest r,
        CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        var x=await db.Followups.FindAsync([id],ct);if(x is null)return Results.NotFound();
        // A linked commitment may be completed by an authorized parent-activity editor.
        if(Manage(h)||Tasks(h))
        {
            if(!await HasAccess(x,db,h,ct))return CrmAccess.Denied();
        }
        else if(!(CrmAccess.Scope(h,"crm.activity.update") &&
                 await IsInvitee(id,db,h,ct)) &&
                !await CanCompleteActivityCommitment(x,db,h,ct))
            return CrmAccess.Denied();
        if(x.RowVersion!=r.ExpectedVersion)return CrmDataEndpoints.Conflict("Concurrent followup update");
        if(x.Status is not ("Pending" or "Overdue")||string.IsNullOrWhiteSpace(r.Outcome)||
            r.Outcome.Length>2000||(r.NextFollowupAt is not null&&!Utc(r.NextFollowupAt.Value)))
            return CrmDataEndpoints.Bad("Invalid completion");
        var now=DateTime.UtcNow;
        x.Status="Completed";x.CompletedAt=now;x.Outcome=r.Outcome.Trim();
        x.NextFollowupAt=r.NextFollowupAt;x.RowVersion++;x.UpdatedByUserId=CrmAccess.UserId(h);x.UpdatedAt=now;
        db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,ActorUserId=CrmAccess.UserId(h),
            Action="Completed",Reason=r.Outcome,PreviousDueAt=x.DueAt,
            NewDueAt=r.NextFollowupAt,CreatedByUserId=CrmAccess.UserId(h)});
        // Manual next followup overrides the automatic policy only if it has not changed.
        if(r.NextFollowupAt is { } requested && x.PolicyId is { } policyId)
        {
            var policy=await db.AccountFollowupPolicies.FindAsync([policyId],ct);
            if(policy is not null && policy.Enabled &&
                (policy.NextDueAt<=x.DueAt||policy.NextDueAt==x.PolicyOccurrenceAt))
            {
                policy.NextDueAt=requested;policy.RowVersion++;
                policy.UpdatedByUserId=CrmAccess.UserId(h);policy.UpdatedAt=now;
            }
        }
        var ok=await CrmDataEndpoints.Commit(db,ct);
        return ok is Microsoft.AspNetCore.Http.HttpResults.Ok?Results.Ok(x):ok;
    }
    private static async Task<IResult> Cancel(Guid id,FollowupCancelRequest r,CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!Manage(h)&&!Tasks(h))return CrmAccess.Denied();
        var x=await db.Followups.FindAsync([id],ct);if(x is null)return Results.NotFound();
        if(!await HasAccess(x,db,h,ct))return CrmAccess.Denied();
        if(x.RowVersion!=r.ExpectedVersion)return CrmDataEndpoints.Conflict("Concurrent followup update");
        if(x.Status is not ("Pending" or "Overdue")||
            string.IsNullOrWhiteSpace(r.Reason)||r.Reason.Length>2000)
            return CrmDataEndpoints.Bad("Cancellation reason required");
        x.Status="Cancelled";x.RowVersion++;x.UpdatedByUserId=CrmAccess.UserId(h);x.UpdatedAt=DateTime.UtcNow;
        db.FollowupHistories.Add(new FollowupHistory {FollowupId=id,ActorUserId=CrmAccess.UserId(h),
            Action="Cancelled",Reason=r.Reason,CreatedByUserId=CrmAccess.UserId(h)});
        var ok=await CrmDataEndpoints.Commit(db,ct);
        return ok is Microsoft.AspNetCore.Http.HttpResults.Ok?Results.Ok(x):ok;
    }
    private static async Task<IResult> Archive(Guid id,FollowupCancelRequest r,CrmDbContext db,
        HttpContext h,CancellationToken ct)
    {
        if(!Manage(h) && !Tasks(h))return CrmAccess.Denied();
        var x=await db.Followups.FindAsync([id],ct);
        if(x is null || x.ArchivedAt is not null)return Results.NotFound();
        if(!await HasAccess(x,db,h,ct))return CrmAccess.Denied();
        if(x.RowVersion!=r.ExpectedVersion)return CrmDataEndpoints.Conflict("Concurrent followup update");
        if(string.IsNullOrWhiteSpace(r.Reason)||r.Reason.Length>2000)
            return CrmDataEndpoints.Bad("Archive reason required");
        var actor=CrmAccess.UserId(h);
        if(x.Status is "Pending" or "Overdue")x.Status="Cancelled";
        x.ArchivedAt=DateTime.UtcNow;
        x.UpdatedAt=DateTime.UtcNow;x.UpdatedByUserId=actor;x.RowVersion++;
        db.FollowupHistories.Add(new FollowupHistory
        {
            FollowupId=id,ActorUserId=actor,Action="Archived",
            Reason=r.Reason.Trim(),CreatedByUserId=actor
        });
        var ok=await CrmDataEndpoints.Commit(db,ct);
        return ok is Microsoft.AspNetCore.Http.HttpResults.Ok?Results.Ok(x):ok;
    }

    private static async Task<IResult> History(Guid id,CrmDbContext db,HttpContext h,CancellationToken ct)
    {
        if(!CanReadCalendar(h))return CrmAccess.Denied();
        var x=await db.Followups.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id,ct);
        if(x is null)return Results.NotFound();
        if(!await HasCalendarAccess(x,db,h,ct))return CrmAccess.Denied();
        return Results.Ok(await db.FollowupHistories.AsNoTracking().Where(x=>x.FollowupId==id)
            .OrderBy(x=>x.CreatedAt).ToListAsync(ct));
    }
    private static async Task<IResult> ListOutbox(CrmDbContext db,HttpContext h,
        string? status,int? page,CancellationToken ct)
    {
        // Exact endpoint scope is enforced by the live-Auth route filter.
        var q=db.OutboxMessages.AsNoTracking().AsQueryable();
        if(!string.IsNullOrWhiteSpace(status))q=q.Where(x=>x.Status==status);
        return Results.Ok(await q.OrderByDescending(x=>x.CreatedAt)
            .Skip((Math.Max(1,page??1)-1)*50).Take(50)
            .Select(x=>new {x.Id,x.ReminderId,x.EventName,x.Status,
                x.AttemptCount,x.NextAttemptAt,x.PublishedAt}).ToListAsync(ct));
    }
    private static async Task<IResult> ReplayUndelivered(Guid id,CrmDbContext db,
        HttpContext h,CancellationToken ct)
    {
        // Exact endpoint scope is enforced by the live-Auth route filter.
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var rem=await db.Reminders.FindAsync([id],ct);
        var item=await db.OutboxMessages.FirstOrDefaultAsync(x=>x.ReminderId==id,ct);
        if(rem is null||item is null)return Results.NotFound();
        if(item.Status!="DeadLetter"||rem.Status!="Failed"||item.PublishedAt is not null)
            return CrmDataEndpoints.Conflict("Only unpublished dead-letter CRM reminders can be replayed");
        item.Status="Pending";item.AttemptCount=0;item.NextAttemptAt=DateTime.UtcNow;
        item.LastError=null;item.LeaseUntil=null;
        rem.Status="Pending";rem.RowVersion++;rem.UpdatedAt=DateTime.UtcNow;
        rem.UpdatedByUserId=CrmAccess.UserId(h);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Results.Accepted("/api/crm/reminders?status=Pending",
            new {reminderId=id,status="Pending"});
    }
    private static async Task<IResult> ListReminders(CrmDbContext db,HttpContext h,string? status,int? page,CancellationToken ct)
    {
        if(!Manage(h)&&!Tasks(h))return CrmAccess.Denied();
        var query=db.Reminders.AsNoTracking().AsQueryable();
        // Recipient-only reminder visibility. Read-all scopes from another entity type
        // must never expose a seller's private reminder metadata.
        query=query.Where(x=>x.RecipientUserId==CrmAccess.UserId(h));
        if(!string.IsNullOrWhiteSpace(status))query=query.Where(x=>x.Status==status);
        return Results.Ok(await query.OrderByDescending(x=>x.FireAt)
            .Skip((Math.Max(1,page??1)-1)*50).Take(50).ToListAsync(ct));
    }
}
