using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class Timestamp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "Timestamp",
                table: "Links",
                rowVersion: true,
                nullable: true)
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn);

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, 1, new Guid("584f66b2-3f20-48ef-9302-7495b7dec5eb"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "Timestamp",
                table: "Links");

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, 1, new Guid("e9af7738-195a-4b54-920e-8ae7189d94cf"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }
    }
}
