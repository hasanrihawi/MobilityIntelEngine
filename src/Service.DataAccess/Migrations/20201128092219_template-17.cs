using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class template17 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProcessingTemplate",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "PriceExpressions", "ProviderId", "ReferenceId", "Sort", "StartText", "UpdatedDate" },
                values: new object[] { 17L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\b(\\d{0,3},)*\\d+\\.\\d\\d\\b", 1L, new Guid("fd9855b3-bbd9-45a9-87ef-38afea8f8882"), 0, "a-size-medium a-color-price priceBlockBuyingPriceString", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 17L);
        }
    }
}
