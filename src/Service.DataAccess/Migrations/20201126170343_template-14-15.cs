using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class template1415 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 1L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 2L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 3L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 4L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 5L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 6L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 7L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 8L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 9L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 10L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 11L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 12L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 13L,
                column: "PriceExpressions",
                value: "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b");

            migrationBuilder.InsertData(
                table: "ProcessingTemplate",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "PriceExpressions", "ProviderId", "ReferenceId", "Sort", "StartText", "UpdatedDate" },
                values: new object[,]
                {
                    { 14L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", 1L, new Guid("d67fade6-bac4-434f-be4e-78e2c90baebd"), 3, "a-size-base a-color-price offer-price a-text-normal", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 15L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", 2L, new Guid("be203c94-16bd-40f6-a670-de3f2a3e3f37"), 2, "display-price", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 15L);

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
    }
}
