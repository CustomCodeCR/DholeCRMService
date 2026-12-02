using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Dhole.Crm.Infrastructure.Persistence.Migrations;

/// <summary>Opt-in owner-side dirty signals; no source payloads or inferred company IDs.</summary>
[DbContext(typeof(CrmDbContext))]
[Migration("20261201235500_AddAnalyticsRecordCapture")]
public sealed class AddAnalyticsRecordCapture : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
CREATE FUNCTION crm.analytics_capture_record_change() RETURNS trigger
LANGUAGE plpgsql
SET search_path = pg_catalog
AS $body$
DECLARE
    record_id uuid;
    event_id uuid;
    event_action text;
    event_time timestamptz;
BEGIN
    IF current_setting('dhole.analytics_crm_capture', true) IS DISTINCT FROM 'on' THEN
        RETURN NULL;
    END IF;
    IF TG_OP = 'UPDATE' AND NEW IS NOT DISTINCT FROM OLD THEN
        RETURN NULL;
    END IF;
    IF TG_OP = 'DELETE' THEN
        record_id := OLD.id;
        event_action := 'deleted';
    ELSIF TG_OP = 'INSERT' THEN
        record_id := NEW.id;
        event_action := 'created';
    ELSE
        record_id := NEW.id;
        event_action := 'updated';
    END IF;
    event_id := gen_random_uuid();
    event_time := clock_timestamp();
    INSERT INTO crm.crm_realtime_outbox
        (event_id, stream_name, envelope_json, status, created_at, next_attempt_at)
    VALUES (event_id, 'dhole.analytics.ingestion.events',
        jsonb_build_object('eventId', event_id,
            'eventType', 'crm.analytics.record.changed.v1',
            'eventName', 'crm.analytics.record.changed.v1',
            'sourceService', 'DholeCRMService', 'schemaVersion', 1,
            'occurredAtUtc', to_char(event_time AT TIME ZONE 'UTC', 'YYYY-MM-DD"T"HH24:MI:SS.US"Z"'),
            'entityKind', TG_ARGV[0], 'recordId', record_id, 'action', event_action),
        'Pending', event_time, event_time);
    RETURN NULL;
END;
$body$;

CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_accounts
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('account');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_leads
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('lead');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_contacts
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('contact');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_account_divisions
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('division');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_opportunities
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('opportunity');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_activities
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('activity');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_followups
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('followup');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_opportunity_quotes
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('opportunity-quote');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_credit_profiles
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('credit-profile');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_credit_contracts
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('credit-contract');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_account_viewer_grants
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('account-viewer-grant');
CREATE TRIGGER analytics_record_change AFTER INSERT OR UPDATE OR DELETE ON crm.crm_account_assignments
FOR EACH ROW EXECUTE FUNCTION crm.analytics_capture_record_change('account-assignment');
""");

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_accounts;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_leads;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_contacts;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_account_divisions;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_opportunities;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_activities;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_followups;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_opportunity_quotes;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_credit_profiles;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_credit_contracts;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_account_viewer_grants;
DROP TRIGGER IF EXISTS analytics_record_change ON crm.crm_account_assignments;
DROP FUNCTION IF EXISTS crm.analytics_capture_record_change();
""");
}
