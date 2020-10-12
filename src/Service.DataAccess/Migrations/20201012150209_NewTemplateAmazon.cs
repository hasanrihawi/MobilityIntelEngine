using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class NewTemplateAmazon : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProcessingTemplate",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "PriceExpressions", "ProviderId", "ReferenceId", "Sort", "StartText", "UpdatedDate" },
                values: new object[] { 11L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\d+.\\d\\d", 1L, new Guid("cab8910b-7b97-47dd-ac48-189eb36bdfcd"), 1, "qa-price-block-our-price", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProcessingTemplate",
                keyColumn: "Id",
                keyValue: 11L);
        }
    }
}
