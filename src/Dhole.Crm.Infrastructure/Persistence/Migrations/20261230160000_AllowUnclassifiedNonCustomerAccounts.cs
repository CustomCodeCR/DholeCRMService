using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Dhole.Crm.Infrastructure.Persistence.Migrations;

[DbContext(typeof(CrmDbContext))]
[Migration("20261230160000_AllowUnclassifiedNonCustomerAccounts")]
public sealed class AllowUnclassifiedNonCustomerAccounts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
ALTER TABLE crm.crm_accounts DROP CONSTRAINT ck_account_category;
ALTER TABLE crm.crm_accounts ADD CONSTRAINT ck_account_category CHECK (
    (category_type = 'CUSTOMER' AND category_code IN ('A', 'B', 'C', 'D'))
    OR (category_type = 'NVOCC' AND category_code IN ('A', 'B'))
    OR (category_type = 'LITTLE' AND category_code = 'A')
    OR (category_code = '' AND category_type IN ('CUSTOMER', 'NVOCC', 'LITTLE')
        AND coalesce(relationship_type_code, '') !~* '(^|,)[[:space:]]*cliente[[:space:]]*(,|$)')
);
""");

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve existing unclassified accounts during application rollback.
    }
}
