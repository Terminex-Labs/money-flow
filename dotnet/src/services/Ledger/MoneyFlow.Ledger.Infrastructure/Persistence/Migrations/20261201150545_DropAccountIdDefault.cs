using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DropAccountIdDefault : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "ALTER TABLE transactions ALTER COLUMN account_id DROP DEFAULT;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "ALTER TABLE transactions ALTER COLUMN account_id SET DEFAULT '00000000-0000-0000-0000-000000000000'::uuid;");
        }
    }
}