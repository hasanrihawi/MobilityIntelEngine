using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class SeedingAttributeValues : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AttributeValues",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    AttributeNameId = table.Column<int>(nullable: false),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttributeValues_AttributeNames_AttributeNameId",
                        column: x => x.AttributeNameId,
                        principalTable: "AttributeNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6855), new Guid("de53e058-6913-4db1-bde8-bb5c5fafdf91"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6859) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6888), new Guid("69837ce4-439f-4cd6-8781-fffdc2e298a8"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6889) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6892), new Guid("875e6af3-c55c-4841-919b-d233c5d81542"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6893) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6896), "Headphones Connection", new Guid("6552dac6-d48b-4d5d-8ab2-79ffd48d2a90"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6897) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6914), new Guid("7ed32834-0bd6-4ede-93c2-5860905c9b12"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6915) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6917), "Game Edition", new Guid("2e6db500-8ae6-4057-b33a-1382e1ca2df1"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6918) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6920), new Guid("0aa3bd13-3cb4-416d-936b-89dc19a2ecdb"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6921) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6923), new Guid("072697e1-b816-4259-a735-abaa52af3874"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6924) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6926), new Guid("4401e1c1-619b-4935-863c-996534f154e2"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6927) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6929), new Guid("f00005ee-7af7-4696-88de-e1b2d2afb8e4"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6930) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6932), new Guid("98ae4d0b-b118-450c-962e-c36bd0970c1f"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6933) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6936), new Guid("a9c576e8-373b-4337-9ce5-97565708b4ae"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6936) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6942), new Guid("8be0f53c-c44e-4c88-b2a8-94698cfa028f"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6943) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6945), new Guid("39b314c7-3417-40b1-85a2-72ddd8214cce"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6946) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6948), new Guid("ccd090b7-d0b3-481d-9769-227718b19c95"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6949) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6951), new Guid("c14f47db-4739-4db1-8641-78e86bf94f09"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6952) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6954), new Guid("326679a9-d738-43bc-b465-30907064ee90"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6955) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6957), new Guid("519011e8-8df0-452c-aa00-84c30834aa8c"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6958) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6960), "Laptop Screen", new Guid("b2affd08-d33d-4f8f-8b11-cb083e646a9f"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6961) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6963), "Watch Size", new Guid("e9e9d5a5-574d-4d38-871c-315af8511d4b"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6964) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6969), new Guid("931be26f-0fe0-4f17-b45e-3e8838da993c"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6970) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6972), new Guid("9c436a7b-4833-4d57-8a1a-07ab199bb9f5"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6973) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6975), new Guid("63fcd590-5ce1-4eb3-93f6-d0907f66df99"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6976) });

            migrationBuilder.InsertData(
                table: "AttributeNames",
                columns: new[] { "Id", "CreateDate", "IsDeleted", "Name", "ReferenceId", "UpdateDate" },
                values: new object[,]
                {
                    { 25, new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6981), false, "TV Size", new Guid("63cf8815-1639-46e3-ba45-ade7c74d2359"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6982) },
                    { 24, new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6978), false, "HDD", new Guid("1ca017d5-1afb-40c9-b079-c01f43d110c2"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6979) }
                });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(5471), new Guid("8ef7ac31-d25e-462e-a93d-ba1ecaff5e0b"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(5838) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6233), new Guid("2afde0d4-e612-4de2-bfab-9a86af20bf3e"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6246) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6262), new Guid("e484e99c-5183-4f13-8c04-dbf9e5124501"), new DateTime(2020, 7, 25, 11, 53, 34, 104, DateTimeKind.Utc).AddTicks(6263) });

            migrationBuilder.CreateIndex(
                name: "IX_AttributeValues_AttributeNameId",
                table: "AttributeValues",
                column: "AttributeNameId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttributeValues");

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5138), new Guid("25c50c05-d012-4204-9bd2-7471d95ea2c2"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5142) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5173), new Guid("f9cd0601-d23d-4213-9e6d-04b59f1bc587"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5174) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5191), new Guid("384c85b9-94f0-44b6-a9be-0f2562ecb88f"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5192) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5194), "Connection", new Guid("12ce888d-f578-47ad-bead-2464be049a67"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5195) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5197), new Guid("149cdcb5-4973-4283-8951-cbea19e26088"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5198) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5200), "Edition", new Guid("cddce976-26f0-44ee-8053-22085c464294"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5201) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5203), new Guid("3faff928-213c-4987-849c-850ea7692f02"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5204) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5206), new Guid("61293bf7-c094-44ec-a362-3c2903b2e5a6"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5207) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5209), new Guid("07da3c85-361b-49f5-9a35-e1b37d987419"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5210) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5212), new Guid("c25312bc-fa82-4019-91c9-83b876f14d46"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5213) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5219), new Guid("4f1d545b-6e4d-4dec-adb2-1c73c03c29a8"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5219) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5222), new Guid("ca2fe179-a804-4dec-9ce5-4606984a0374"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5223) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5225), new Guid("77e14c3c-9425-4e6b-8d06-7e6e095c4815"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5225) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5228), new Guid("5c917219-9d83-418f-9a71-10988b3f0069"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5229) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5231), new Guid("274dacbb-cd97-4910-a54a-d9799f9d351f"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5232) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5234), new Guid("8e1bc7e9-f520-4f26-a1fe-7e5c20267200"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5235) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5237), new Guid("bb4bcb0e-042d-430c-b0e5-8010ad876c15"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5238) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5240), new Guid("f60a75a4-a5e2-4c51-9f59-7f2a7fc40619"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5241) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5245), "Screen", new Guid("9e0ec3f7-c864-4759-a13d-aae9c1dc30fc"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5246) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "Name", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5248), "Size", new Guid("01e27cb1-3e91-4152-ac3f-e64079e42a21"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5249) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5251), new Guid("b2b46c69-9edd-412f-91a1-094d05731bd1"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5252) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5254), new Guid("92a122d8-1c33-4cb5-b3b7-be305f91edaf"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5255) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5257), new Guid("d72c8ac7-a866-4f91-a49c-3792122b1521"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(5258) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(3734), new Guid("0764b1ae-480f-4144-a0cb-93ebb993c344"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(4103) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(4492), new Guid("5102c1f7-d3a1-4564-b349-3d824d6e60f0"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(4503) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(4514), new Guid("141e3c15-6013-476d-a6e9-0b6efa9a9cf7"), new DateTime(2020, 7, 25, 8, 38, 20, 7, DateTimeKind.Utc).AddTicks(4516) });
        }
    }
}
