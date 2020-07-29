using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class RefIdIsUnique6 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_CategoryAttributes_ReferenceId",
                table: "CategoryAttributes",
                column: "ReferenceId");

            migrationBuilder.InsertData(
                table: "CategoryAttributes",
                columns: new[] { "Id", "AttributeNameId", "CategoryId", "CreateDate", "IsDeleted", "IsEditionAttribute", "ReferenceId", "UpdateDate" },
                values: new object[] { 29, 23, 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("30975c13-70e8-4786-bc82-2b1021ba9442"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "CategoryAttributes",
                columns: new[] { "Id", "AttributeNameId", "CategoryId", "CreateDate", "IsDeleted", "IsEditionAttribute", "ReferenceId", "UpdateDate" },
                values: new object[] { 25, 9, 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("a071e656-bca3-4e1a-b662-f686362b127f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "CategoryAttributes",
                columns: new[] { "Id", "AttributeNameId", "CategoryId", "CreateDate", "IsDeleted", "IsEditionAttribute", "ReferenceId", "UpdateDate" },
                values: new object[] { 8, 3, 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("4d16526a-f5bb-4c2a-af63-1b47b09e499e"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_CategoryAttributes_ReferenceId",
                table: "CategoryAttributes");

            migrationBuilder.UpdateData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 8,
                column: "ReferenceId",
                value: new Guid("15df3fae-9d72-42db-8375-82dd40cc52b9"));

            migrationBuilder.UpdateData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 25,
                column: "ReferenceId",
                value: new Guid("7a136313-5ae1-4d60-872d-600fa7250045"));

            migrationBuilder.UpdateData(
                table: "CategoryAttributes",
                keyColumn: "Id",
                keyValue: 29,
                column: "ReferenceId",
                value: new Guid("26ea7463-5ec2-407f-abdb-c88fc21ff301"));
        }
    }
}
