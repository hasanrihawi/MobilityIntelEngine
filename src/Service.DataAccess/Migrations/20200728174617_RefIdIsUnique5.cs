using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class RefIdIsUnique5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Providers",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext CHARACTER SET utf8mb4",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext CHARACTER SET utf8mb4");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Specifications_ReferenceId",
                table: "Specifications",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_SpecificationAttribute_ReferenceId",
                table: "SpecificationAttribute",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Providers_Name",
                table: "Providers",
                column: "Name");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Providers_ReferenceId",
                table: "Providers",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Products_ReferenceId",
                table: "Products",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Links_ReferenceId",
                table: "Links",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Editions_ReferenceId",
                table: "Editions",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EditionAttribute_ReferenceId",
                table: "EditionAttribute",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Categories_Name",
                table: "Categories",
                column: "Name");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Categories_ReferenceId",
                table: "Categories",
                column: "ReferenceId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_AttributeNames_ReferenceId",
                table: "AttributeNames",
                column: "ReferenceId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_Specifications_ReferenceId",
                table: "Specifications");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_SpecificationAttribute_ReferenceId",
                table: "SpecificationAttribute");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Providers_Name",
                table: "Providers");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Providers_ReferenceId",
                table: "Providers");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Products_ReferenceId",
                table: "Products");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Links_ReferenceId",
                table: "Links");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Editions_ReferenceId",
                table: "Editions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EditionAttribute_ReferenceId",
                table: "EditionAttribute");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Categories_Name",
                table: "Categories");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Categories_ReferenceId",
                table: "Categories");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_AttributeNames_ReferenceId",
                table: "AttributeNames");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Providers",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: false,
                oldClrType: typeof(string));
        }
    }
}
