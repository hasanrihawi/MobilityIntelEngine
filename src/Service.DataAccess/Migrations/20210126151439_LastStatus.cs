using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class LastStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LastActivityDescription",
                table: "Links",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastCall",
                table: "Links",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastStatus",
                table: "Links",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastActivityDescription",
                table: "Links");

            migrationBuilder.DropColumn(
                name: "LastCall",
                table: "Links");

            migrationBuilder.DropColumn(
                name: "LastStatus",
                table: "Links");
        }
    }
}
