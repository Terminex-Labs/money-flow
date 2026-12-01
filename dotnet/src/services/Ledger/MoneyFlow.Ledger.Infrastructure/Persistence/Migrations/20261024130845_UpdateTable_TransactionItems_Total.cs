using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoneyFlow.Ledger.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTable_TransactionItems_Total : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "total",
                table: "transaction_items",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "total",
                table: "transaction_items");
        }
    }
}
