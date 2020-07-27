using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class CategoryInitial2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoryAttributes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    CategoryId = table.Column<int>(nullable: false),
                    AttributeNameId = table.Column<int>(nullable: false),
                    IsEditionAttribute = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryAttributes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryAttributes_AttributeNames_AttributeNameId",
                        column: x => x.AttributeNameId,
                        principalTable: "AttributeNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoryAttributes_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(336), new Guid("8c816339-f046-428e-a9ca-9d00e5cd9c90"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(340) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(389), new Guid("260632be-14f7-41a7-9b15-d50ceb247f12"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(390) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(394), new Guid("2d210c9b-60a0-4c13-996d-de2f3a4a8fe6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(395) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(398), new Guid("092f935e-9ed6-4fda-b6e4-ec22738fef2c"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(399) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(404), new Guid("86f1fd21-20a2-4b69-8aec-06e24f454cda"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(406) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(413), new Guid("7f92ceef-7e59-41c7-974a-1f197ec2527a"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(414) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(417), new Guid("aaca0ada-a008-4de9-8371-33d29f29893d"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(418) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(421), new Guid("a66fcef8-f75b-4953-8771-912650651766"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(422) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(426), new Guid("af232406-8318-49f6-a370-0a3d3559cf92"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(427) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(435), new Guid("830f49ef-9e1c-4096-8205-9d54d4c73fc6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(436) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(439), new Guid("ef09dd99-c896-4c67-a23c-87473a9ab6b8"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(441) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(443), new Guid("0aca24aa-92ad-433c-8d43-6653a9668e3a"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(445) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(447), new Guid("16f56461-6649-4ed7-ad08-1a761ac38318"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(449) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(456), new Guid("aab442d6-a678-42dc-9d7f-be6a864f4755"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(457) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(459), new Guid("fae5420d-0e69-428c-99dd-097a17503dd2"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(461) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(465), new Guid("2d1a18e5-4f99-4398-8093-61c180d1791b"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(466) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(469), new Guid("4ba51400-bc1e-4137-b2b1-da18b269833d"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(470) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(475), new Guid("66824a1f-69d8-489f-bfa2-498745625e58"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(476) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(479), new Guid("b519762e-7ee9-4908-b00a-48d323a9c47f"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(480) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(483), new Guid("3492506c-01b2-413e-b73c-ef10c42dc280"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(484) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(487), new Guid("4855318f-05e9-4e4f-85ab-b02bf4af8aa1"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(489) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(494), new Guid("450a5375-21b9-49a9-bcec-5ada8ff825aa"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(495) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(498), new Guid("90bde85e-99f8-4684-88d0-b4d71f4fb46a"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(499) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(502), new Guid("ca6223fb-dfed-43ee-bfbd-8871a22d2c50"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(503) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(506), new Guid("e26da4bd-49b1-4db9-925f-aa2797f2b528"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(507) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1584), new Guid("56335928-04aa-47b2-8d9e-7776da49d872"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1588) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1634), new Guid("6bb84eef-ecb3-41a5-8400-6820cb049bb2"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1636) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1639), new Guid("f9c5b6aa-91fc-4367-bb04-361201449f71"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1640) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1643), new Guid("68ea121d-cc64-4cb6-b19b-9a5566d5ac72"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1645) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1654), new Guid("2a014724-93fa-4ba7-b146-5b4044ca7208"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1655) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1658), new Guid("6a28f6e5-4700-4254-842d-e9dba5853915"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1659) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1663), new Guid("fc7240b3-bbed-4a79-9393-0ff986b60ad7"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1664) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1668), new Guid("339b99b2-45dc-4953-b48b-4f2d6e7e2b3f"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1669) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1675), new Guid("20eef873-6a63-4816-af8d-63717aa40780"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1676) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1679), new Guid("1f73cd58-c25d-443a-8156-5e5c48266c41"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1680) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1683), new Guid("e37832ea-8b9c-4b52-a9a4-f0801645b712"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1684) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1687), new Guid("11edc139-8311-4218-9a5e-ffa6dcb7709d"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1689) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1695), new Guid("2614d621-dc26-4048-99bc-87e434736325"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1696) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1699), new Guid("77fc4041-4874-4aee-8c23-8d2895bb3d42"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1700) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1704), new Guid("4bb7a0d1-bb17-40b4-b909-1156133819ab"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1706) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1710), new Guid("87cd754c-8e26-4a8a-b442-5aa48807c070"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1711) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1718), new Guid("900df095-37a9-4257-baaa-474ba7988513"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1719) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1722), new Guid("98c2de63-8bb3-42cb-84ff-ab5a40e42929"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1723) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1726), new Guid("8c6df049-2465-4219-b094-d618c044dd59"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1727) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1731), new Guid("c4f3ba62-09ac-411d-8b37-e99fbfbb031a"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1732) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1738), new Guid("1f4cb030-b441-4b0c-a04f-0f3a192975d7"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1739) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1742), new Guid("932e9afc-28bd-4b0c-b20c-86887cfe1c20"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1744) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1747), new Guid("29906e6f-4715-4c8f-9a88-a2096c0610c8"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1748) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1752), new Guid("ae63f2e6-b12d-4abb-9364-465b2df4eabd"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1753) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1758), new Guid("a96696d1-f009-4659-bc72-f2757dcc5769"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1760) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1762), new Guid("282def6c-565f-4588-bb43-3ef73c004ab6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1763) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1767), new Guid("54136746-052b-4467-809b-7c2d43c13742"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1768) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1771), new Guid("164dcaf4-334a-4fa9-8a5e-c7d889fcdcf7"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1773) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1778), new Guid("ff7c9928-ec7e-4ff7-a157-ed5c65b35fa2"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1779) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1782), new Guid("429b1961-8b28-46a1-b251-7dfcf6896dfc"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1784) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1787), new Guid("e0cfbac1-ba7e-416e-8689-2ac1383c3fb6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1788) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1791), new Guid("e420f2c0-2d05-48bb-9041-43e877471832"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1792) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1798), new Guid("f17f84e4-6c27-4e10-b5fc-64c358e0d085"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1799) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1802), new Guid("0f62d70a-1edd-4a4c-bab9-49b135e91634"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1803) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1806), new Guid("9c54c949-bde5-4024-a4e8-3374c6d7f825"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1807) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1810), new Guid("f9492eec-b274-445d-a811-bb62c52d361d"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1811) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1817), new Guid("9a2a37f7-a17b-459f-9329-33166c166917"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1818) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1821), new Guid("1c24d595-915e-43ba-9551-5f6417d61483"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1822) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1825), new Guid("4d595454-069f-40e4-8962-9f139f37148b"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1826) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1829), new Guid("33518f90-ffb3-4fd3-b026-5ecb85b61557"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1830) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1836), new Guid("aefded13-ca0b-4ee5-bcec-827704c772e0"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1837) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1840), new Guid("b6ab9195-d664-48c0-8ae0-8357e752d7fe"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1841) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1845), new Guid("eff67e2d-1b66-4162-8338-19534b487c37"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1846) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1849), new Guid("e1aba618-ec36-446d-a79a-cca64530a252"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1850) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1856), new Guid("a6103002-8959-400b-ae09-51e8c648723e"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1857) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1860), new Guid("9dc9dd1a-f777-4cd0-93fc-9458824086df"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1861) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1864), new Guid("3f4b1ef1-380a-41df-aab0-a0a1a1a787ee"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1865) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1868), new Guid("03d87b7e-7fd6-45d7-b3f3-10685fd0ecde"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1869) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1875), new Guid("3b311f8a-86a7-4c2e-8256-734f227a797c"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1876) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1879), new Guid("876d2640-02b3-4c16-8074-3f785b070f29"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1880) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1883), new Guid("299c0a04-a88c-481e-8f8b-d12917c84134"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1884) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1888), new Guid("eb8e50b9-0b21-459c-811c-ad7f64f7b527"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1889) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1896), new Guid("f978600f-c4b6-43a1-aebd-bd5752956a64"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1897) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1901), new Guid("00136034-3f2b-4cc0-a81f-b3c49e1a2003"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1902) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1907), new Guid("e73e9d39-398a-4ab5-8e6e-6150f57f7690"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1908) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1912), new Guid("84628218-4756-4b0d-9a0d-1ac9616ec241"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1913) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1918), new Guid("27c8aa05-266b-44e4-ab59-ff7f3a431170"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1919) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1923), new Guid("f4c25dc5-19e6-4a50-9988-2397a1802cef"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1924) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1927), new Guid("bfa4d819-eafa-4666-9cfb-eca8cd8ce0f2"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1928) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1931), new Guid("4ed2624a-fa87-43ca-9122-7d2e05d207b4"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1932) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1937), new Guid("07082067-2a15-43b9-a251-12018a61680f"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1938) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1941), new Guid("041fca8f-1910-434c-9b68-30977b2f2d44"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1942) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1945), new Guid("664b7a7b-9e08-4b4d-b695-ea05c9e095e4"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1946) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1950), new Guid("c96ece64-299d-4e58-96e2-752afb1d9a10"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1951) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1956), new Guid("e21824ed-d8ab-4baf-b3e9-4eb78024113c"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1957) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1960), new Guid("cb66b530-04fa-4571-b0f3-65438343cc91"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1961) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1964), new Guid("7222f08c-82d5-4ffe-a5d9-2350ca82e0e0"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1965) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1968), new Guid("7b61cbfe-133a-4a05-b513-5f30e6b54152"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1969) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1975), new Guid("c0a1b479-a5ae-45f2-99b7-4e8ffecd3785"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1976) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1979), new Guid("228f95e3-6140-4dfd-ad2c-5714a1214da6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1980) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1982), new Guid("48ca3432-5654-4f3f-852e-45d6473fc973"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1983) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1986), new Guid("1b0aab6b-0ef6-40ee-a196-3387c7820eab"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1987) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1993), new Guid("a750215d-a6f4-4b35-bfd9-52fd0fd941b5"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1994) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1997), new Guid("283de47c-75d3-401b-9dd4-7447ec87368a"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(1998) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2001), new Guid("bbf66e96-1b63-47e6-b67c-f5dbddf3191c"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2002) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2005), new Guid("b66648d3-6cd9-442b-bd5a-252857c16a4e"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2006) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2012), new Guid("7ccc5a89-5f3c-4338-b693-6dff9e3eeadb"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2013) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2016), new Guid("cfaa9830-dc4c-4b72-af30-7baac881c9c1"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2017) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2020), new Guid("4b9acff2-c87f-4a80-999b-f83e5fa581b8"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2021) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2024), new Guid("0ca2baeb-c0db-44d8-9cd3-02356d6f6e4b"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2025) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2030), new Guid("c0483264-c894-4228-925e-00cbaa0780ea"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2031) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2034), new Guid("ab1a3dd0-1a6e-47fd-9922-f68655ee3e12"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2035) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2039), new Guid("574280f8-4a47-47b4-9f47-af50e6a591da"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2039) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2042), new Guid("0d95901b-57ef-4cf1-aedd-66aebbe14598"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2043) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2049), new Guid("bf1f820b-7a92-412c-8ea4-98c6e3fd982e"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2050) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2053), new Guid("00c01c9d-ed4c-44fb-aeba-170f1295588a"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2054) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2057), new Guid("57580f0b-301b-469d-9dba-d53fbb780f88"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2058) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2061), new Guid("63d6f429-2f05-4556-8922-ca5a74236bc0"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2062) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2068), new Guid("22ee212f-4ab4-4f6c-9766-99e6109f1462"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2069) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2072), new Guid("d1aa8033-ac2f-4c10-abda-59c5cad0caf3"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2073) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2075), new Guid("2552af43-9a44-476e-bd1a-f2c828b69e26"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2076) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2079), new Guid("f49a83ed-b20f-4d91-a9dd-22e9c868ed16"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2080) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2086), new Guid("4a07907f-8dec-4cdd-b28d-ce1223478edd"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2087) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2090), new Guid("411076dd-63e8-4dd2-83d8-8faf2dab8776"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2091) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2094), new Guid("727be778-a47e-44a1-bb9f-d089337b703d"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2095) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2098), new Guid("7f9e3f3a-4a31-4647-bd46-165c440f712f"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2099) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2105), new Guid("ea8f4593-08db-413e-af17-720d9a50477a"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2165), new Guid("5e993e80-872c-4b2b-9646-b315851b192f"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2167) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2170), new Guid("02ed84e4-1e61-4a60-b38e-581732464f5f"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2171) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2174), new Guid("62d3c243-d9cf-4b70-bdc1-b3ab113eaa5d"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2175) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2180), new Guid("abdba1e1-c1e4-4f73-91d6-5e8429e87884"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2181) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2184), new Guid("006c1b38-9606-4f31-b2af-a7fe55335a20"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2185) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2188), new Guid("40145624-e8fc-4ee9-95ea-3a18691ec753"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2189) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2192), new Guid("13159844-b67b-4f98-b0e2-1df1b7289261"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2193) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2200), new Guid("0097ad10-f8e5-4b3e-8c1b-569445ea95bc"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2201) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2204), new Guid("0e64b350-071e-46c6-9338-717849007c62"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2205) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2209), new Guid("f9162063-e8d0-4f45-b65a-666bbe2cff47"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2210) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2213), new Guid("95f5d755-0093-47d7-9d0d-1114ad8d92a0"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2214) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2219), new Guid("838239c4-7a56-4237-b5cb-6b042946cef2"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2220) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2223), new Guid("a6621955-e154-4aff-9c78-4cabb9e86db7"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2224) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2227), new Guid("e7e75d3e-e395-411f-9903-970c9bd11bfa"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2231), new Guid("b18529a9-503a-4121-b75a-17448db178c7"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2232) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2238), new Guid("c5588f6a-57b1-4974-9a69-ce646a3163c6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2239) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2242), new Guid("ba03010a-c812-4000-85ab-0a2a5b4ee6e6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2243) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2246), new Guid("dcefccf3-e475-4e3f-854c-d5db2d96bdec"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2247) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2251), new Guid("221805dd-b36b-472c-9a46-438e4953c5f2"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2252) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2257), new Guid("cd56cee8-59ef-4ad3-a26f-7c50677c7454"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2258) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2261), new Guid("56874767-b5a2-4306-96e6-086ce68e08c6"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2262) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2265), new Guid("d5afcbe0-4e03-49e4-9445-a008aced7d6c"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2266) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2269), new Guid("6cba3bfe-5716-4119-849d-103de70ca9be"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2280), new Guid("5f8a37c0-67c4-436f-95b4-eb76cf5e197f"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2281) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2284), new Guid("555f3cf7-2256-4cef-b367-708940ddfaa1"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2285) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2288), new Guid("14367a8b-e9ba-4e74-b03c-9e406bc44450"), new DateTime(2020, 7, 27, 15, 53, 2, 902, DateTimeKind.Utc).AddTicks(2289) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), new Guid("96593331-62b4-4c3d-b5e8-b94668d5330d"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8949) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(9500), new Guid("2ad0e0d5-3e15-4f92-a3fc-979d0d76591d"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(9524) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(9547), new Guid("7570c1d1-64a7-4d59-ae62-80fe581ca67a"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(9548) });

            migrationBuilder.CreateIndex(
                name: "IX_CategoryAttributes_AttributeNameId",
                table: "CategoryAttributes",
                column: "AttributeNameId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryAttributes_CategoryId",
                table: "CategoryAttributes",
                column: "CategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategoryAttributes");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3448), new Guid("be5cce32-bd7b-4757-a82c-0bbc2b8477be"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3454) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3499), new Guid("01fbadec-71b7-4787-9918-92373a81d6ed"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3501) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3506), new Guid("b4ed9cca-d096-455c-8005-3c8ec7952e46"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3508) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3512), new Guid("6b5f13b5-8743-4406-8fc7-e2f2913db11b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3514) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3527), new Guid("580bcee0-0792-4358-9409-c57c6a2fc5d6"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3529) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3534), new Guid("18e76d0b-612c-478e-8fdd-a65134c651cb"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3536) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3542), new Guid("2422e7e8-66e5-4284-bbd7-0f4aa7124233"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3544) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3549), new Guid("7509c624-e04e-43d0-8ea0-9a59632169e4"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3550) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3560), new Guid("a4da65da-c709-45dc-b50c-bb6c691eff4b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3561) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3634), new Guid("2eeb9616-2c26-4287-b6e7-8be04c7d3d71"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3635) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3641), new Guid("747fe1bf-6414-4db3-9617-5608b5348be6"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3643) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3648), new Guid("6d1467c4-3270-4e09-9bcc-b67cac646155"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3650) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3659), new Guid("cb4163e8-a7ff-4efa-a363-516bcc07537b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3661) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3666), new Guid("fd4fc87c-e6e5-4310-8c17-aad2e57dfc0c"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3667) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3673), new Guid("57f1c507-be33-4a2e-b456-50ddfb5ff67f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3675) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3680), new Guid("b694a48c-080d-4f91-80c4-1b11aef240ae"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3682) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3691), new Guid("01d02589-7d7e-4a94-8602-f547d79598b6"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3693) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3698), new Guid("5cb66130-e6ff-4bca-9af6-1fe8a2cae057"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3700) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3705), new Guid("85697699-096f-4dae-af65-6208440c5ec4"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3707) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3712), new Guid("846ebe20-1398-47d9-936d-01e0942d326b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3714) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3722), new Guid("f65c6554-453a-4af2-809e-e7c5e5cb7e41"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3724) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3730), new Guid("2bd0f99c-333b-4818-8bf8-7eaa4fe798eb"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3731) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3736), new Guid("193130c4-2578-4179-9450-3905881a082c"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3738) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3742), new Guid("c3086215-7ebb-4aa5-bc4f-f2f8520d342f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3744) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3753), new Guid("e146b258-8e30-48ff-89a2-f701ab0d0907"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(3755) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5058), new Guid("6828e5a4-ab0e-432f-b469-87fa9d5a5b57"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5064) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5127), new Guid("86dab0be-8ed5-46a6-9fe5-b273cdd1af95"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5129) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5135), new Guid("d1b0e3fc-b2d1-499b-9e9f-5ca56419508f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5137) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5151), new Guid("e58c9796-a425-4ebd-86f5-1502dcbdcb16"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5153) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5157), new Guid("51512ba8-0aad-4991-9557-4a08d8b38fb0"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5159) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5165), new Guid("9186cb45-bebe-4b99-9dd7-3b3035efe9a0"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5167) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5172), new Guid("fdceb2de-062b-4320-813e-ece8d909ae43"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5174) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5184), new Guid("f1adefe7-103e-4512-95ef-d223f9f2eaf3"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5186) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5192), new Guid("06508d45-5bbd-4f8b-b9ce-5cd572bcb766"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5194) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5199), new Guid("ec57d2d3-a7ad-41e9-b977-c6bb1996cd0b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5201) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5206), new Guid("b78d9c5e-4b69-4052-b03e-f8a2f47e3ee8"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5208) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5217), new Guid("b6c0b858-2e15-4ddf-86ee-963aeb8bdcd2"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5219) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5224), new Guid("68453e62-f2eb-42b0-8d4f-d5a608ad6063"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5226) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5231), new Guid("41e39621-2a77-4d1d-9c35-1bb5ddf72aa5"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5233) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5237), new Guid("7de9367a-c251-4e3b-b7cf-58a40df6edf3"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5239) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5248), new Guid("097f4184-9aad-4918-b0db-29bcefbf39be"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5249) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5255), new Guid("a7cc7bf4-4fd6-4b77-b395-f2f79828790d"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5256) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5263), new Guid("78dc6b37-5d97-4820-82f9-472241832bce"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5265) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5270), new Guid("a53ea6b4-95e1-4d52-b1fa-c995b2b3ba8e"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5272) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5281), new Guid("d85447c3-3ab6-44e3-8aff-8b59f8bd5208"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5283) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5288), new Guid("d4894b3c-0ccd-4e2a-8ee1-6fcc29c139c7"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5289) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5295), new Guid("5fef21df-0845-46a1-854f-193beacb690a"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5297) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5302), new Guid("379e3b8d-f0cf-48f4-b8a6-c6a781ee7ed1"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5303) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5312), new Guid("a72c3794-8874-463c-86d9-1f8208a035b2"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5313) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5318), new Guid("472d43be-ab2c-4830-b0fd-34ea68a6cca3"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5320) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5325), new Guid("ae61f228-0dd7-4302-91c8-ef7da9ea125b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5327) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5332), new Guid("61c07256-c1d1-493e-9699-c393d28d420f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5334) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5343), new Guid("d4de792d-146d-4450-92d4-0cd623048a8e"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5344) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5350), new Guid("4b90967a-74da-447a-8b34-07958e6b7881"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5351) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5356), new Guid("03baec34-a590-4608-a658-fe4858e41356"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5358) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5363), new Guid("470af953-a473-4613-8733-5c57b00820bd"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5365) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5374), new Guid("4634dda2-b00b-4741-901d-e9c12a0a3588"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5376) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5381), new Guid("d3b13201-063b-4380-8e36-927159fe7dfa"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5383) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5387), new Guid("194f2822-3c35-49e9-aaaf-e3d7695df995"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5389) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5395), new Guid("5d641162-18b5-4f8b-9a31-c248d005eefd"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5396) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5406), new Guid("6db552aa-5770-4cb6-bab1-561d87222473"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5408) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5413), new Guid("db327909-b76d-4248-9c58-0bbc27d53da5"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5415) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5420), new Guid("2f310933-fa85-4a5b-8415-bd01a096a37b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5422) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5427), new Guid("8d982d08-0cdb-4d3d-b08e-61d8a07e2f54"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5429) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5438), new Guid("c447d076-9b84-461e-a939-1f648f7e2e8a"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5439) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5445), new Guid("f592e426-9aff-4fbb-91da-ae9bcb706264"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5446) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5451), new Guid("96b88f20-d3cd-4a24-a40b-10a0b7cd02cb"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5453) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5459), new Guid("a71495ea-0c6b-445f-ac36-8c7c07eb9cd8"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5461) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5469), new Guid("4050e1a9-3ddf-4fe1-8d99-64db86c617f8"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5471) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5475), new Guid("988feedb-85b9-484c-82d7-a86483df4ce5"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5477) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5483), new Guid("af573d08-378d-482e-952a-32cfdf139c7f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5484) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5489), new Guid("18df8d7e-7693-403c-a5d4-8116c3ad0ec0"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5491) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5500), new Guid("40f05210-64f7-407a-982c-243abe01cf02"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5502) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5507), new Guid("c2be4759-85d6-4261-9203-579397e7de9e"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5509) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5514), new Guid("a6dd8722-ab9c-460c-b3a8-213b0852edc9"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5516) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5522), new Guid("37344db2-33cd-4b56-a233-49a970034563"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5523) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5532), new Guid("36db05fd-b1b3-4f13-b566-4233363fbc4f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5534) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5540), new Guid("f1f6dc4a-e879-4101-a504-c527d34fd257"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5542) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5547), new Guid("fcc175c3-c9b9-423a-8ecf-edf923e1436f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5549) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5556), new Guid("9059ac18-acab-4570-94e1-80aeb3fc4766"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5558) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5568), new Guid("9da3107b-c9a9-45f7-97a1-8f0701537565"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5569) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5575), new Guid("8514aca1-caab-41e0-9a40-bccd7bd77d1f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5577) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5582), new Guid("98753d82-5cd4-4336-b31c-f4c47000e6aa"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5584) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5589), new Guid("f2bda6b2-a905-424a-b3fe-9b8d6d90799f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5591) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5599), new Guid("2fb8697d-fda3-4a41-85d7-76700d8d79c0"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5601) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5606), new Guid("a8170eec-01b7-4e00-8016-6dbbd150d416"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5608) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5613), new Guid("cf93d3cf-032d-42f3-a6cf-b27e1048845d"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5615) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5620), new Guid("df96da6b-65ef-4c38-b396-2af533c81e8a"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5621) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5631), new Guid("07357ebd-ad6f-4594-8c4b-eff5c1340c56"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5633) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5638), new Guid("39121caf-d2b8-4e67-a2e3-a5ba69c0a80d"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5640) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5645), new Guid("57ae1a5a-d3f2-4653-93dc-ac190aa6950d"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5646) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5651), new Guid("f867756c-4819-4ffd-b350-d9d2d090ecd4"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5653) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5662), new Guid("3a4e782d-1e3a-49c8-b8f7-56b6c58d76d6"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5663) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5668), new Guid("b74794bc-3d53-4611-9200-9c18b506ead1"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5670) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5675), new Guid("31b83c45-fb7d-4567-ae12-7830e060a2a3"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5677) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5682), new Guid("1eb42562-8909-4e05-82a3-9b3b65536238"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5683) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5692), new Guid("bc70f484-1126-4647-a72d-3b7754b82209"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5694) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5699), new Guid("b51dc2fe-b628-4a50-8e51-9dd28b455497"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5700) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5706), new Guid("1a8a2d4f-bd00-4108-b518-c8a0104170ee"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5708) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5713), new Guid("db04d70a-e0ce-4737-a9ca-d052bc1c4394"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5715) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5775), new Guid("278a4a97-6b65-42d3-9784-5a04898a3b69"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5777) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5782), new Guid("19016257-451b-46c0-b90f-18c7511c0757"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5784) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5789), new Guid("b3bb814d-575a-496f-9952-f3452ca94974"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5790) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5795), new Guid("5112dd4d-f10b-495e-a468-f5ddb9588059"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5797) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5806), new Guid("0f944192-f008-430a-ae14-f0bf498b9544"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5808) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5813), new Guid("8394d12a-50b4-4719-9949-0c5709f2cd53"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5814) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5819), new Guid("1fc50cc4-869d-4b30-abc6-f62f800e718b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5821) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5826), new Guid("616bf354-ba30-46a9-b0bd-fc3d7cf14466"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5828) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5837), new Guid("25e2747a-323c-4e13-9547-2f6de64ec96d"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5839) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5844), new Guid("609bb7e3-4eca-4996-a07f-2eb858cca52a"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5846) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5850), new Guid("d86315f5-c488-4dc0-a5fe-649515e1110b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5852) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5858), new Guid("40495101-b427-43d5-8756-fc0e682f43e8"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5859) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5869), new Guid("aa53219d-2025-4b49-84fa-2f5c4e8b19f7"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5870) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5876), new Guid("16fa35de-08a9-43b0-a19c-1bb58d03f61f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5877) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5883), new Guid("0a6dd065-7ba5-4d01-9020-89b1cb6c79b4"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5884) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5890), new Guid("5f134bcf-0cd9-4a8f-bae1-892d83d3d488"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5892) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5901), new Guid("d84a4816-3a41-416d-9513-7d0af91041df"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5902) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5908), new Guid("9781a51d-ceb7-4c96-b782-51fe4dc3dcbd"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5910) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5916), new Guid("86294cb3-a60e-4dcd-9125-9e9b40b0703b"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5917) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5922), new Guid("250b0766-30e5-449f-910b-27dd09062941"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5924) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5933), new Guid("b47de67c-8e27-47e2-96a7-2f16308b33d5"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5935) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5940), new Guid("5c107d11-13b4-44c9-bda7-814ad22b1e45"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5942) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5947), new Guid("33f1e005-38a5-47f6-8f53-4aa135951871"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5949) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5954), new Guid("1f97cbb1-c09f-4dc9-bfa0-7f6daaeeb0f9"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5956) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5966), new Guid("27f2fb90-22b5-415b-a61e-b1b09dfed160"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5967) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5972), new Guid("9457844f-3927-4579-89c2-6f42ace9e1d8"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5974) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5979), new Guid("e9ee49c8-7c25-48b6-8d26-a98d3ca6fcd9"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5981) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5986), new Guid("7e59a3cf-8e03-4755-8247-6483a8534f16"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5988) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5996), new Guid("8dd0146a-1cc7-48e2-b338-fb1107685eb2"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(5998) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6003), new Guid("5d65bba1-2032-4b3d-8c09-c38720f7dc06"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6005) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6010), new Guid("1310d8cc-ca0a-4932-b364-911783fa6be6"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6012) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6017), new Guid("56cf8dd2-e50e-4ff1-85fe-3035d0b09692"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6018) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6027), new Guid("65dcf762-0155-47f4-974a-3250d7b92ef1"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6029) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6034), new Guid("82e8e3cf-17a8-4711-b0dd-ff9635a5a4e8"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6036) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6041), new Guid("1d441525-1deb-4b61-b843-f2cfa58b8f5e"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6042) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6047), new Guid("2a8c7134-bdd9-4a92-a542-4a3c419910e3"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6049) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6058), new Guid("01314af6-f2f9-4915-98eb-c46c18f6a8ab"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6060) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6065), new Guid("6c0eb71c-4267-452e-b788-1db5701ed2e3"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6067) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6071), new Guid("11466970-f8f9-42e4-9502-38f7162ee473"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6073) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6078), new Guid("72c36840-f927-4ed0-a688-7cc76a71596d"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6080) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6089), new Guid("58d22145-d836-4a85-a897-81191e8a3a5e"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6091) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6096), new Guid("2c9ab7b4-f86a-49f1-be49-f6e618e33e98"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6097) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6103), new Guid("d36ebdba-ab77-4d6a-9750-debaae190d20"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6104) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6109), new Guid("535dd524-b85d-46df-a091-f2babca07840"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6111) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6120), new Guid("57bc990e-4083-468b-a0c1-312f5b6c49d0"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6122) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6127), new Guid("e06211e5-536d-4ea6-b4d0-fe71d7211950"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6129) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6134), new Guid("2ae20023-431b-42c3-9397-7ee288d8982f"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6136) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6141), new Guid("0cb85759-decd-4889-8f34-f00c0e8cce42"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(6142) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(1380), new Guid("42375c71-3487-4606-8269-3d7ed58c70e7"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(1900) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(2495), new Guid("7548c43b-804c-4df2-b851-8ffe9f9ac561"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(2511) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(2534), new Guid("71d0d780-4797-4dbf-84bf-fd1f644ff32c"), new DateTime(2020, 7, 27, 15, 42, 56, 114, DateTimeKind.Utc).AddTicks(2536) });
        }
    }
}
