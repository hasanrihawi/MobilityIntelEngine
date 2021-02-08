using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class ForceRead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ForceRead",
                table: "Links",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ForceRead",
                table: "Links");
        }
    }
}
