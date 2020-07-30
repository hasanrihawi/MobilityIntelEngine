using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class addingHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Specifications",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Links",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "BrandDaily",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    BrandId = table.Column<int>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false)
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

            migrationBuilder.CreateTable(
                name: "Businesses",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Website = table.Column<string>(nullable: true),
                    YearEstablish = table.Column<int>(nullable: false),
                    BusinessField = table.Column<int>(nullable: false),
                    OwnershipType = table.Column<int>(nullable: false),
                    Country = table.Column<string>(nullable: true),
                    State = table.Column<string>(nullable: true),
                    City = table.Column<string>(nullable: true),
                    Zip = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    SubscriptionExpire = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Businesses", x => x.Id);
                    table.UniqueConstraint("AK_Businesses_ReferenceId", x => x.ReferenceId);
                });

            migrationBuilder.CreateTable(
                name: "EditionDaily",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<int>(nullable: false),
                    AveragePrice = table.Column<double>(nullable: false),
                    Open = table.Column<double>(nullable: false),
                    Close = table.Column<double>(nullable: false),
                    Highest = table.Column<double>(nullable: false),
                    Lowest = table.Column<double>(nullable: false),
                    Ratio = table.Column<double>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditionDaily", x => x.Id);
                    table.UniqueConstraint("AK_EditionDaily_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_EditionDaily_Editions_EditionId",
                        column: x => x.EditionId,
                        principalTable: "Editions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditionHourly",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<int>(nullable: false),
                    AveragePrice = table.Column<double>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditionHourly", x => x.Id);
                    table.UniqueConstraint("AK_EditionHourly_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_EditionHourly_Editions_EditionId",
                        column: x => x.EditionId,
                        principalTable: "Editions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditionMonthly",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<int>(nullable: false),
                    AveragePrice = table.Column<double>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditionMonthly", x => x.Id);
                    table.UniqueConstraint("AK_EditionMonthly_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_EditionMonthly_Editions_EditionId",
                        column: x => x.EditionId,
                        principalTable: "Editions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LinkActivities",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    LinkId = table.Column<int>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    ResponseStatus = table.Column<int>(nullable: false),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinkActivities", x => x.Id);
                    table.UniqueConstraint("AK_LinkActivities_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_LinkActivities_Links_LinkId",
                        column: x => x.LinkId,
                        principalTable: "Links",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RowPrices",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    SecificationId = table.Column<int>(nullable: false),
                    SpecificationId = table.Column<int>(nullable: true),
                    LinkId = table.Column<int>(nullable: false),
                    Price = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RowPrices", x => x.Id);
                    table.UniqueConstraint("AK_RowPrices_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_RowPrices_Links_LinkId",
                        column: x => x.LinkId,
                        principalTable: "Links",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RowPrices_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpecificationDaily",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    SecificationId = table.Column<int>(nullable: false),
                    SpecificationId = table.Column<int>(nullable: true),
                    AveragePrice = table.Column<double>(nullable: false),
                    Open = table.Column<double>(nullable: false),
                    Close = table.Column<double>(nullable: false),
                    Highest = table.Column<double>(nullable: false),
                    Lowest = table.Column<double>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecificationDaily", x => x.Id);
                    table.UniqueConstraint("AK_SpecificationDaily_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_SpecificationDaily_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpecificationHourly",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    SecificationId = table.Column<int>(nullable: false),
                    SpecificationId = table.Column<int>(nullable: true),
                    AveragePrice = table.Column<double>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecificationHourly", x => x.Id);
                    table.UniqueConstraint("AK_SpecificationHourly_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_SpecificationHourly_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpecificationMonthly",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    UpdateDate = table.Column<DateTime>(nullable: false),
                    SecificationId = table.Column<int>(nullable: false),
                    SpecificationId = table.Column<int>(nullable: true),
                    AveragePrice = table.Column<double>(nullable: false),
                    TimeFrame = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecificationMonthly", x => x.Id);
                    table.UniqueConstraint("AK_SpecificationMonthly_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_SpecificationMonthly_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<string>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreateDate = table.Column<DateTime>(nullable: false),
                    BusinessId = table.Column<int>(nullable: false),
                    FullName = table.Column<string>(nullable: true),
                    UserName = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    EmailVerified = table.Column<bool>(nullable: false),
                    PhoneNumber = table.Column<string>(nullable: true),
                    phoneNumberVerified = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.UniqueConstraint("AK_Users_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_Users_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BrandDaily_BrandId",
                table: "BrandDaily",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_EditionDaily_EditionId",
                table: "EditionDaily",
                column: "EditionId");

            migrationBuilder.CreateIndex(
                name: "IX_EditionHourly_EditionId",
                table: "EditionHourly",
                column: "EditionId");

            migrationBuilder.CreateIndex(
                name: "IX_EditionMonthly_EditionId",
                table: "EditionMonthly",
                column: "EditionId");

            migrationBuilder.CreateIndex(
                name: "IX_LinkActivities_LinkId",
                table: "LinkActivities",
                column: "LinkId");

            migrationBuilder.CreateIndex(
                name: "IX_RowPrices_LinkId",
                table: "RowPrices",
                column: "LinkId");

            migrationBuilder.CreateIndex(
                name: "IX_RowPrices_SpecificationId",
                table: "RowPrices",
                column: "SpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecificationDaily_SpecificationId",
                table: "SpecificationDaily",
                column: "SpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecificationHourly_SpecificationId",
                table: "SpecificationHourly",
                column: "SpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecificationMonthly_SpecificationId",
                table: "SpecificationMonthly",
                column: "SpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_BusinessId",
                table: "Users",
                column: "BusinessId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BrandDaily");

            migrationBuilder.DropTable(
                name: "EditionDaily");

            migrationBuilder.DropTable(
                name: "EditionHourly");

            migrationBuilder.DropTable(
                name: "EditionMonthly");

            migrationBuilder.DropTable(
                name: "LinkActivities");

            migrationBuilder.DropTable(
                name: "RowPrices");

            migrationBuilder.DropTable(
                name: "SpecificationDaily");

            migrationBuilder.DropTable(
                name: "SpecificationHourly");

            migrationBuilder.DropTable(
                name: "SpecificationMonthly");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Businesses");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Specifications");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Links");
        }
    }
}
