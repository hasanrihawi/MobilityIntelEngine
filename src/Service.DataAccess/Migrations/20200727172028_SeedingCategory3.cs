using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class SeedingCategory3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreateDate", "IsDeleted", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Phone", new Guid("0800bdee-fff7-43d8-8c62-911ad1d5488b"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "CategoryAttributes",
                columns: new[] { "Id", "AttributeNameId", "CategoryId", "CreateDate", "IsDeleted", "IsEditionAttribute", "ReferenceId", "UpdateDate" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("032604df-0556-4a54-83e2-cdbd3e70abea"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 2, 13, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("8610f73c-a9c7-45e2-8d26-4e2265bcd848"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 3, 3, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("8e8517ad-ca74-4e43-8d6f-d363c288fa0c"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 4, 9, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("b2a434ad-7746-4413-bffe-3e816064befa"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 5, 22, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("15df3fae-6d70-42db-8375-82dd40cc52b9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
