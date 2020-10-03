using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class changeMarketTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Markets",
                keyColumn: "Id",
                keyValue: 1L,
                column: "OpenAt",
                value: new TimeSpan(0, 12, 0, 0, 0));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Markets",
                keyColumn: "Id",
                keyValue: 1L,
                column: "OpenAt",
                value: new TimeSpan(0, 13, 0, 0, 0));
        }
    }
}
