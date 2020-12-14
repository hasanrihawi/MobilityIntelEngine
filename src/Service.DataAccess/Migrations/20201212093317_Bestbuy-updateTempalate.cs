using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class BestbuyupdateTempalate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 18L,
                column: "EndText",
                value: "Your price for this item is");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 18L,
                column: "EndText",
                value: "</span>");
        }
    }
}
