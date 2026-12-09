using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Dhole.Crm.Infrastructure.Persistence.Migrations;

[DbContext(typeof(CrmDbContext))]
[Migration("20261209160000_AllowUnclassifiedShipperAccounts")]
public sealed class AllowUnclassifiedShipperAccounts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Preserve the currently deployed commercial category rules; add only the
        // exclusive Shipper exception. No backfill or existing account changes.
        migrationBuilder.Sql("""
DO $$
DECLARE existing_rule text;
BEGIN
    SELECT pg_get_expr(conbin, conrelid) INTO STRICT existing_rule
    FROM pg_constraint
    WHERE conrelid = 'crm.crm_accounts'::regclass AND conname = 'ck_account_category';
    ALTER TABLE crm.crm_accounts DROP CONSTRAINT ck_account_category;
    EXECUTE format(
        'ALTER TABLE crm.crm_accounts ADD CONSTRAINT ck_account_category CHECK ((%s) OR (category_code = %L AND category_type IN (%L, %L, %L) AND lower(coalesce(relationship_type_code, %L)) ~ %L))',
        existing_rule, '', 'CUSTOMER', 'NVOCC', 'LITTLE', '',
        '^[[:space:],]*shipper([[:space:]]*,[[:space:],]*shipper)*[[:space:],]*$');
END $$;
""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve valid Shipper records during application rollback. Restoring the
        // former constraint would reject existing unclassified Shipper accounts.
    }
}
