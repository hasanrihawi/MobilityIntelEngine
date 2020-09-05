using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class UpdateSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EditionAttribute",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Links",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "SpecificationAttribute",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Specifications",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Editions",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.UpdateData(
                table: "Markets",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "CloseAt", "OpenAt" },
                values: new object[] { new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 13, 0, 0, 0) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Editions",
                columns: new[] { "Id", "Close", "CreatedById", "CreatedDate", "CurrentAverage", "Highest", "IsActive", "IsDeleted", "Lowest", "Name", "Open", "ProductId", "Ratio", "ReferenceId", "UpdatedDate" },
                values: new object[] { 1L, 0.0, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), 0.0, 0.0, true, false, 0.0, "128 GB", 0.0, 1L, 0.0, new Guid("4a42599c-af0b-42b1-b2b1-60896d5f0999"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.UpdateData(
                table: "Markets",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "CloseAt", "OpenAt" },
                values: new object[] { new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) });

            migrationBuilder.InsertData(
                table: "EditionAttribute",
                columns: new[] { "Id", "AttributeNameId", "AttributeValueId", "CreatedDate", "EditionId", "IsDeleted", "ReferenceId", "UpdatedDate" },
                values: new object[] { 1L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), 1L, false, new Guid("8516feb7-7a33-45af-92c0-fd693ec2b3fa"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Specifications",
                columns: new[] { "Id", "Close", "CreatedDate", "CurrentAverage", "EditionId", "Highest", "IsActive", "IsDeleted", "Lowest", "Name", "Open", "Ratio", "ReferenceId", "UpdatedDate" },
                values: new object[] { 1L, 0.0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), 0.0, 1L, 0.0, true, false, 0.0, "", 0.0, 0.0, new Guid("2a782814-1403-442b-b121-b0fd4bc56bbf"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1L, new Guid("d3448fe9-d8d4-4caf-be4c-76b7645d7d21"), 1L, "https://www.amazon.com/dp/B087XY6XT9/ref=dp_cerb_1", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Links",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "NextTime", "ProviderId", "ReferenceId", "SpecificationId", "URL", "UpdatedDate" },
                values: new object[] { 2L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2L, new Guid("12a51b19-b135-4e6a-b469-b01be5a01b05"), 1L, "https://www.ebay.com/itm/Apple-iPhone-XS-64GB-Gold-Unlocked-A1920-CDMA-GSM/224110085255?epid=11023704198&hash=item342e008487:g:XQEAAOSwlQhdJEL8", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "SpecificationAttribute",
                columns: new[] { "Id", "AttributeNameId", "AttributeValueId", "CreatedDate", "IsDeleted", "ReferenceId", "SpecificationId", "UpdatedDate" },
                values: new object[] { 1L, 9L, 53L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("d317093e-4475-488d-93c9-3f11376ae4c6"), 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });
        }
    }
}
