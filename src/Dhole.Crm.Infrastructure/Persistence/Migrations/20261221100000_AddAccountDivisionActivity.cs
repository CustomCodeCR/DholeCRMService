using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Dhole.Crm.Infrastructure.Persistence.Migrations;

[DbContext(typeof(CrmDbContext))]
[Migration("20261221100000_AddAccountDivisionActivity")]
public sealed class AddAccountDivisionActivity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("ALTER TABLE crm.crm_account_divisions ADD COLUMN IF NOT EXISTS is_active boolean NOT NULL DEFAULT true;");

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve administrative changes on rollback; previous readers ignore the column.
    }
}
