using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class NeweggTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 19L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 19L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");
        }
    }
}
