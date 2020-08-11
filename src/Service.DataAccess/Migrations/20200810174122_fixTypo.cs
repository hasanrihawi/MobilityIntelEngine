using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class fixTypo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RowPrices_Specifications_SpecificationId",
                table: "RowPrices");

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "SecificationId",
                table: "RowPrices");

            migrationBuilder.AlterColumn<int>(
                name: "SpecificationId",
                table: "RowPrices",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "Links",
                rowVersion: true,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(6)",
                oldNullable: true)
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn);

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("d3448fe9-d8d4-4caf-be4c-76b7645d7d21"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.AddForeignKey(
                name: "FK_RowPrices_Specifications_SpecificationId",
                table: "RowPrices",
                column: "SpecificationId",
                principalTable: "Specifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RowPrices_Specifications_SpecificationId",
                table: "RowPrices");

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AlterColumn<int>(
                name: "SpecificationId",
                table: "RowPrices",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "SecificationId",
                table: "RowPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("e61f4bbf-e6b9-4bcb-944d-785d731fa4ce"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.AddForeignKey(
                name: "FK_RowPrices_Specifications_SpecificationId",
                table: "RowPrices",
                column: "SpecificationId",
                principalTable: "Specifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
