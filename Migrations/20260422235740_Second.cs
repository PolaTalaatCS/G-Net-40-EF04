using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_Net_40_EF04.Migrations
{
    /// <inheritdoc />
    public partial class AddDecimalPrecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "TransactionNumber",
                keyValue: 1,
                column: "TransactionDate",
                value: new DateTime(2026, 4, 12, 23, 57, 40, 169, DateTimeKind.Utc).AddTicks(4560));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "TransactionNumber",
                keyValue: 1,
                column: "TransactionDate",
                value: new DateTime(2026, 4, 11, 15, 23, 0, 176, DateTimeKind.Utc).AddTicks(54));
        }
    }
}
