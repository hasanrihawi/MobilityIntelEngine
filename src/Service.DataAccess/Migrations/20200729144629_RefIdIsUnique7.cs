using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class RefIdIsUnique7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_AttributeValues_ReferenceId",
                table: "AttributeValues",
                column: "ReferenceId");

            migrationBuilder.InsertData(
                table: "AttributeValues",
                columns: new[] { "Id", "AttributeNameId", "CreateDate", "IsDeleted", "ReferenceId", "UpdateDate", "Value" },
                values: new object[,]
                {
                    { 100, 23, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("70f81946-7633-4d4a-bec6-b2e378aabceb"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "TouchScreen" },
                    { 88, 17, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("3f4bb912-1de5-49fa-ab60-037c8e22f761"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "HD" },
                    { 49, 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("fd4b9258-6377-48f9-beb9-c687efb7760c"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "7th" },
                    { 48, 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("519ff6e7-879d-4840-844b-9d128067cf22"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "6th" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_AttributeValues_ReferenceId",
                table: "AttributeValues");

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 48,
                column: "ReferenceId",
                value: new Guid("fd30b229-4c85-24f0-3070-2085469c7b20"));

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 49,
                column: "ReferenceId",
                value: new Guid("3821e18f-9f26-3c7f-78bf-b36502ef3e48"));

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 88,
                column: "ReferenceId",
                value: new Guid("2b3646f7-833c-42ce-80f5-5d11c60c9be5"));

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 100,
                column: "ReferenceId",
                value: new Guid("91774407-46ce-4bc9-80aa-515b7c5b7740"));
        }
    }
}
