using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class modifyIteration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 1L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 2L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 3L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 4L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 5L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 6L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 7L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 8L,
                column: "IterationPeriodByMinutes",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 9L,
                column: "IterationPeriodByMinutes",
                value: 30);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 1L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 2L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 3L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 4L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 5L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 6L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 7L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 8L,
                column: "IterationPeriodByMinutes",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 9L,
                column: "IterationPeriodByMinutes",
                value: 15);
        }
    }
}
