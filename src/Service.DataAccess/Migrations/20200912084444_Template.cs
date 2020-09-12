using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class Template : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndText",
                table: "Providers");

            migrationBuilder.DropColumn(
                name: "PriceExpressions",
                table: "Providers");

            migrationBuilder.DropColumn(
                name: "StartText",
                table: "Providers");

            migrationBuilder.CreateTable(
                name: "ProcessingTemplate",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    ProviderId = table.Column<long>(nullable: false),
                    Sort = table.Column<int>(nullable: false),
                    StartText = table.Column<string>(nullable: true),
                    EndText = table.Column<string>(nullable: true),
                    PriceExpressions = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessingTemplate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcessingTemplate_Providers_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Providers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ProcessingTemplate",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "PriceExpressions", "ProviderId", "ReferenceId", "Sort", "StartText", "UpdatedDate" },
                values: new object[,]
                {
                    { 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "ourprice_shippingmessage", false, "\\d+.\\d\\d", 1L, new Guid("d36474c2-90c7-45bd-8ae9-57bbfd499f37"), 0, "a-size-medium a-color-price priceBlockBuyingPriceString", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 8L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\d+.\\d\\d", 8L, new Guid("898659df-034f-4f8e-bc33-72dc890cce51"), 0, "itemprop=\"price\"", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 7L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\d+.\\d\\d", 7L, new Guid("c8571f2b-214c-4045-b14c-a9d9799a7005"), 0, "VariationProductPrice", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 6L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\d+.\\d\\d", 6L, new Guid("51aa6a53-6e91-4a46-a996-20a0e1ad69f5"), 0, "class=\"price\"", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 9L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\d+.\\d\\d", 9L, new Guid("1c2babbd-dbe8-4a6a-88a4-93ae8fdfe3a2"), 0, "class=\"btn btn-inverse\"", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 4L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\d+.\\d\\d", 4L, new Guid("ceb9ee47-b3e4-4c33-8a11-dd697c5688f4"), 0, "data-product-price-without-tax", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</div>", false, "\\d+.\\d\\d", 3L, new Guid("6929ebed-23e4-4092-8efd-a65069bdd7db"), 0, "data-test=\"price", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 2L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "isum-shipCostDiv", false, "\\d+.\\d\\d", 2L, new Guid("9f9e50af-45d9-43b3-98d8-a29e27c81465"), 0, "u-flL w29 vi-price", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, "\\d+.\\d\\d", 5L, new Guid("153998ff-8ec4-492b-999a-e56137e6ab64"), 0, "product-price-386_clone", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 2L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 3L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 4L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 5L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 6L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 7L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 8L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 9L,
                column: "IsMixedIterations",
                value: false);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingTemplate_ProviderId",
                table: "ProcessingTemplate",
                column: "ProviderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcessingTemplate");

            migrationBuilder.AddColumn<string>(
                name: "EndText",
                table: "Providers",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PriceExpressions",
                table: "Providers",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartText",
                table: "Providers",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "EndText", "PriceExpressions", "StartText" },
                values: new object[] { "ourprice_shippingmessage", "\\d+.\\d\\d", "a-size-medium a-color-price priceBlockBuyingPriceString" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "isum-shipCostDiv", true, "\\d+.\\d\\d", "prcIsum_bidPrice" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 3L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "</div>", true, "\\d+.\\d\\d", "data-test=\"price" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 4L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "</span>", true, "\\d+.\\d\\d", "data-product-price-without-tax" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 5L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "</span>", true, "\\d+.\\d\\d", "product-price-386_clone" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 6L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "</span>", true, "\\d+.\\d\\d", "class=\"price\"" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 7L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "</span>", true, "\\d+.\\d\\d", "VariationProductPrice" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 8L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "</span>", true, "\\d+.\\d\\d", "itemprop=\"price\"" });

            migrationBuilder.UpdateData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: 9L,
                columns: new[] { "EndText", "IsMixedIterations", "PriceExpressions", "StartText" },
                values: new object[] { "</span>", true, "\\d+.\\d\\d", "class=\"btn btn-inverse\"" });
        }
    }
}
