using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class AddingSortToAttValues : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "Links",
                rowVersion: true,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(6)",
                oldNullable: true)
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn);

            migrationBuilder.AddColumn<int>(
                name: "Sort",
                table: "AttributeValues",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 3,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 4,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 6,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 7,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 9,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 11,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 12,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 13,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 14,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 15,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 16,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 17,
                column: "Sort",
                value: 7);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 18,
                column: "Sort",
                value: 8);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 19,
                column: "Sort",
                value: 9);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 20,
                column: "Sort",
                value: 10);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 22,
                column: "Sort",
                value: 11);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 23,
                column: "Sort",
                value: 12);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 25,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 26,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 28,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 29,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 30,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 31,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 32,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 33,
                column: "Sort",
                value: 7);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 34,
                column: "Sort",
                value: 8);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 35,
                column: "Sort",
                value: 9);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 36,
                column: "Sort",
                value: 10);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 37,
                column: "Sort",
                value: 11);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 38,
                column: "Sort",
                value: 12);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 39,
                column: "Sort",
                value: 13);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 41,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 42,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 44,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 45,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 46,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 47,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 48,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 49,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 50,
                column: "Sort",
                value: 7);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 51,
                column: "Sort",
                value: 8);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 54,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 55,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 56,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 57,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 58,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 59,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 61,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 62,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 63,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 64,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 65,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 67,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 68,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 69,
                column: "Sort",
                value: 10);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 70,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 72,
                column: "Sort",
                value: 7);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 73,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 74,
                column: "Sort",
                value: 8);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 75,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 76,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 77,
                column: "Sort",
                value: 9);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 78,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 80,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 82,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 84,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 85,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 86,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 87,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 91,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 92,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 93,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 95,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 96,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 97,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 102,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 103,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 104,
                column: "Sort",
                value: 7);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 105,
                column: "Sort",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 106,
                column: "Sort",
                value: 8);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 107,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 108,
                column: "Sort",
                value: 9);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 109,
                column: "Sort",
                value: 10);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 110,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 111,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 113,
                column: "Sort",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 114,
                column: "Sort",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 115,
                column: "Sort",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 116,
                column: "Sort",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 117,
                column: "Sort",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 118,
                column: "Sort",
                value: 7);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 119,
                column: "Sort",
                value: 8);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 120,
                column: "Sort",
                value: 9);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 121,
                column: "Sort",
                value: 10);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 122,
                column: "Sort",
                value: 11);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 123,
                column: "Sort",
                value: 12);

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 124,
                column: "Sort",
                value: 1);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sort",
                table: "AttributeValues");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "Links",
                type: "timestamp(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldRowVersion: true,
                oldNullable: true)
                .OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn);

            migrationBuilder.InsertData(
                table: "AttributeValues",
                columns: new[] { "Id", "AttributeNameId", "CreatedById", "CreatedDate", "IsDeleted", "ReferenceId", "UpdatedDate", "Value" },
                values: new object[] { 21, 3, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("a7db5fc4-7122-49d1-9fc3-bdd34bcc1fb4"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Silver" });
        }
    }
}
