using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class SeedingAttributeNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(4886), new Guid("2aae7b8c-5632-405d-860a-0bdfc48823a5"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5250) });

            migrationBuilder.InsertData(
                table: "AttributeNames",
                columns: new[] { "Id", "CreateDate", "IsDeleted", "Name", "ReferenceId", "UpdateDate" },
                values: new object[,]
                {
                    { 22, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5753), false, "Spec", new Guid("10b8634b-3282-4aa8-91e2-9b8019e07b25"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5754) },
                    { 21, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5750), false, "Smart", new Guid("91d7bbe5-60f4-4bca-92e8-9bece690e13b"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5751) },
                    { 20, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5747), false, "Watch Size", new Guid("ae09664b-b1d4-4abe-9db5-7bd09f3a704e"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5748) },
                    { 19, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5740), false, "Laptop Screen", new Guid("3e325f4d-5e82-4bf6-a2c6-f27834966335"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5741) },
                    { 18, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5737), false, "ROM", new Guid("64663c54-dd9e-4e07-b723-47316445cd0d"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5738) },
                    { 17, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5734), false, "Resolution", new Guid("74333f03-ca0a-4211-903b-ab27e883dfe3"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5735) },
                    { 16, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5731), false, "RAM", new Guid("b8a6ba6b-26a5-44d6-86c7-fceeff3598b4"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5732) },
                    { 15, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5728), false, "OS", new Guid("41583f56-c68a-4c17-ae63-936f5c13eb69"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5729) },
                    { 14, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5725), false, "Network", new Guid("c623aa79-ddf9-4c03-a826-9994ff24ed4e"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5726) },
                    { 23, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5756), false, "TouchScreen", new Guid("4783afe2-80e6-4412-b1e9-75a8e5e2685e"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5757) },
                    { 13, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5722), false, "MobileNetwork", new Guid("cf98ea22-5f4c-45a2-abcd-0a5735882f11"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5723) },
                    { 11, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5712), false, "HeadphonesType", new Guid("e4574710-02eb-4647-86bc-1e2b1792ea9c"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5713) },
                    { 10, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5709), false, "Graphic", new Guid("ec0f8817-0734-41a6-94cd-6df4321fcdb4"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5710) },
                    { 9, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5706), false, "Grade", new Guid("fe745dfb-fd17-4919-9fae-e38f36abe482"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5707) },
                    { 8, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5703), false, "GPS", new Guid("44bb5594-d7e9-40f4-b3b8-204c337ad262"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5704) },
                    { 7, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5700), false, "Gen", new Guid("651aeeb1-50e9-4a4f-9d43-393aa50d1545"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5701) },
                    { 6, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5697), false, "Game Edition", new Guid("e3605a08-a9dd-4fe9-8faa-d28937ef59f2"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5698) },
                    { 5, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5694), false, "CPU", new Guid("4578c5ae-1160-4696-ab97-6b38443741fc"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5695) },
                    { 4, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5690), false, "Headphones Connection", new Guid("6fe65637-e012-46a6-8b34-bf96e860c6ef"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5692) },
                    { 3, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5673), false, "Color", new Guid("caa31ed7-3425-40fb-a028-f67a0f8e44ca"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5674) },
                    { 12, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5719), false, "Memory", new Guid("b76903f1-d000-4709-8d1d-9b0375234016"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5720) },
                    { 2, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5649), false, "ChargingType", new Guid("49f77a62-f690-48e3-b2f8-149d3a6ef73d"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5662) },
                    { 1, new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5649), false, "Capacity", new Guid("49577a62-f690-48e3-b2f8-149d3a6ef83d"), new DateTime(2020, 7, 25, 8, 33, 33, 452, DateTimeKind.Utc).AddTicks(5662) }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.UpdateData(
                table: "AttributeNames",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "ReferenceId", "UpdateDate" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("582f83c1-0587-4562-b27e-56501ff00f17"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
