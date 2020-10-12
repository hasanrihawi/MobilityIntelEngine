using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class n1wireless_ProcessingTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 5L,
                columns: new[] { "PriceExpressions", "StartText" },
                values: new object[] { "\\d+\\.\\d\\d", "product-options-bottom" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 5L,
                columns: new[] { "PriceExpressions", "StartText" },
                values: new object[] { "\\d+.\\d\\d", "product-price-386_clone" });
        }
    }
}
