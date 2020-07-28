using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class CategoryInitial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Brands",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext CHARACTER SET utf8mb4",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9229), new Guid("4bcf200e-09e7-43b6-97b3-91c65154282b"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9233) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9262), new Guid("1c5acc91-e937-460d-97ae-bbddf17b9c09"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9263) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9267), new Guid("b7ff2702-c082-4f3a-a067-52ac1b2d14af"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9268) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9271), new Guid("86298a09-e53e-427c-805b-c0a4e47bb8a8"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9272) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9279), new Guid("5f48877b-4bec-4c63-adc4-7f5a6db1dd4b"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9280) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9283), new Guid("d26d867b-d363-4f29-b801-3c3c9c60d511"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9284) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9287), new Guid("af30a38d-64e3-4ca6-a457-cde7327728ad"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9288) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9291), new Guid("4276eff9-0d08-428e-a28b-7139f06127e2"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9292) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9298), new Guid("00d72fe7-08ff-4503-8498-b154cab82f10"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9299) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9302), new Guid("5cb1edfb-3318-4f29-964a-ebc74add64c1"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9303) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9305), new Guid("1e91d3dd-92ff-4335-8e01-781cb0b2998c"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9306) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9309), new Guid("85e1f2a6-d2eb-42cb-9af2-770c523381df"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9310) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9315), new Guid("5f46fe82-2c54-4c72-9ef4-f1f519a155b1"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9316) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9319), new Guid("1ba65b86-0208-488e-b97e-99794215aeb9"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9320) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9323), new Guid("70fd979f-ff4d-44aa-a3fb-0dd2b06cb993"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9324) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9327), new Guid("578ee19b-0871-4686-9582-285d97e29a1b"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9328) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9333), new Guid("ed0dc72d-6919-4307-97f4-a9e86a39d431"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9334) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9337), new Guid("13405fc0-114b-46eb-9c4e-59bbc2a3a7f9"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9338) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9340), new Guid("de77aa65-24a6-46b5-86f6-71711e883495"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9341) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9344), new Guid("420856f9-e1f8-4cff-ace0-ea70101cacea"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9345) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9350), new Guid("f5589d2f-e8f2-4d4d-a914-d4fd12535106"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9351) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9353), new Guid("9d8a7eb0-d5be-40a8-8f5e-9f6cd3f27682"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9354) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9357), new Guid("b6c74e70-e973-4198-a4c1-43935e0aaff9"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9358) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9361), new Guid("ffea4133-3f17-4b30-a5ae-f7dd237dd875"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9362) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9367), new Guid("a8fd34af-38b9-4f60-876f-a2575b24e51a"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(9368) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(165), new Guid("bf650f65-1a3f-413d-98de-608566976537"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(169) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(205), new Guid("f5fedfcd-6281-4c53-b6d6-4f1353775239"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(206) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(209), new Guid("c68e1917-3bf6-4cdf-8ca8-f9c8758f393c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(210) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(218), new Guid("16e684f6-4c0b-4633-ab2e-a28fb0aa6265"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(219) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(222), new Guid("58b6a9f3-8060-42fb-b988-a15b9fbde2ab"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(223) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(225), new Guid("39e54f31-1aa2-4657-8a74-79c9190e7a8f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(226) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(230), new Guid("b67827bc-176d-4b4e-82e9-7dbc77c1a624"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(231) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(237), new Guid("06dab65d-5ebb-4207-b11d-27afb5f76fca"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(238) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(240), new Guid("e22ff0dd-1332-44ab-a823-8b396f7bd7c9"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(241) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(244), new Guid("2ab0b605-d760-41c4-8bce-39ddb8509ac3"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(245) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(248), new Guid("6ce25909-2126-46d5-8839-dced33af8088"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(249) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(254), new Guid("01d87e0f-df13-4af1-979f-3283ca8fe9d2"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(255) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(258), new Guid("bb60d5dc-38ef-4121-9b35-94cdc3d6e316"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(258) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(261), new Guid("e51905e5-8c26-46cb-ac2f-1899e8be6b5f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(262) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(266), new Guid("a20a330d-10ad-4e73-8ffd-c6a4b369a73b"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(267) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(272), new Guid("6b318253-0855-4bb1-b7ad-eaf682696945"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(272) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(275), new Guid("67059394-9733-40a9-8c6e-31b98b1cff94"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(276) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(281), new Guid("bf89ed7a-2581-4005-b596-73c07557e609"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(282) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(284), new Guid("5c9e00f0-c000-4b32-9599-10b4d9819f2f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(285) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(290), new Guid("467bcc8b-8cae-4505-a941-55e2e7e44a4c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(291) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(294), new Guid("00ec5589-fef6-4ae6-808d-d8c8b55ad1be"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(295) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(297), new Guid("ef0dd612-b693-44fb-ad75-9e3502d5647b"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(298) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(301), new Guid("7823d538-bcdd-4975-8df3-a9c602abaf28"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(302) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(307), new Guid("74c2ccd5-3b31-4cf8-8215-deb9de6f013f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(308) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(311), new Guid("11c9dc3e-bbe9-4a6b-ab04-d6ddc58007e7"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(312) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(314), new Guid("dd604357-53f2-4750-8506-e9ccd9353815"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(315) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(318), new Guid("8a49dc0b-a6c8-47be-94e9-6dc240f63988"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(319) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(324), new Guid("215e3832-6493-41b4-9790-6ea512806828"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(325) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(328), new Guid("214fd9fc-2cf3-4283-9ad8-37f531c49a48"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(329) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(331), new Guid("ffc87ca2-84f5-4c35-a408-4c1360e5891e"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(332) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(335), new Guid("328ca6dc-ad78-477d-bffa-649377eb02f4"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(336) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(341), new Guid("a64c1ccc-322c-497d-a5aa-13f9623fa113"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(342) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(345), new Guid("ca7bbd4e-782a-4ec8-b5ac-fbeb5a03edf2"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(346) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(348), new Guid("594559bd-1ed5-474d-a94e-49eb157136aa"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(349) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(353), new Guid("c6d21d26-b43e-4600-927b-39f775ae5f29"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(354) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(359), new Guid("7e1fc269-de4b-470d-b2d9-4a7e93e2537d"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(359) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(362), new Guid("ab0f1542-6707-4a2b-bdfb-ac7b262c0f36"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(363) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(366), new Guid("3bd0590f-3a69-4049-866d-c6470489c133"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(367) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(369), new Guid("3a07af9a-ab2e-470b-8999-117e1e91328f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(370) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(375), new Guid("ba0c3c32-4dad-44e2-877d-c7cc9c97cc77"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(376) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(379), new Guid("e00e5efd-cece-476e-bc2b-c0b127c4e19a"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(380) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(382), new Guid("2b4e4811-9cc3-4aa0-84b8-804720392e0f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(383) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(387), new Guid("18506db3-533a-4a96-90f1-2bfcdd5eee46"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(387) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(392), new Guid("5ecffa96-a314-4605-9c2a-d61cde55f64e"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(393) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(396), new Guid("27738e4a-84c2-4495-8433-50439f34244d"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(397) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(399), new Guid("628dddd6-9a16-4a2f-bd72-d0845debbe9c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(400) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(403), new Guid("72b299ec-ec5e-433e-a60d-eb4111824b10"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(404) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(501), new Guid("72f662c8-d3e5-4413-a292-5955cbfa1dd2"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(502) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(505), new Guid("3dee30e5-d374-47ea-8279-b641fe48f80a"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(506) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(509), new Guid("6cf69249-244d-43c3-ac0c-e97950af74f8"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(509) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(513), new Guid("731da425-e912-43a9-9b27-2084d6e60aa2"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(514) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(519), new Guid("1b8993a2-40fd-41de-9bbd-d14ac5447032"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(520) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(523), new Guid("6fed1bd2-5b95-42fe-ad2c-026443b3c50d"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(524) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(527), new Guid("e50247e3-b8f3-4d78-b191-dec26dfbe352"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(528) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(531), new Guid("0a9e11be-1d3b-4f57-9fd5-93a05743c4b0"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(532) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(537), new Guid("30190001-8ddd-4fc0-9836-84fdf8c3ebe8"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(538) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(541), new Guid("5f5f8294-18d1-4f0d-a268-497f1419bfbb"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(542) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(547), new Guid("6329d656-0f3c-4215-b624-5af966bf5656"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(548) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(551), new Guid("009a3a13-b610-4871-9792-09757461127d"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(551) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(557), new Guid("4d871721-1840-4d74-86dd-091469f00db4"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(558) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(561), new Guid("824ac740-85af-42c6-8c89-ecd9422fc2b5"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(562) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(565), new Guid("588590db-c34f-42e3-bee2-639eca9aef52"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(565) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(568), new Guid("36fbe964-2861-4b0f-a414-7638a036831d"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(569) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(575), new Guid("3e0c37ec-204a-4ece-9f4d-7b120daff7ac"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(576) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(578), new Guid("3690026f-bc29-4844-b367-202cfc4774e6"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(579) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(582), new Guid("6482cd89-cb54-4a43-8355-c1cfa0975d3f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(583) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(586), new Guid("5ba1a797-014c-420f-97da-ddde41b71c4b"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(586) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(592), new Guid("ba4796c5-19b6-4ec6-9b9e-165cb9290deb"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(592) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(595), new Guid("97c4b065-8d5f-44e8-92b0-0cca102096a6"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(596) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(599), new Guid("3c3e071c-cbdb-4b79-8acf-e8470315fcf0"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(602), new Guid("6cd5a670-753b-4ea8-9f9a-2fa7b789f993"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(603) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(609), new Guid("32832d1f-883e-45ec-b278-278550a80ef6"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(609) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(612), new Guid("6618ee89-36a6-4338-a0fa-0a1e493773e8"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(613) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(616), new Guid("88c761ea-7d87-41e7-8010-68ae8b5581f7"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(617) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(619), new Guid("a850b35e-2968-4692-9934-48e5765d9911"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(620) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(625), new Guid("538fa7b2-0c4b-43fd-b37d-8b39ddc8b805"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(626) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(629), new Guid("c8429801-968d-4e76-a1ff-ea15379db7c4"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(630) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(632), new Guid("defcce14-27cf-4694-8655-15758697bfae"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(633) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(636), new Guid("3455e4fd-2c2c-4f35-89f2-99f174c89685"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(637) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(642), new Guid("a95724bb-e926-43b9-b762-7d7c26c7b67c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(643) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(646), new Guid("77acee60-1a9b-47bc-b5eb-368e37549989"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(646) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(649), new Guid("143fa109-7194-4807-966d-023559c75da5"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(650) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(653), new Guid("4cdc4b70-747a-4398-a98c-86bf4d76e278"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(654) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(659), new Guid("d2393d62-ea25-4633-a84d-c1bf2b22d716"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(659) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(663), new Guid("962b4173-b161-49d3-8544-f3017fb92a0a"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(664) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(666), new Guid("b78379ed-adbd-4c2c-9ede-6c632b028af8"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(667) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(670), new Guid("24067576-b5cb-439f-a012-efb51db1613c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(671) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(676), new Guid("a3d71546-f693-4ed7-b39c-9f0ed785266e"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(677) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(680), new Guid("cf7c179c-a8a3-4a60-8740-f4a3fac33549"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(680) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(683), new Guid("f79d11e9-e327-415d-876d-898c5841923c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(684) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(687), new Guid("b65ce788-c851-469f-bbbf-50e93286fcf1"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(688) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(693), new Guid("8b1a627e-c0b6-42b5-bb86-9642f0e4796a"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(694) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(697), new Guid("b36b1923-ed91-4cb4-a2b3-44e22eea5ef7"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(698) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(701), new Guid("312e7982-d46b-4137-999b-a11a9c317391"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(701) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(704), new Guid("3f1755da-e3e3-4a3b-b7e3-7616b9db7c37"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(705) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(710), new Guid("cc9455c6-fbb2-44f3-8807-7bccde289be9"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(711) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(714), new Guid("42be73b1-0116-4fe0-bb4f-d6cef72b9c99"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(715) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(728), new Guid("fd4e7028-0fd3-4a16-93e6-22d0cadfcb68"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(730) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(732), new Guid("8f236917-279c-4129-9673-f326f4c29c62"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(733) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(739), new Guid("634479f1-4b9c-4f33-a466-e7847de78440"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(740) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(742), new Guid("c2408d08-ddb1-42cb-a0fe-9e8bc5ba9795"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(743) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(746), new Guid("fef7e00a-67bb-43ae-9bf4-f19141ad06ee"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(747) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(749), new Guid("82f10ef3-f59e-4d5f-8d04-d6cea4e08954"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(750) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(755), new Guid("2c7757e1-13b7-476f-8c56-0a9610792a49"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(756) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(760), new Guid("88c45928-6e69-4b2c-9e68-7151ba93000c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(761) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(763), new Guid("ae1040c4-7535-48c9-ad2d-a3190d5b3748"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(764) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(767), new Guid("dc4f4540-977a-4c69-963f-2b80a337e6ca"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(768) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(773), new Guid("a199f2ae-8a1f-4feb-9c2d-23b7d287940b"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(774) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(777), new Guid("bb401509-cc64-448d-af5b-63a49eeafd46"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(778) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(781), new Guid("f5caf9e8-4ffd-4831-88b9-a37e1acee37d"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(781) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(784), new Guid("de704624-c043-4c40-b743-61bf13378677"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(785) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(790), new Guid("96407ce4-08af-41c7-90a3-2a6fd86cf32f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(791) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(794), new Guid("409fb670-4a73-4211-9da2-9b4ea55c4ced"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(795) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(798), new Guid("48a67de0-40bd-4270-a8da-c142ee88fafc"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(799) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(801), new Guid("8888594d-a3a0-42d3-942b-8933b725bc79"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(802) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(809), new Guid("2f6f1d2b-37cc-48fe-a2fa-0168976f182d"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(810) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(814), new Guid("38368327-46d8-4a4b-aa4f-b889ca1187f1"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(815) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(819), new Guid("602aafbd-8442-480f-9233-db3fd707e04a"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(820) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(925), new Guid("03919c70-a9a7-4a44-bf74-ddf68f49d7b8"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(927) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(935), new Guid("fd0268b3-2a6b-4963-98a9-18e4a658236f"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(936) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(941), new Guid("3e833927-bca9-4495-8d84-ed7422d4bc0c"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(942) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(946), new Guid("ffc6a855-7d37-4f0d-9671-25569dc70ae7"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(947) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(952), new Guid("bddda3fe-a199-4c66-a5bc-f2f9e87a81df"), new DateTime(2020, 7, 27, 15, 34, 53, 406, DateTimeKind.Utc).AddTicks(953) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(7820), new Guid("d5d32ff6-3ff9-40b1-90f4-f527af5f2d8f"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(8220) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(8603), new Guid("d7abcf1a-b05b-45cf-82c7-3ffe057b69c0"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(8616) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(8629), new Guid("e213b3c3-f1fd-47da-ae3f-c8e112b448a0"), new DateTime(2020, 7, 27, 15, 34, 53, 405, DateTimeKind.Utc).AddTicks(8630) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Brands",
                type: "longtext CHARACTER SET utf8mb4",
                nullable: true,
                oldClrType: typeof(string));

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3094), new Guid("46d0852d-99f3-46d0-a5aa-8b491a6bfc7c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3098) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3130), new Guid("1c68b62c-9425-4b44-afe0-108a89acc2f3"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3131) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3134), new Guid("48ec6ae0-eedf-4745-97ce-a0898d780141"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3135) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3137), new Guid("edc31b0d-edc1-42b3-be19-8b86057dc0b6"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3138) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3141), new Guid("4d420f06-b7b7-49f0-b596-c3dc3269b093"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3142) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3151), new Guid("e359b630-c463-4461-a722-a31db4481b36"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3152) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3154), new Guid("8d8910b7-b596-47a7-99ff-5a78b9cd3e18"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3155) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3157), new Guid("0afc5946-1b05-4e71-bb82-906a6379fc92"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3158) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3160), new Guid("07bdbb5e-56de-430e-a785-8ef1e1735116"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3161) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3163), new Guid("f8c259cb-544e-4ac5-872c-2aadd8fd67bf"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3164) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3167), new Guid("f38429f8-2dfb-4d79-b674-b36a91e22c01"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3168) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3170), new Guid("aa592e38-0e30-471a-a969-0ba26c2b4abe"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3171) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3173), new Guid("a08e5b09-0a2b-4994-a1f7-df8ada06d636"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3174) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3179), new Guid("1e3a92c9-0d44-40fe-b45e-c585df6c80ce"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3181) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3183), new Guid("a33fd8d7-2e31-48f0-a734-ad1d4dc3ff48"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3184) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3186), new Guid("96f40705-9831-46c1-8aeb-c5a5c45e6c38"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3187) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3189), new Guid("fd42b7be-92c8-4925-b1d4-7b54614a3a60"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3190) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3192), new Guid("7e523223-ce64-45c6-9f99-010a4bb08b46"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3193) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3196), new Guid("73b822b8-fd15-4b5c-88d0-b966785864af"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3196) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3199), new Guid("4b592e3b-7a0e-46cd-9d01-1c22bdc0b40e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3200) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3202), new Guid("7a142530-6870-4238-9414-10c289142b07"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3203) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3208), new Guid("1ca24215-a298-4d7f-bab3-a68f11b6bf93"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3209) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3211), new Guid("a37fda72-7e9b-4aad-9186-6ab3f3e6efdd"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3212) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3215), new Guid("9c67cec0-3202-4301-a3c0-c5dc8c3ac467"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3215) });

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3218), new Guid("abc8f2fd-4c29-4b00-bda0-2ae4fa9f4fe9"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(3219) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4087), new Guid("8032e29f-11c8-43bb-bd14-f1da34dcfebb"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4091) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4129), new Guid("5f437b05-0eff-44c7-8899-e539152a0ca1"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4130) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4133), new Guid("0a8aebcd-91cc-4dc7-ab9f-c7ff5345e2a5"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4134) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4137), new Guid("8aec125d-07d8-4ff9-908d-a61c5ae145a1"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4138) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4145), new Guid("ba42ec91-6616-4888-8f1c-9b0aa2a17750"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4147) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4149), new Guid("f8c04d29-2afe-4fd6-be37-5c365f9f24ee"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4150) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4152), new Guid("393bc3eb-2261-4ca1-a7b5-4f2bea63bc2b"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4153) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4156), new Guid("4124c5b8-5864-47ce-94a1-6e01610cf328"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4157) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4159), new Guid("4e0cf77e-0af3-4d45-b6a1-bfa63ecb8eb1"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4160) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4163), new Guid("7bd069f3-52c3-479c-96d9-f920d1193966"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4164) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4166), new Guid("068ac6b7-77dc-4117-a675-9cc96b5d50c7"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4167) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4169), new Guid("ac211d2d-de0f-41cd-9fca-e1ece4485a97"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4170) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4175), new Guid("a74d5eed-15dd-4c35-bca9-53d2ac9fb452"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4176) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4178), new Guid("f3e6e2a2-de9a-4c7c-b424-c7a2a88467d7"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4179) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4181), new Guid("3766cba8-6852-4477-90bc-81a5da1c80b3"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4182) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4184), new Guid("99ec6fd5-7347-4591-b0ca-50abbf08b2ff"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4185) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4187), new Guid("f98e529f-b2e7-4a6e-9c69-be26f1700381"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4188) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4191), new Guid("7b213303-0098-4dfa-8b29-6fa0695e4898"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4192) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4194), new Guid("75b5ce54-f9a9-4e29-aa98-9ff82d1434d8"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4195) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4197), new Guid("d3fc53d3-2ca2-4cbd-ad61-9160ddc9c108"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4198) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4203), new Guid("5e7990d2-f49b-4652-835a-92009c3b9c42"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4204) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4208), new Guid("aef31d3c-7489-44aa-855a-e74ca05460a0"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4209) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4211), new Guid("0ac6cf56-1fd9-4cff-8686-07f596bd617d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4212) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4214), new Guid("6ed4bc99-b458-45de-b594-683a41816eaa"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4215) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4217), new Guid("82d69699-cd72-4ee6-af64-3f96c6a8b6b6"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4218) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4220), new Guid("a81d17ff-a11e-4355-8df2-e67311e89ba3"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4221) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4224), new Guid("bf71d64a-3e8c-489f-8c5e-9dab7b6c7a2a"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4225) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4227), new Guid("5e44dbb4-da15-499a-9fbb-af661fe3cff1"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4228) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4233), new Guid("bf5cc42f-4922-43c1-8e9c-62a75f93573b"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4235) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4237), new Guid("ab9475eb-d964-492f-8e8e-173526850951"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4238) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4240), new Guid("6668f754-8cd2-4caa-b302-46dfb83712cb"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4241) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4243), new Guid("7c46875d-eadc-4d4b-9e95-9ac55e066014"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4244) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4246), new Guid("710e4bd3-9679-4d8d-9668-854a76851efd"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4247) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4249), new Guid("53d3127a-0bbb-48c1-9d26-0ec577b035ed"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4250) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4252), new Guid("4ceeef3f-e8eb-4269-91c0-90869417588d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4253) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4255), new Guid("4223cfe3-262d-49c6-ac6d-48701168a498"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4256) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4261), new Guid("d8cfe4d4-73b9-4b9a-ac40-b8e070ffbf3d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4262) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4264), new Guid("be83fc68-b7a3-431c-99b5-483fa0524b2d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4265) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4267), new Guid("75ffa1e8-eb8a-40bd-be07-7f8913a62a80"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4268) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4270), new Guid("d52151a4-1784-4938-be96-fcfb8c4e7971"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4271) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4273), new Guid("c0f21707-6970-466b-a86a-0ec1c60a6515"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4274) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4276), new Guid("325ecf2d-c5ac-4685-8ac3-2920c53d4104"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4277) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4279), new Guid("ab0ca41b-a725-4a9f-841e-c4c45307455b"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4280) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4282), new Guid("bc020ca8-c588-47bf-a4bf-3141e4b38050"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4283) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4288), new Guid("245ee5ac-fbac-45bc-819c-f5fa49747b57"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4289) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4344), new Guid("231e1c6c-f6e9-42c9-bff2-22442911ce37"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4345) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4347), new Guid("e7cb239e-c9d1-4cd6-a693-8cf0623e9701"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4348) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4350), new Guid("6ac092e7-be9e-42a2-8038-b678e1d73d7c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4351) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4353), new Guid("25660db5-9e80-4237-b384-7d84eaafe412"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4354) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4356), new Guid("8487aa8a-ccdb-42eb-ba64-2a41a3b9ee99"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4357) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4359), new Guid("88dd0ceb-d7f1-4f18-8789-72da0b91fb9c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4360) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4362), new Guid("3c34f54f-519a-4671-a1a8-4724e6fa4e5e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4363) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4369), new Guid("85306945-75f8-4137-8dea-1b8bc876a18c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4370) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4372), new Guid("4195aacb-ff32-4cd5-ae54-a155eaa94554"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4373) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4376), new Guid("100cd312-203c-4534-bec8-1d9888ad8400"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4377) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4380), new Guid("cf57b3d5-9b57-4755-a4c1-daa6ad070b8f"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4381) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4383), new Guid("42e5a62b-9b89-4375-aca2-e971ff5affef"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4384) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4386), new Guid("13738f23-ab41-4cd5-a3a0-25eeb6e1131d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4387) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4390), new Guid("7f7ea127-bbca-4ebd-8510-0d20ef6d825a"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4391) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4393), new Guid("c3a3b22b-d8d3-44cd-9eaa-21b65d1ddaac"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4394) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4399), new Guid("84045410-7699-4fc6-8320-dce2fb135250"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4400) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4402), new Guid("008bd7ef-8a3a-422a-ab0d-74b76605fd3c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4403) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4405), new Guid("1b312b4e-e848-4715-a41f-6985f3a410be"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4406) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4408), new Guid("d2853931-b25a-48e0-855a-5960f4ffcd55"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4409) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4411), new Guid("df7e1710-d181-4bc7-be6c-e8fcc23332d1"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4412) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4414), new Guid("821fbd64-ae25-4964-a1c6-1e1b2417b987"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4415) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4418), new Guid("3ff0818e-dc7e-45ac-9430-4608bde15f2e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4419) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4421), new Guid("23cbe644-fada-48a5-b605-2acd86185223"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4422) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4426), new Guid("2e52afcd-057c-4c23-84ac-86545ed8b950"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4428) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4430), new Guid("c9e142ad-bcd0-4d81-9fa8-86ef9eea8aed"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4431) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4433), new Guid("e9be1cc4-25c4-4a8e-aba9-fd9b42611eca"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4434) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4436), new Guid("7a2a4eeb-a1d2-47ed-87c2-dbf3b6739b74"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4437) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4439), new Guid("1258d29e-2c88-47ab-9c67-de473282047c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4440) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4442), new Guid("8f5a061b-822d-4550-8933-20f8514f7f6d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4443) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4446), new Guid("349e7fc7-3929-4a42-a2e8-9059f8eb4920"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4447) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4449), new Guid("e1b2161e-4a26-44c3-89ec-dede405133b1"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4450) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4455), new Guid("5df0e68f-2112-4fc0-985c-45d82dea9e31"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4456) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4458), new Guid("2860c58a-13e4-4e67-8841-493aadcb8257"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4459) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4461), new Guid("9efa7554-5b75-462c-a6cc-d7b2e20bb01c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4462) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4465), new Guid("fc2a4231-369b-4f40-bbb5-54285ad4b680"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4466) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4468), new Guid("54c777fd-fe16-40e2-9fb7-1a74829c3720"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4469) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4471), new Guid("21940b0a-6384-4945-9439-4e7393ddb578"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4472) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4475), new Guid("09f42d15-8686-4577-81af-bdea9c06d05d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4476) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4478), new Guid("be4ef5d2-cdfe-4c0f-8efe-a67431ddd5a4"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4479) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4483), new Guid("c2b147d0-bb79-4f46-91aa-41f11decc76a"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4485) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4487), new Guid("4f4347f1-ddae-415a-bab5-2514b9dfb023"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4488) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4490), new Guid("672f3b36-b29b-47dd-93d7-dcc2e0a3b313"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4491) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4494), new Guid("a53670bb-138a-4bec-871c-ce7453fab3ab"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4494) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4497), new Guid("008fc266-1a80-4f91-91c9-6b8a5be38b2c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4497) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4500), new Guid("b04fe7f8-b114-4e44-9a8c-f847e56adec7"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4500) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4502), new Guid("3735957f-36b7-4b1f-a5b0-0cb3fd1b2a9e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4503) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4505), new Guid("746709fd-0f78-4cee-9bba-cf21ce12845e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4506) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4511), new Guid("6dcafe32-1df2-4dd7-829d-f116287ff498"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4512) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4514), new Guid("55572368-a93d-4778-820e-ca756f3bbf18"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4515) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4517), new Guid("0b5c505c-932a-4aa7-987a-46e647dafba8"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4518) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4520), new Guid("fd7366ea-f1e3-457e-a454-650348522b4e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4521) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4523), new Guid("93ad87e9-9bf1-4891-a2fb-0753a03e6b00"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4524) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4526), new Guid("adb9f8d5-229c-4545-9567-64f9474c9219"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4527) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4529), new Guid("eb2f22ae-4125-4121-98ed-209ac1aea3f5"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4530) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4533), new Guid("881108cc-404e-4368-a789-d902d6e55b0e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4534) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4539), new Guid("58fa46ab-2678-4c1e-9637-9184abc3b075"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4540) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4542), new Guid("935a73dc-c173-4cd0-8e8f-ca90f7a7f855"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4543) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4545), new Guid("be76a872-80b3-4d7e-8347-774a566dcb5e"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4546) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4548), new Guid("ef4450db-fde7-4182-ac92-6b48359ff13f"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4549) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4551), new Guid("b94eab4b-3d84-4139-9ae3-226d31e0e6df"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4552) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4554), new Guid("287b5082-fe02-48f2-bb8d-7ab22c82bb3d"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4555) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4557), new Guid("4276ef5c-9633-4c46-9388-cb868c33f708"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4558) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4560), new Guid("7d595178-0e9e-450d-849f-fdffd044edab"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4561) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4566), new Guid("c75c7d20-e12b-48ea-a1b1-18d50d890696"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4567) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4569), new Guid("1f9738e3-ddf7-412e-97f2-88341fe462cc"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4570) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4572), new Guid("2813c299-75d0-4196-b146-451cbfb87c64"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4573) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4575), new Guid("199abe2b-f2d6-4e1b-9689-ae4145fa24ab"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4576) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4578), new Guid("7e56d069-4b1f-4dee-a0c5-7b5ef379389b"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4579) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4581), new Guid("e3364f4b-16b4-493e-a5b6-e330016b1cbd"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4582) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4584), new Guid("d13e1728-a20f-4b10-bdf2-669131f33ea6"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4585) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4587), new Guid("0c2113e4-c478-4dc3-97e4-c07e6fa2302c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4588) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4593), new Guid("7c8516f8-6207-4058-b6b3-842785d5c38c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4594) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4596), new Guid("7bf5d31e-129a-4ce6-8527-2f080c1bf832"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4597) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4599), new Guid("3ea7006b-820a-4184-b740-13a81c9e80f4"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4600) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4602), new Guid("ab7f2326-c34d-4e74-a99c-298297c58f76"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4603) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4605), new Guid("d8aa3a18-adba-4219-a105-9f048468232b"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4606) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4608), new Guid("f9939f16-4a47-4433-8065-e6e151e66de8"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4609) });

            migrationBuilder.UpdateData(
                table: "AttributeValues",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4611), new Guid("e2916130-deea-48f2-9e74-0ac353143204"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(4612) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(1624), new Guid("5a286d48-9058-4f06-8f34-ced533c68a2c"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(2012) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(2435), new Guid("f6b66c7c-b8ef-4deb-b761-0be39d734e16"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(2452) });

            migrationBuilder.UpdateData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(2464), new Guid("6535ed82-1e4c-4441-a77f-4bf4dadefedf"), new DateTime(2020, 7, 25, 11, 57, 38, 416, DateTimeKind.Utc).AddTicks(2465) });
        }
    }
}
