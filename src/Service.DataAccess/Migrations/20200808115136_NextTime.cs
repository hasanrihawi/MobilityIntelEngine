using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class NextTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "Links",
                rowVersion: true,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(6)",
                oldNullable: true)
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextTime",
                table: "Links",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("fbda169d-191f-4793-8722-cf1f6dd4bee9"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "NextTime",
                table: "Links");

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
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, 1, new Guid("584f66b2-3f20-48ef-9302-7495b7dec5eb"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }
    }
}
