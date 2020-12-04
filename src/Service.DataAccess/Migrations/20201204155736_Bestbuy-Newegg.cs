using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class BestbuyNewegg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 17L,
                column: "Sort",
                value: 4);

            migrationBuilder.InsertData(
                table: "Providers",
                columns: new[] { "Id", "CreatedDate", "IsDeleted", "IsMixedIterations", "IterationPeriodByMinutes", "Name", "ReferenceId", "UpdatedDate" },
                values: new object[] { 12L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, 30, "Newegg", new Guid("f28979fb-9937-4640-a367-5939c619cbca"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Providers",
                columns: new[] { "Id", "CreatedDate", "IsDeleted", "IsMixedIterations", "IterationPeriodByMinutes", "Name", "ReferenceId", "UpdatedDate" },
                values: new object[] { 11L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, 30, "Bestbuy", new Guid("39b67102-83f1-458b-bb20-284f65ed8391"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "ProcessingTemplate",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "PriceExpressions", "ProviderId", "ReferenceId", "Sort", "StartText", "UpdatedDate" },
                values: new object[] { 18L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", 11L, new Guid("2c3909b8-c292-4cb7-8c9d-1558e09af3f5"), 1, "pricing-price pricing-lib-price-8-2043-12 priceView-price", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "ProcessingTemplate",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "PriceExpressions", "ProviderId", "ReferenceId", "Sort", "StartText", "UpdatedDate" },
                values: new object[] { 19L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</strong>", false, "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", 12L, new Guid("45df68dc-2cf1-4bf0-8c5b-e68fe5c9ec13"), 1, "product-price", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.UpdateData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 17L,
                column: "Sort",
                value: 0);
        }
    }
}
