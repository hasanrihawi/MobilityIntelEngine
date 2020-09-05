using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Service.DataAccess.Migrations
{
    public partial class DBIniti : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Businesses",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Website = table.Column<string>(nullable: true),
                    YearEstablish = table.Column<int>(nullable: false),
                    EinOrVatNumber = table.Column<string>(nullable: true),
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
                name: "Markets",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    OpenAt = table.Column<TimeSpan>(nullable: false),
                    CloseAt = table.Column<TimeSpan>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Markets", x => x.Id);
                    table.UniqueConstraint("AK_Markets_Name", x => x.Name);
                    table.UniqueConstraint("AK_Markets_ReferenceId", x => x.ReferenceId);
                });

            migrationBuilder.CreateTable(
                name: "Providers",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    StartText = table.Column<string>(nullable: true),
                    EndText = table.Column<string>(nullable: true),
                    PriceExpressions = table.Column<string>(nullable: true),
                    IsMixedIterations = table.Column<bool>(nullable: false),
                    IterationPeriodByMinutes = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Providers", x => x.Id);
                    table.UniqueConstraint("AK_Providers_Name", x => x.Name);
                    table.UniqueConstraint("AK_Providers_ReferenceId", x => x.ReferenceId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    ExternalReferenceId = table.Column<string>(nullable: false),
                    BusinessId = table.Column<long>(nullable: true),
                    FullName = table.Column<string>(nullable: true),
                    UserName = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    ImageUrl = table.Column<string>(nullable: true),
                    EmailVerified = table.Column<bool>(nullable: false),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberVerified = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.UniqueConstraint("AK_Users_ExternalReferenceId", x => x.ExternalReferenceId);
                    table.UniqueConstraint("AK_Users_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_Users_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AttributeNames",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    CreatedById = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeNames", x => x.Id);
                    table.UniqueConstraint("AK_AttributeNames_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_AttributeNames_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    CreatedById = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Brands_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    CreatedById = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.UniqueConstraint("AK_Categories_Name", x => x.Name);
                    table.UniqueConstraint("AK_Categories_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_Categories_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WatchLists",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatchLists", x => x.Id);
                    table.UniqueConstraint("AK_WatchLists_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_WatchLists_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AttributeValues",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    AttributeNameId = table.Column<long>(nullable: false),
                    Value = table.Column<string>(nullable: true),
                    CreatedById = table.Column<long>(nullable: false),
                    Sort = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeValues", x => x.Id);
                    table.UniqueConstraint("AK_AttributeValues_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_AttributeValues_AttributeNames_AttributeNameId",
                        column: x => x.AttributeNameId,
                        principalTable: "AttributeNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttributeValues_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BrandHourly",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    BrandId = table.Column<long>(nullable: false),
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

            migrationBuilder.CreateTable(
                name: "CategoryAttributes",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    CategoryId = table.Column<long>(nullable: false),
                    AttributeNameId = table.Column<long>(nullable: false),
                    IsEditionAttribute = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryAttributes", x => x.Id);
                    table.UniqueConstraint("AK_CategoryAttributes_ReferenceId", x => x.ReferenceId);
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

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    CategoryId = table.Column<long>(nullable: false),
                    BrandId = table.Column<long>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    CreatedById = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.UniqueConstraint("AK_Products_Name", x => x.Name);
                    table.UniqueConstraint("AK_Products_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_Products_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Editions",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    ProductId = table.Column<long>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Open = table.Column<double>(nullable: false),
                    Close = table.Column<double>(nullable: false),
                    Highest = table.Column<double>(nullable: false),
                    Lowest = table.Column<double>(nullable: false),
                    CurrentAverage = table.Column<double>(nullable: false),
                    Ratio = table.Column<double>(nullable: false),
                    CreatedById = table.Column<long>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Editions", x => x.Id);
                    table.UniqueConstraint("AK_Editions_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_Editions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Editions_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditionAttribute",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<long>(nullable: false),
                    AttributeNameId = table.Column<long>(nullable: false),
                    AttributeValueId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EditionAttribute", x => x.Id);
                    table.UniqueConstraint("AK_EditionAttribute_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_EditionAttribute_AttributeNames_AttributeNameId",
                        column: x => x.AttributeNameId,
                        principalTable: "AttributeNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EditionAttribute_AttributeValues_AttributeValueId",
                        column: x => x.AttributeValueId,
                        principalTable: "AttributeValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EditionAttribute_Editions_EditionId",
                        column: x => x.EditionId,
                        principalTable: "Editions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EditionDaily",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<long>(nullable: false),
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
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<long>(nullable: false),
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
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<long>(nullable: false),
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
                name: "Specifications",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    EditionId = table.Column<long>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Open = table.Column<double>(nullable: false),
                    Close = table.Column<double>(nullable: false),
                    Highest = table.Column<double>(nullable: false),
                    Lowest = table.Column<double>(nullable: false),
                    CurrentAverage = table.Column<double>(nullable: false),
                    Ratio = table.Column<double>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specifications", x => x.Id);
                    table.UniqueConstraint("AK_Specifications_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_Specifications_Editions_EditionId",
                        column: x => x.EditionId,
                        principalTable: "Editions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WatchListEditions",
                columns: table => new
                {
                    WatchListId = table.Column<long>(nullable: false),
                    EditionId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WatchListEditions", x => new { x.WatchListId, x.EditionId });
                    table.ForeignKey(
                        name: "FK_WatchListEditions_Editions_EditionId",
                        column: x => x.EditionId,
                        principalTable: "Editions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WatchListEditions_WatchLists_WatchListId",
                        column: x => x.WatchListId,
                        principalTable: "WatchLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Links",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    SpecificationId = table.Column<long>(nullable: false),
                    ProviderId = table.Column<long>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    URL = table.Column<string>(nullable: true),
                    CreatedById = table.Column<long>(nullable: false),
                    NextTime = table.Column<DateTime>(nullable: false),
                    Timestamp = table.Column<DateTime>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.ComputedColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Links", x => x.Id);
                    table.UniqueConstraint("AK_Links_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_Links_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Links_Providers_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Providers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Links_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpecificationAttribute",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    SpecificationId = table.Column<long>(nullable: false),
                    AttributeNameId = table.Column<long>(nullable: false),
                    AttributeValueId = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecificationAttribute", x => x.Id);
                    table.UniqueConstraint("AK_SpecificationAttribute_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_SpecificationAttribute_AttributeNames_AttributeNameId",
                        column: x => x.AttributeNameId,
                        principalTable: "AttributeNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SpecificationAttribute_AttributeValues_AttributeValueId",
                        column: x => x.AttributeValueId,
                        principalTable: "AttributeValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SpecificationAttribute_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpecificationDaily",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    SpecificationId = table.Column<long>(nullable: false),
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
                    table.PrimaryKey("PK_SpecificationDaily", x => x.Id);
                    table.UniqueConstraint("AK_SpecificationDaily_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_SpecificationDaily_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpecificationHourly",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    SpecificationId = table.Column<long>(nullable: false),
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
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpecificationMonthly",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    SpecificationId = table.Column<long>(nullable: false),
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
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LinkActivities",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    LinkId = table.Column<long>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    ResponseStatus = table.Column<long>(nullable: false),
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
                name: "RawPrices",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ReferenceId = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UpdatedDate = table.Column<DateTime>(nullable: false),
                    SpecificationId = table.Column<long>(nullable: false),
                    LinkId = table.Column<long>(nullable: false),
                    Price = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawPrices", x => x.Id);
                    table.UniqueConstraint("AK_RawPrices_ReferenceId", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_RawPrices_Links_LinkId",
                        column: x => x.LinkId,
                        principalTable: "Links",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RawPrices_Specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalTable: "Specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Businesses",
                columns: new[] { "Id", "Address", "BusinessField", "City", "Country", "CreatedDate", "EinOrVatNumber", "IsDeleted", "Name", "OwnershipType", "ReferenceId", "State", "SubscriptionExpire", "UpdatedDate", "Website", "YearEstablish", "Zip" },
                values: new object[] { 1L, null, 0, null, null, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), null, false, "MobilityIntel", 0, new Guid("d4757a78-0127-4303-bab4-8f65141d915c"), null, new DateTime(2030, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), null, 0, null });

            migrationBuilder.InsertData(
                table: "Markets",
                columns: new[] { "Id", "CloseAt", "CreatedDate", "IsDeleted", "Name", "OpenAt", "ReferenceId", "UpdatedDate" },
                values: new object[] { 1L, new TimeSpan(0, 17, 0, 0, 0), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "US", new TimeSpan(0, 8, 0, 0, 0), new Guid("7282f9f0-9aff-41d0-b5cb-acdf55bcd000"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Providers",
                columns: new[] { "Id", "CreatedDate", "EndText", "IsDeleted", "IsMixedIterations", "IterationPeriodByMinutes", "Name", "PriceExpressions", "ReferenceId", "StartText", "UpdatedDate" },
                values: new object[,]
                {
                    { 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "ourprice_shippingmessage", false, true, 15, "Amazon", "\\d+.\\d\\d", new Guid("d36474c2-90c7-45bd-8ae9-57bbfd499f37"), "a-size-medium a-color-price priceBlockBuyingPriceString", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 2L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "isum-shipCostDiv", false, true, 15, "ebay", "\\d+.\\d\\d", new Guid("9f9e50af-45d9-43b3-98d8-a29e27c81465"), "prcIsum_bidPrice", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</div>", false, true, 15, "Backmarket", "\\d+.\\d\\d", new Guid("6929ebed-23e4-4092-8efd-a65069bdd7db"), "data-test=\"price", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 4L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, true, 15, "FusionElectronix", "\\d+.\\d\\d", new Guid("ceb9ee47-b3e4-4c33-8a11-dd697c5688f4"), "data-product-price-without-tax", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, true, 15, "n1wireless", "\\d+.\\d\\d", new Guid("153998ff-8ec4-492b-999a-e56137e6ab64"), "product-price-386_clone", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 6L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, true, 15, "smarter-phone", "\\d+.\\d\\d", new Guid("51aa6a53-6e91-4a46-a996-20a0e1ad69f5"), "class=\"price\"", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 7L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, true, 15, "BuybackWorld", "\\d+.\\d\\d", new Guid("c8571f2b-214c-4045-b14c-a9d9799a7005"), "VariationProductPrice", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 8L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, true, 15, "Becextech", "\\d+.\\d\\d", new Guid("898659df-034f-4f8e-bc33-72dc890cce51"), "itemprop=\"price\"", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 9L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "</span>", false, true, 15, "Ecrater", "\\d+.\\d\\d", new Guid("1c2babbd-dbe8-4a6a-88a4-93ae8fdfe3a2"), "class=\"btn btn-inverse\"", new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "BusinessId", "CreatedDate", "Email", "EmailVerified", "ExternalReferenceId", "FullName", "ImageUrl", "IsDeleted", "PhoneNumber", "PhoneNumberVerified", "ReferenceId", "UpdatedDate", "UserName" },
                values: new object[] { 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), null, false, "SeedUser", "SysUser", null, false, null, false, new Guid("c4757a78-9137-4303-bab4-8f65141d915c"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "SysUser" });

            migrationBuilder.InsertData(
                table: "AttributeNames",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsDeleted", "Name", "ReferenceId", "UpdatedDate" },
                values: new object[,]
                {
                    { 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Capacity", new Guid("f254397d-dbb6-4215-95ec-272296740fd9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "TV Size", new Guid("ae48f551-af17-4983-9163-de0b6881f7a5"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "HDD", new Guid("475ce9b9-3018-41a2-8e89-45a5ed2e3e8f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 22L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Spec", new Guid("fce59a92-33f7-417f-b312-30d65e4e1a8d"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 21L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Smart", new Guid("edad5c06-3f57-48f1-8011-f5c3937913cd"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 20L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Watch Size", new Guid("9546c645-79bf-4e92-b6f4-d6edbaa94708"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 19L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Laptop Screen", new Guid("b8cd0c4e-09e3-4d75-b79e-ae8b7a44db45"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 18L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "ROM", new Guid("d6c0e801-7861-47c5-8717-f2efcda76259"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 17L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Resolution", new Guid("c35e9664-4c4b-4bb0-873e-5e0b8762f4dc"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 16L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "RAM", new Guid("e3c19376-91f5-499b-8dea-ace149a2bb87"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 15L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "OS", new Guid("5a8428c6-dd7f-448d-9e14-3c3367be11e7"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 14L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Network", new Guid("84b576e6-a669-4954-807e-8c0c76c3a87b"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 23L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "TouchScreen", new Guid("977bf73f-a93b-447e-9fcc-2b394c04a108"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Memory", new Guid("33126803-83be-4326-8b93-e932d6a9eb99"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 2L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "ChargingType", new Guid("d2b7c05c-872d-4639-a0fc-d2119fdf0506"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Color", new Guid("d91f0b7d-a85b-459a-9971-46125b41e9ec"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 13L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "MobileNetwork", new Guid("6a8ff825-6970-48d7-89a0-aa4ca04cc312"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "CPU", new Guid("3dc5a293-89ee-411e-9378-e94f3042da41"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 6L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Game Edition", new Guid("d737c9a6-7c62-4b8b-ab63-2797b5889b01"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 4L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Headphones Connection", new Guid("2dac6ae2-6303-4c08-88c8-e54ec9b54bfe"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 8L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "GPS", new Guid("2eff042c-bfd3-47d5-b4c5-e3c9d53d1816"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Grade", new Guid("e4380fd5-fddf-4447-95d2-f0a2be98d738"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Graphic", new Guid("4accfc10-5ee7-4b0c-930b-70b3e5963ec6"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 11L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "HeadphonesType", new Guid("2770e614-ba0b-4b62-8cd0-77fe68cea2ed"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Gen", new Guid("728b3256-701d-4c8f-a479-6911da0aceed"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsDeleted", "Name", "ReferenceId", "UpdatedDate" },
                values: new object[,]
                {
                    { 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Oppo", new Guid("a9a9ad15-8259-43f6-8e29-6c165d75b63c"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 11L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Lenovo", new Guid("18e52173-68f5-461c-9b69-49e636d3b6e3"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Xiaomi", new Guid("6204fe18-1155-4a08-80ea-182accf9e23e"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Motorola", new Guid("62ea00d5-da26-4a12-9cf5-6133320933d2"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 8L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "HTC", new Guid("5a55de2b-e24f-49f6-958a-c3471b136bf8"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Google", new Guid("9fd6b27c-ef11-47ce-86b9-1359ba64b5a3"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Sony", new Guid("4e09b818-f95c-4b3b-9854-5a4c33516acd"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 4L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Nokia", new Guid("70994218-bf89-4238-a24c-c1dd67323651"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Huawei", new Guid("bcfc699a-9e9d-4340-98ad-ffb3743eedd7"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 2L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Samsung", new Guid("783c33a8-93d1-49f6-bd29-d3c59e54d4ee"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Apple", new Guid("d4737a77-0127-4303-bab4-8f65141d910a"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 6L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "LG", new Guid("5d4ef3a4-593b-41fa-ba87-ff266ce0f65a"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedById", "CreatedDate", "IsDeleted", "Name", "ReferenceId", "UpdatedDate" },
                values: new object[,]
                {
                    { 8L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Headphone", new Guid("d9b6b403-cd0b-4c2e-aa06-8a618eecdf87"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Phone", new Guid("0800bdee-fff7-43d8-8c62-911ad1d5488b"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 2L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Tablet", new Guid("564c4382-c0c1-47e4-aaf5-330bd68b7702"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Smart Watch", new Guid("2c408f1d-1688-4dcd-8177-8c68845ac2f0"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 4L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Gaming Console", new Guid("0e25a406-68f7-4e06-9e90-f9e8fca07006"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Laptop", new Guid("c3b85d21-c5fe-49c4-8c12-1d22cddeac88"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 6L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Television", new Guid("ab355244-125a-49ef-a80e-ce797fc4fdcf"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "TV Box", new Guid("93565086-1008-47d2-bc90-03ba929d97ec"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, "Speaker", new Guid("191f05b6-6b6c-4ee8-af0c-a8d4d6c2b6be"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });

            migrationBuilder.InsertData(
                table: "AttributeValues",
                columns: new[] { "Id", "AttributeNameId", "CreatedById", "CreatedDate", "IsDeleted", "ReferenceId", "Sort", "UpdatedDate", "Value" },
                values: new object[,]
                {
                    { 5L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("246d40e7-735c-497c-9eea-e0e9e735987b"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "32GB" },
                    { 93L, 19L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("0ab3f26d-8539-41f3-ac43-a7927cdc748c"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "17.3-In" },
                    { 92L, 19L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("a8d6db45-e2ce-4f7b-9a0f-edef0fd51978"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "15.6-In" },
                    { 91L, 19L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("d2dd5d40-cc19-413f-b28b-970be9c05631"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "13.4-In" },
                    { 90L, 19L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2b3646f7-833c-42ce-80f5-5d11c60c9be5"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "11.6-In" },
                    { 84L, 17L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("1806d817-d415-4cbe-82cd-7902838cbc00"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "16K" },
                    { 86L, 17L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("58950857-dacc-49bb-abe2-19d3c423fc85"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "8K" },
                    { 85L, 17L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("ffc94c7e-d6db-45f6-abb0-45ab1716c8fa"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "4K" },
                    { 88L, 17L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("3f4bb912-1de5-49fa-ab60-037c8e22f761"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "HD" },
                    { 83L, 15L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("14eb7bc7-acdf-40e2-a47f-65acad6baaac"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Windows 10" },
                    { 82L, 14L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("cafcb9c7-a309-41a0-b194-5a1126b7ff79"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Wi-Fi + Cellular" },
                    { 81L, 14L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2d1cc911-6b8b-4627-9026-5fdeaf723769"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Wi-Fi" },
                    { 80L, 13L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("10f3cae9-65ff-47a7-b6bf-75dc4cd5bc0e"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "GSM" },
                    { 79L, 13L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("9de6d29f-e4f4-49ad-997f-bbf486109d3b"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "CDMA" },
                    { 69L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("657a2f59-13c7-ce29-44ce-7fb230c010a5"), 10, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "128 GB" },
                    { 77L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("27a40dbc-398e-473c-9cbe-9dd761d23d5a"), 9, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "64 GB" },
                    { 74L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("dcb370c5-e717-4e9a-7061-320905d59edc"), 8, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "32 GB" },
                    { 72L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("41d5ab39-8e4d-3206-24b0-bc03b51a76e6"), 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "24 GB" },
                    { 70L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("53a19093-1628-3b0f-437b-e8cb524275bd"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "16 GB" },
                    { 68L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("d8b5abe9-18fa-3c08-a0dc-c97be6d18b7c"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "12 GB" },
                    { 78L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("062238bb-ff35-4c86-a7ab-c3ee0b438187"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "8 GB" },
                    { 76L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("260c08fb-01d9-4bb0-acb6-e843015a1480"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "6 GB" },
                    { 75L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2e24ea44-c5c8-4b8b-949e-e63487694290"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "4 GB" },
                    { 73L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("f5a5dfbc-5acd-12a3-a847-dc7835349634"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "3 GB" },
                    { 71L, 12L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2de3fa04-ede8-f3f0-8e1b-79f47f3454c9"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "2 GB" },
                    { 67L, 11L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("54d008a3-d090-234f-e470-413c8e9a1d64"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "On-Ear" },
                    { 66L, 11L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("1fe6d7d3-9ace-3eae-da45-d6e1dce106cd"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "In-Ear" },
                    { 65L, 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("9086e1ed-87b4-75c2-71e8-cec123793b4a"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "8 GB" },
                    { 94L, 20L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("42a2b98d-61c6-473b-adbd-3a3d057fa172"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "38mm" },
                    { 64L, 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("cf52c406-9b16-a1b4-e80d-57f4b46d3547"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "7 GB" },
                    { 95L, 20L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("ad92424c-b2a7-4873-954c-506d0931f2b9"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "40mm" },
                    { 97L, 20L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("b009e2ca-d758-46af-83ea-52d3ae57a65e"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "44mm" },
                    { 123L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("96ab5202-5ed5-3f1e-da6c-5f21b1627590"), 12, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "85-Inch" },
                    { 122L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2c25703e-2085-bf2a-b324-798fe85cac72"), 11, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "82-Inch" },
                    { 121L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("89408e8c-471e-59d4-ca41-6c1d9be73909"), 10, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "75-Inch" },
                    { 120L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2faef36b-98df-6c13-58e4-104b1ba8073d"), 9, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "70-Inch" },
                    { 119L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("4b8b8d5a-fede-daec-8683-ed6271a8dc15"), 8, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "65-Inch" },
                    { 118L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("4fd08e4e-d7ad-ec56-c40e-4a6f4c83380c"), 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "60-Inch" },
                    { 117L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("87bce49b-630e-1f7e-d961-36372b658467"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "50-Inch" },
                    { 116L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("7b016713-6742-f3a2-fb3a-c7c71495628f"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "49-Inch" },
                    { 115L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("dcd24f40-2386-4580-e4e2-f8a56fed2940"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "42-Inch" },
                    { 114L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("e84b18c3-f84f-d489-9b25-926a015bf8e3"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "40-Inch" },
                    { 113L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("84319d10-c7e7-4eb3-883c-c3bd79de4ed7"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "32-Inch" },
                    { 112L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("a0e34907-acf0-4c0b-b5ca-a19c62bd9dd1"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "24-Inch" },
                    { 124L, 25L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("f03f5164-be60-d9f1-bfa0-a0e1857e4527"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "20-Inch" },
                    { 109L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("3c988bc6-be71-4ef2-9a95-157da87a0fa5"), 10, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "4TB SATA" },
                    { 108L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("58c88681-f302-470b-94cc-4cce6a82982f"), 9, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "3TB SATA" },
                    { 106L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("d60e900a-09cb-4ba5-a43f-9d2fb15d212c"), 8, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "2TB SATA" },
                    { 104L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("50a66cc7-4b85-4b41-9522-0461505193d4"), 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "1.5TB SATA" },
                    { 102L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("1be6565b-e5b3-4a9f-9ded-4daaf3117b5c"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "1TB SATA" },
                    { 110L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("574e5cfb-3378-4166-9b6c-80996ca2dea0"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "500GB SATA" },
                    { 107L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("155798cf-d0a0-4d77-9838-38cd7700b57b"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "320GB SATA" },
                    { 103L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("f03f19b4-f6d5-4fc5-9c5f-aebaf76ff5ec"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "1TB SSD" },
                    { 111L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("c8128bbf-464b-4683-a6d9-14ab944f1d15"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "512 SSD" },
                    { 105L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("f58368d0-7ee6-4681-9f93-aed8c644f728"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "256GB SSD" },
                    { 101L, 24L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("91774407-46ce-4bc9-80aa-515b7c5b7740"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "128GB SSD" },
                    { 100L, 23L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("70f81946-7633-4d4a-bec6-b2e378aabceb"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "TouchScreen" },
                    { 99L, 22L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("56bc3832-e759-4083-b0a3-39c77a8bb4ef"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Smart" },
                    { 98L, 21L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("89d8aacd-164b-40f0-bf97-0ff01bace3ed"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Smart" },
                    { 96L, 20L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("e50ace34-d3f6-4896-8b9e-681dc6813c55"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "42mm" },
                    { 63L, 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("28def270-2a6a-350a-2ae8-4f70e3d69bfa"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "4 GB" },
                    { 87L, 17L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("00a91bea-54fe-4fe1-b75e-e7fa9de303f9"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "FULL HD" },
                    { 61L, 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("fdcb8b87-a37f-e748-43b7-9483ce81538f"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "2 GB" },
                    { 26L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("f60b78fa-4cfd-4c30-8d65-c7ffd8ccc78a"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD A10" },
                    { 29L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("a354d9b0-5a70-7671-f9b6-48d54090a5d9"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD A9" },
                    { 28L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("112ee7a1-f882-40de-ade0-3c34c65d5a5e"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD A8" },
                    { 27L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("02341cf5-ff68-4db4-8029-f11638717e30"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD A6" },
                    { 25L, 4L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("06343d34-3282-4fe1-9ba8-615f5decfc56"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Wireless" },
                    { 24L, 4L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("c0b3920a-22a2-41ef-9f8c-63ea6a92b996"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Wired" },
                    { 23L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("f25a4ebc-1cf9-4d73-b681-34ca85dc47d4"), 12, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Yellow" },
                    { 22L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("e9293c48-23b6-46ee-85f0-e96ac21d2dca"), 11, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "White" },
                    { 20L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("df1afad1-5cd8-4102-aeed-0b0089c366c7"), 10, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Silver" },
                    { 19L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("b41f5167-cb97-49c0-9737-2cfbd858292a"), 9, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Rose Gold" },
                    { 18L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("feb2d609-20de-4ba7-a890-2bcffc3a495e"), 8, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Red" },
                    { 17L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("55e23737-653d-4873-94b4-15b324c8b600"), 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Perl" },
                    { 16L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("0cfe800d-03f1-4cf7-af47-5d8302135015"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Matt Black" },
                    { 15L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("127a1f68-bf72-47b2-922f-327f717cebdd"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Jet Black" },
                    { 14L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2917ca08-91af-4dee-8fbf-e65a60152a10"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Green" },
                    { 13L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("4d8985d1-d4df-4d4c-b6c7-d0e2a7ea43b8"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Gold" },
                    { 12L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("bccb0952-79a2-4bc6-8243-bc84471d0ab6"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Coral" },
                    { 11L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("3b41b238-3afd-442b-a128-057007ad0735"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Blue" },
                    { 10L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("f9c29f18-f5ba-473f-9b22-7debae001592"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Black" },
                    { 62L, 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("7ef6f89d-6934-4c89-f148-f165a7a2131d"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "3 GB" },
                    { 8L, 2L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("a67b07f2-3e26-4cdd-97d9-7a78e8033728"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Wired" },
                    { 4L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("b01a3b22-70b8-4bc7-881c-cb7c8afe8363"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "2TB" },
                    { 2L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("878dd510-e4dd-40af-ac15-cedd4d965ff4"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "1TB" },
                    { 6L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("888ed4f5-ce02-4c5e-a651-3a3689d22336"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "512GB" },
                    { 3L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("9e8716d8-ae12-4931-a586-bad2ac49e5da"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "256GB" },
                    { 1L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("01ee0d37-bf7e-4f1b-b7ba-9e45a01ab6dd"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "128GB" },
                    { 7L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("c872001c-1c22-4b73-8af4-df3bf78b6a7b"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "64GB" },
                    { 30L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("84a4fd4d-6c2b-1e19-5703-29e5bcd320b6"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD Ryzen 3" },
                    { 31L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("c1e82da2-d812-fdf0-7837-b586149c23d2"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD Ryzen 5" },
                    { 9L, 2L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("4bb4ab86-b506-45bc-be7c-3ee0d7a8fa0a"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Wireless Charging" },
                    { 33L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("49df6b48-4f2e-9e7a-64ba-20e0921d8e3d"), 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD Ryzen 9" },
                    { 32L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("a8e7b8d7-c584-80d0-278f-672dae2fce63"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "AMD Ryzen 7" },
                    { 60L, 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("d65a9147-6978-eca6-301b-14de761edc4d"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "1 GB" },
                    { 59L, 10L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("69dc951c-bf75-1e45-e5ea-39cae3428f23"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "16 GB" },
                    { 58L, 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("b0b9458f-a9be-4e69-3f6a-7cbd0b1ad094"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "New" },
                    { 57L, 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("7db9ce23-5c49-7dfa-14e7-eab2e4a1bf2f"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "F" },
                    { 55L, 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("47b91ac8-63ab-64c7-30de-4b4c2f2af03b"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "C" },
                    { 54L, 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2e01c83c-a30f-7424-3e83-ac7717cb9ac8"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "B" },
                    { 53L, 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("d53a1c95-7bd5-abed-2e4b-e0b980a03456"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "A" },
                    { 52L, 8L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2a5360d5-ed45-d687-f4ae-248de132fbcd"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "GPS" },
                    { 51L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("1e7819d1-9294-4362-a0fa-713d7d49864a"), 8, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "10th" },
                    { 50L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("cde17510-6c59-5bf6-e97c-9fedbeaf01fc"), 7, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "9th" },
                    { 49L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("fd4b9258-6377-48f9-beb9-c687efb7760c"), 6, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "7th" },
                    { 48L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("519ff6e7-879d-4840-844b-9d128067cf22"), 5, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "6th" },
                    { 47L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("fc2abc1f-181f-4732-9464-409a838c6b3a"), 4, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "5th" },
                    { 56L, 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("52968ab0-16b0-29e5-fa7d-d28f80e6895c"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "D" },
                    { 45L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("1040ed9a-6579-8187-428c-42dbf4bfe53c"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "3rd" },
                    { 46L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("ec57b816-c930-ac85-84c9-56dcb7d4a863"), 3, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "4th" },
                    { 35L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("5a4d561a-1e65-d926-c25f-fc1e860a4f64"), 9, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Intel Core2 Duo" },
                    { 36L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("357edc67-1cde-be37-48a9-3c0926ed1d2a"), 10, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Intel Core I3" },
                    { 34L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("d79ab349-84e1-7e9d-8d53-3745657986cd"), 8, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Intel Celeron" },
                    { 38L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("b4183cb7-2b7f-8197-32a0-e605a5ed35b3"), 12, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Intel Core I7" },
                    { 39L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("90c21035-1d20-ce6b-b92c-707c5257249d"), 13, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Intel Core I9" },
                    { 37L, 5L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("2159df84-8531-709a-3b4a-950eca207bd0"), 11, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "Intel Core I5" },
                    { 42L, 6L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("3821e18f-9f26-3c7f-78bf-b36502ef3e48"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "SLIM" },
                    { 41L, 6L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("9d51c984-983d-a724-174f-7d76e4deae3b"), 2, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "PRO" },
                    { 43L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("fd30b229-4c85-24f0-3070-2085469c7b20"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "1st" },
                    { 44L, 7L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("8343814d-539e-6f98-d73c-e476a952a7b9"), 1, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "2nd" },
                    { 40L, 6L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, new Guid("3c9b9812-1876-7af8-7829-2373763d9871"), 0, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), "LIMITED" }
                });

            migrationBuilder.InsertData(
                table: "CategoryAttributes",
                columns: new[] { "Id", "AttributeNameId", "CategoryId", "CreatedDate", "IsDeleted", "IsEditionAttribute", "ReferenceId", "UpdatedDate" },
                values: new object[,]
                {
                    { 25L, 9L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("a071e656-bca3-4e1a-b662-f686362b127f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 24L, 3L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("7a136313-5ae1-4d60-872d-600fa7250045"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 26L, 19L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("e4ee507d-2e95-4128-82bc-8f1ef73d7e1f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 27L, 12L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("705c3868-61e0-4261-ab8f-73dcd8ca26c2"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 28L, 10L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("49aeb52a-fb2c-4d1a-a9e4-556dca56afcf"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 29L, 23L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("30975c13-70e8-4786-bc82-2b1021ba9442"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 30L, 15L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("26ea7463-5ec2-407f-abdb-c88fc21ff301"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 31L, 21L, 6L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("8e00afcf-0c00-4a14-839d-b1efbf57ec24"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 33L, 17L, 6L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("582f2a63-0861-4abc-89b2-ccfb38c2df8f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 43L, 9L, 7L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("4f2844db-ce0d-4b05-8d4a-e2876bd9a251"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 35L, 25L, 6L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("635781d8-39b8-4802-82dc-4cfc28cebeaf"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 40L, 16L, 7L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("6700867e-d3b7-4db7-815f-44d5489ede3f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 41L, 18L, 7L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("c5c17cb3-ba28-4f21-a509-eb56023c9fd9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 42L, 17L, 7L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("cc7b65bb-df23-4159-9b12-1b3cd0852346"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 36L, 4L, 8L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("6588e2a1-ce29-45fa-9488-48f6cf58614d"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 37L, 2L, 8L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("47520495-6e9b-4a72-b485-13fbd92be57a"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 38L, 11L, 8L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("9b181b2a-6b3e-4227-b720-8aa625e77a4f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 23L, 24L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("0991b01f-b6d4-4d4b-be8b-c93be87717d7"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 39L, 9L, 8L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("871105a0-d0b0-4d3e-9b2c-102a804ed33a"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 34L, 9L, 6L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("c3b72b43-a084-4c2c-9be2-df87b7709247"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 22L, 7L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("acce1287-d483-4950-83bf-a6abd5d25ec7"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 7L, 14L, 2L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("15df3fae-3d71-42db-8375-82dd40cc52b9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 20L, 9L, 4L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("b34c97d3-905b-4bfb-a5be-9391b64d8b8c"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 44L, 3L, 9L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("450ecadc-ba1e-4970-8ce4-265793b2dd8c"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 1L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("032604df-0556-4a54-83e2-cdbd3e70abea"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 2L, 13L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("8610f73c-a9c7-45e2-8d26-4e2265bcd848"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 3L, 3L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("8e8517ad-ca74-4e43-8d6f-d363c288fa0c"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 4L, 9L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("b2a434ad-7746-4413-bffe-3e816064befa"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 5L, 22L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("15df3fae-6d70-42db-8375-82dd40cc52b9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 6L, 1L, 2L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("15df3fae-2d75-42db-8375-82dd40cc52b9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 8L, 3L, 2L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("4d16526a-f5bb-4c2a-af63-1b47b09e499e"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 21L, 5L, 5L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("c728d940-a93b-492c-915e-d3e45b95365f"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 9L, 9L, 2L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("15df3fae-5d73-42db-8375-82dd40cc52b9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 11L, 1L, 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("7592d657-6c30-4c84-968e-d4cf35d3e9f9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 12L, 14L, 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("46b9e41b-0fb1-4f3a-a5e2-c6c8cd975043"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 13L, 3L, 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("15df3fae-9d72-42db-8375-82dd40cc52b9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 14L, 9L, 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("7dc3919a-a887-40af-ba04-c58785ff0dff"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 15L, 20L, 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("7fbf4e9b-00a0-40f5-8eec-497cfc41b6ae"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 16L, 8L, 3L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("6330eb1a-1e86-465e-9bd7-623f1dd08be2"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 17L, 1L, 4L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("caa3b4f6-322b-4019-a2f8-03498be48342"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 18L, 3L, 4L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("23af5bed-82fb-497a-9df4-817547e7e4a5"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 19L, 6L, 4L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, true, new Guid("353b86a1-7d37-4571-905a-0e3ea0ba44ef"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 10L, 22L, 2L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("25df3fae-5d76-42db-8375-82dd40cc52b9"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) },
                    { 45L, 9L, 9L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), false, false, new Guid("f71db21d-ae8f-4fe8-a905-6eb64da29e65"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BrandId", "CategoryId", "CreatedById", "CreatedDate", "IsActive", "IsDeleted", "Name", "ReferenceId", "UpdatedDate" },
                values: new object[] { 1L, 1L, 1L, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), true, false, "iPhone XS", new Guid("7282f9f0-9aff-41d8-b5cb-acdf55bcd5f0"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

            migrationBuilder.InsertData(
                table: "Editions",
                columns: new[] { "Id", "Close", "CreatedById", "CreatedDate", "CurrentAverage", "Highest", "IsActive", "IsDeleted", "Lowest", "Name", "Open", "ProductId", "Ratio", "ReferenceId", "UpdatedDate" },
                values: new object[] { 1L, 0.0, 1L, new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532), 0.0, 0.0, true, false, 0.0, "128 GB", 0.0, 1L, 0.0, new Guid("4a42599c-af0b-42b1-b2b1-60896d5f0999"), new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532) });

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

            migrationBuilder.CreateIndex(
                name: "IX_AttributeNames_CreatedById",
                table: "AttributeNames",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeValues_AttributeNameId",
                table: "AttributeValues",
                column: "AttributeNameId");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeValues_CreatedById",
                table: "AttributeValues",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BrandHourly_BrandId",
                table: "BrandHourly",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Brands_CreatedById",
                table: "Brands",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Name",
                table: "Brands",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Brands_ReferenceId",
                table: "Brands",
                column: "ReferenceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CreatedById",
                table: "Categories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryAttributes_AttributeNameId",
                table: "CategoryAttributes",
                column: "AttributeNameId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryAttributes_CategoryId",
                table: "CategoryAttributes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_EditionAttribute_AttributeNameId",
                table: "EditionAttribute",
                column: "AttributeNameId");

            migrationBuilder.CreateIndex(
                name: "IX_EditionAttribute_AttributeValueId",
                table: "EditionAttribute",
                column: "AttributeValueId");

            migrationBuilder.CreateIndex(
                name: "IX_EditionAttribute_EditionId",
                table: "EditionAttribute",
                column: "EditionId");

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
                name: "IX_Editions_CreatedById",
                table: "Editions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Editions_ProductId",
                table: "Editions",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_LinkActivities_LinkId",
                table: "LinkActivities",
                column: "LinkId");

            migrationBuilder.CreateIndex(
                name: "IX_Links_CreatedById",
                table: "Links",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Links_ProviderId",
                table: "Links",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_Links_SpecificationId",
                table: "Links",
                column: "SpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandId",
                table: "Products",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CreatedById",
                table: "Products",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RawPrices_LinkId",
                table: "RawPrices",
                column: "LinkId");

            migrationBuilder.CreateIndex(
                name: "IX_RawPrices_SpecificationId",
                table: "RawPrices",
                column: "SpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecificationAttribute_AttributeNameId",
                table: "SpecificationAttribute",
                column: "AttributeNameId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecificationAttribute_AttributeValueId",
                table: "SpecificationAttribute",
                column: "AttributeValueId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecificationAttribute_SpecificationId",
                table: "SpecificationAttribute",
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
                name: "IX_Specifications_EditionId",
                table: "Specifications",
                column: "EditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_BusinessId",
                table: "Users",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_WatchListEditions_EditionId",
                table: "WatchListEditions",
                column: "EditionId");

            migrationBuilder.CreateIndex(
                name: "IX_WatchLists_UserId",
                table: "WatchLists",
                column: "UserId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BrandHourly");

            migrationBuilder.DropTable(
                name: "CategoryAttributes");

            migrationBuilder.DropTable(
                name: "EditionAttribute");

            migrationBuilder.DropTable(
                name: "EditionDaily");

            migrationBuilder.DropTable(
                name: "EditionHourly");

            migrationBuilder.DropTable(
                name: "EditionMonthly");

            migrationBuilder.DropTable(
                name: "LinkActivities");

            migrationBuilder.DropTable(
                name: "Markets");

            migrationBuilder.DropTable(
                name: "RawPrices");

            migrationBuilder.DropTable(
                name: "SpecificationAttribute");

            migrationBuilder.DropTable(
                name: "SpecificationDaily");

            migrationBuilder.DropTable(
                name: "SpecificationHourly");

            migrationBuilder.DropTable(
                name: "SpecificationMonthly");

            migrationBuilder.DropTable(
                name: "WatchListEditions");

            migrationBuilder.DropTable(
                name: "Links");

            migrationBuilder.DropTable(
                name: "AttributeValues");

            migrationBuilder.DropTable(
                name: "WatchLists");

            migrationBuilder.DropTable(
                name: "Providers");

            migrationBuilder.DropTable(
                name: "Specifications");

            migrationBuilder.DropTable(
                name: "AttributeNames");

            migrationBuilder.DropTable(
                name: "Editions");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Brands");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Businesses");
        }
    }
}
