using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class RenameBrandHourly : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BrandDaily");

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "Links",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp(6)",
                oldNullable: true)
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn);

            migrationBuilder.CreateTable(
                name: "BrandHourly",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    BrandId = table.Column<int>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false),
                    Ratio = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrandHourly", x => x.Id);
                    table.UniqueConstraint("AK_BrandHourly_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_BrandHourly_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 2, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new Guid("12a51b19-b135-4e6a-b469-b01be5a01b05"), 1, "https://www.ebay.com/itm/Apple-iPhone-XS-64GB-Gold-Unlocked-A1920-CDMA-GSM/224110085255?epid=11023704198&hash=item342e008487:g:XQEAAOSwlQhdJEL8", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("d3448fe9-d8d4-4caf-be4c-76b7645d7d21"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.CreateIndex(
                name: "IX_BrandHourly_BrandId",
                table: "BrandHourly",
                column: "BrandId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BrandHourly");

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Timestamp",
                table: "Links",
                type: "timestamp(6)",
                nullable: true,
                oldClrType: typeof(DateTime))
                .OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn);

            migrationBuilder.CreateTable(
                name: "BrandDaily",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Ratio = table.Column<double>(type: "double", nullable: false),
                    ReferenceId = table.Column<Guid>(type: "char(36)", nullable: false),
                    TimeFrame = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BrandDaily", x => x.Id);
                    table.UniqueConstraint("AK_BrandDaily_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_BrandDaily_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 2, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new Guid("12a51b19-b135-4e6a-b469-b01be5a01b05"), 1, "https://www.ebay.com/itm/Apple-iPhone-XS-64GB-Gold-Unlocked-A1920-CDMA-GSM/224110085255?epid=11023704198&hash=item342e008487:g:XQEAAOSwlQhdJEL8", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1, 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("d3448fe9-d8d4-4caf-be4c-76b7645d7d21"), 1, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.CreateIndex(
                name: "IX_BrandDaily_BrandId",
                table: "BrandDaily",
                column: "BrandId");
        }
    }
}
