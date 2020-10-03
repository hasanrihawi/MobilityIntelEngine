using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class ebayTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProcessingTemplate",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "PriceExpressions", "ProviderId", "ReferenceId", "Sort", "StartText", "UpdatedDate" },
                values: new object[] { 10L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "isum-shipCostDiv", false, "\\d+.\\d\\d", 2L, new Guid("8f3ebafc-056f-11eb-adc1-0242ac120002"), 0, "mm-saleDscPrc", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 10L);
        }
    }
}
