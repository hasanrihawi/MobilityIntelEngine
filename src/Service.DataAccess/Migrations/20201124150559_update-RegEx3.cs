using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class updateRegEx3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 1L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 2L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 3L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 4L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 5L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 6L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 7L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 8L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 9L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 10L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 11L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 12L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 13L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+.\\d\\d\\b");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 1L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 2L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 3L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 4L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 5L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 6L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 7L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 8L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 9L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 10L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 11L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 12L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 13L,
                column: "PriceExpressions",
                value: "(\\d{0,3},)*\\d+.\\d\\d");
        }
    }
}
