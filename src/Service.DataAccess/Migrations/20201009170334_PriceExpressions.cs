using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class PriceExpressions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 2L,
                column: "PriceExpressions",
                value: "\\d+\\.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 3L,
                column: "PriceExpressions",
                value: "\\d+\\.\\d\\d");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 2L,
                column: "PriceExpressions",
                value: "\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 3L,
                column: "PriceExpressions",
                value: "\\d+.\\d\\d");
        }
    }
}
