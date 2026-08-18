using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SalamTech.Core.Migrations
{
    public partial class AddHospitalDepartments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "AreaOrderOverrides",
                schema: "dbo",
                columns: table => new
                {
                    RequestAreaId = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AreaOrderOverrides", x => new { x.RequestAreaId, x.AreaId });
                });

            migrationBuilder.CreateTable(
                name: "Blog",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    inactive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isVideo = table.Column<bool>(type: "bit", nullable: false),
                    NewBlog = table.Column<bool>(type: "bit", nullable: false),
                    TypeID = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blog", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "BloodType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloodType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContractDurationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractDurationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContractService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Fees = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractService", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    Isdefault = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DailyInformation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyInformation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Day",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Day", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DurationMedicalExamination",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DurationMedicalExamination", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "features",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_features", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FoodAllergies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodAllergies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gender",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gender", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Insurance_Companies",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Insurance_Companies", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LegalDocumentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Doc_Desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Doc_DescAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CSDocumnet = table.Column<bool>(type: "bit", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    RequiredImages = table.Column<int>(type: "int", nullable: true),
                    ImageCount = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegalDocumentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaritalStatues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaritalStatues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MedicalExaminationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    descriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalExaminationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MedicineAllergies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicineAllergies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MilitaryStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MilitaryStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringDeviceLevel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringDeviceLevel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Occupation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Occupation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Offer_Categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SpecID = table.Column<int>(type: "int", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DecriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentID = table.Column<int>(type: "int", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offer_Categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "PatientRelationshipTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientRelationshipTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientSymptoms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientSymptoms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientWallet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientWallet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestTypeRoyalMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTypeRoyalMedia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SeniorityLevel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    SeniorityOrder = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeniorityLevel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Service",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Service", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicService_ClinicService",
                        column: x => x.ParentId,
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServicePhase2",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePhase2", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Specialist",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    inactive = table.Column<bool>(type: "bit", nullable: false),
                    ShowToPatient = table.Column<bool>(type: "bit", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specialist", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Specialist_Specialist",
                        column: x => x.ParentId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Status",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Status", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Symptoms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpecialityId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Symptoms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserTypeNmae = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PostSection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BlogId = table.Column<int>(type: "int", nullable: false),
                    SubTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Paragraph = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Order = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostSection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostSection_Blog_BlogId",
                        column: x => x.BlogId,
                        principalTable: "Blog",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractPackage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractServiceId = table.Column<int>(type: "int", nullable: false),
                    ContractDurationId = table.Column<int>(type: "int", nullable: false),
                    Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractPackage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegisterPackage_RegisterDurationType",
                        column: x => x.ContractDurationId,
                        principalTable: "ContractDurationType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegisterPackage_RegisterService",
                        column: x => x.ContractServiceId,
                        principalTable: "ContractService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "City",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_City", x => x.Id);
                    table.ForeignKey(
                        name: "FK_City_Country",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringDevice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MonitoringDeviceLevelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringDevice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonitoringDevice_MonitoringDeviceLevel",
                        column: x => x.MonitoringDeviceLevelId,
                        principalTable: "MonitoringDeviceLevel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoyalMediaFormcs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MobileOrPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CountryCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Profession = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CompanyName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FullCompanyAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Area = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BuildingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    RequestDetails = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AdditionalRequirementsOrSuggestionsOrComplaints = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoyalMediaFormcs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoyalMediaFormcs_RequestTypeRoyalMedia",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestTypeRoyalMedia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceSpecialist",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    SpecialistId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceSpecialist", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceSpecialist_Service",
                        column: x => x.ServiceId,
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceSpecialist_Specialist",
                        column: x => x.SpecialistId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientSymptomDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientSymptomsId = table.Column<int>(type: "int", nullable: false),
                    SymptomId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientSymptomDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientSymptomDetails_PatientSymptoms_PatientSymptomsId",
                        column: x => x.PatientSymptomsId,
                        principalTable: "PatientSymptoms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientSymptomDetails_Symptoms_SymptomId",
                        column: x => x.SymptomId,
                        principalTable: "Symptoms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UserTypeId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    RoleID = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValueSql: "((0))"),
                    FCM = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "((0))"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_User",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_User_UserType",
                        column: x => x.UserTypeId,
                        principalTable: "UserType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Area",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Area", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Area_City",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CRM_Activities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    CallType = table.Column<int>(type: "int", nullable: false),
                    Inquiries = table.Column<int>(type: "int", nullable: false),
                    CallStatus = table.Column<int>(type: "int", nullable: false),
                    ActivityDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CRM_Activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CRM_Activities_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Doctor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FullNameAr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    Birthday = table.Column<DateTime>(type: "date", nullable: true),
                    SpecialistId = table.Column<int>(type: "int", nullable: true),
                    SeniorityLevelId = table.Column<int>(type: "int", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DoctorInfo = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DoctorInfoAr = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NationalityId = table.Column<int>(type: "int", nullable: false),
                    NationalID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SyndicateID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FacebookAccount = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ProfileStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())", comment: ""),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    NickName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NickNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZohoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZohoLastModifiedUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsZohoDeleted = table.Column<bool>(type: "bit", nullable: false),
                    FirstNameArNormalized = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstNameEnNormalized = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NickFirstNameArNormalized = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NickFirstNameEnNormalized = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullNameArNormalizedAll = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NickNameArNormalizedAll = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullNameEnNormalizedAll = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NickNameEnNormalizedAll = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doctor_Country",
                        column: x => x.NationalityId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctor_Gender",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctor_SeniorityLevel",
                        column: x => x.SeniorityLevelId,
                        principalTable: "SeniorityLevel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctor_Specialist",
                        column: x => x.SpecialistId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctor_Status",
                        column: x => x.StatusId,
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctor_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicalConsultationForm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SpecialityId = table.Column<int>(type: "int", nullable: false),
                    Symptoms = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Question = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSDATETIME()"),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalConsultationForm", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalConsultationForm_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MobileClinicForm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MobailPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    BuildingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Floor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Aparment = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    SpecialityId = table.Column<int>(type: "int", nullable: true),
                    SubSpecialistyId = table.Column<int>(type: "int", nullable: true),
                    GenderId = table.Column<int>(type: "int", nullable: true),
                    SeniorityLevelId = table.Column<int>(type: "int", nullable: true),
                    Describtion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Symptoms = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SepcialRecuirements = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileClinicForm", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MobileClinicForm_Area",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicForm_City",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicForm_Gender",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicForm_SeniorityLevel",
                        column: x => x.SeniorityLevelId,
                        principalTable: "SeniorityLevel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicForm_Speciality",
                        column: x => x.SpecialityId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicForm_SubSpeciality",
                        column: x => x.SubSpecialistyId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicForm_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringDeviceRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BuildingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StreetName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FloorNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApartmentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    NumberOfDays = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Hours = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    MonitoringDeviceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringDeviceRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonitoringDeviceRequest_Area",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MonitoringDeviceRequest_City",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MonitoringDeviceRequest_MonitoringDevice",
                        column: x => x.MonitoringDeviceId,
                        principalTable: "MonitoringDevice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MonitoringDeviceRequest_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NursingService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MobailPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    BuildingNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Floor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Apartment = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    FromDay = table.Column<DateTime>(type: "date", nullable: true),
                    ToDay = table.Column<DateTime>(type: "date", nullable: true),
                    FromHour = table.Column<TimeSpan>(type: "time(3)", nullable: true),
                    ToHour = table.Column<TimeSpan>(type: "time(3)", nullable: true),
                    GenderId = table.Column<int>(type: "int", nullable: true),
                    ServiceId = table.Column<int>(type: "int", nullable: true),
                    Service = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SpecialRequiremets = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NursingService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NursingService_Area",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NursingService_City",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NursingService_Gender",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NursingService_ServicePhase2",
                        column: x => x.ServiceId,
                        principalTable: "ServicePhase2",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NursingService_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Patient",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FullNameAr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    Birthdate = table.Column<DateTime>(type: "date", nullable: false),
                    NationalityId = table.Column<int>(type: "int", nullable: false),
                    OccupationId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyContact = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Latitude = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Longitude = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BlockNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FloorNo = table.Column<int>(type: "int", nullable: true),
                    ApartmentNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProfileStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "date", nullable: true, defaultValueSql: "(getdate())"),
                    ZohoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patient_Area",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patient_City",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patient_Country",
                        column: x => x.NationalityId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patient_Country1",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patient_Gender",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patient_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubArea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubArea", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubArea_Area_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Contract",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractPackageId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contract", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contract_Contract",
                        column: x => x.ContractPackageId,
                        principalTable: "ContractPackage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contract_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Doctor_Videos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorID = table.Column<int>(type: "int", nullable: false),
                    VideoURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctor_Videos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doctor_Videos_Doctor_DoctorID",
                        column: x => x.DoctorID,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DoctorCertificate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TitleAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CertificateUrl = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ZohoCertificateId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorCertificate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorCertificate_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    LegalDocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    DocumentOrder = table.Column<int>(type: "int", nullable: true),
                    DocumentUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CrreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorDocument_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorDocument_LegalDocumentType",
                        column: x => x.LegalDocumentTypeId,
                        principalTable: "LegalDocumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorMedicalExaminationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    MedicalExaminationTypeId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorMedicalExaminationType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorMedicalExaminationType_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorMedicalExaminationType_MedicalExaminationType",
                        column: x => x.MedicalExaminationTypeId,
                        principalTable: "MedicalExaminationType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorSubSpecialist",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    SubSpecialistId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSubSpecialist", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorSubSpecialist_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorSubSpecialist_Specialist",
                        column: x => x.SubSpecialistId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MobileClinicConfirmationForm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    MobileClinicFormId = table.Column<int>(type: "int", nullable: true),
                    DoctorName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    GenderId = table.Column<int>(type: "int", nullable: true),
                    SpecialityId = table.Column<int>(type: "int", nullable: true),
                    SeniorityLevelId = table.Column<int>(type: "int", nullable: true),
                    ConsultationFees = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ExtraMedicationAndEquipmentFees = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedArrivalAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstimatedArrivalText = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PayNowUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsShow = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileClinicConfirmationForm", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MobileClinicConfirmationForm_Gender",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicConfirmationForm_MobileClinicForm",
                        column: x => x.MobileClinicFormId,
                        principalTable: "MobileClinicForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicConfirmationForm_SeniorityLevel",
                        column: x => x.SeniorityLevelId,
                        principalTable: "SeniorityLevel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicConfirmationForm_Specialist",
                        column: x => x.SpecialityId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MobileClinicConfirmationForm_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MonitoringDeviceConfirmation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    MonitoringDeviceRequestId = table.Column<int>(type: "int", nullable: true),
                    MonitoringDeviceLevelId = table.Column<int>(type: "int", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DoctorOrAgentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MonitoringDevicesLevel = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NumberOfDays = table.Column<int>(type: "int", nullable: true),
                    FromDay = table.Column<DateTime>(type: "date", nullable: true),
                    ToDay = table.Column<DateTime>(type: "date", nullable: true),
                    FromHour = table.Column<TimeSpan>(type: "time(3)", nullable: true),
                    ToHour = table.Column<TimeSpan>(type: "time(3)", nullable: true),
                    FeesPerDay = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalFees = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PayNowUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsShow = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonitoringDeviceConfirmation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonitoringDeviceConfirmation_MonitoringDeviceLevel",
                        column: x => x.MonitoringDeviceLevelId,
                        principalTable: "MonitoringDeviceLevel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MonitoringDeviceConfirmation_MonitoringDeviceRequest",
                        column: x => x.MonitoringDeviceRequestId,
                        principalTable: "MonitoringDeviceRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MonitoringDeviceConfirmation_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NursingConfirmation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    NursingServiceId = table.Column<int>(type: "int", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    GenderId = table.Column<int>(type: "int", nullable: true),
                    NumberOfDays = table.Column<int>(type: "int", nullable: true),
                    FromDay = table.Column<DateTime>(type: "date", nullable: true),
                    ToDay = table.Column<DateTime>(type: "date", nullable: true),
                    FromHour = table.Column<TimeSpan>(type: "time(3)", nullable: true),
                    ToHour = table.Column<TimeSpan>(type: "time(3)", nullable: true),
                    ServiceLevel = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FeesPerDay = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalFees = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ExtraMedicationAndEquipmentFees = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayNowUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsShow = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NursingConfirmation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NursingConfirmation_Gender",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NursingConfirmation_NursingService",
                        column: x => x.NursingServiceId,
                        principalTable: "NursingService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NursingConfirmation_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorRate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    Rate = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Clinic_Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorRate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorRate_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorRate_Patient",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Patient_Insurance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    Insurance_CompanyID = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patient_Insurance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patient_Insurance_Insurance_Companies_Insurance_CompanyID",
                        column: x => x.Insurance_CompanyID,
                        principalTable: "Insurance_Companies",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patient_Insurance_Patient_PatientID",
                        column: x => x.PatientID,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Service = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    ServiceFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Paid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientAccounts_Patient_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientFavoirtDoctor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    IsFavoirt = table.Column<bool>(type: "bit", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientFavoirtDoctor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientFavoirtDoctor_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientFavoirtDoctor_Patient",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientFoodAllergies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FoodAllergiesId = table.Column<int>(type: "int", nullable: false),
                    Patient = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientFoodAllergies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientFoodAllergies_FoodAllergies",
                        column: x => x.FoodAllergiesId,
                        principalTable: "FoodAllergies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientFoodAllergies_Patient",
                        column: x => x.Patient,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientMedicalInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    Height = table.Column<int>(type: "int", nullable: true),
                    Weight = table.Column<int>(type: "int", nullable: true),
                    Pressure = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SugarLevel = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    BloodTypeId = table.Column<int>(type: "int", nullable: true),
                    OtherAllergies = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Prescriptions = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CurrentMedication = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PastMedication = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ChronicDiseases = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Iinjuries = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Surgeries = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientMedicalInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientMedicalInfo_BloodType",
                        column: x => x.BloodTypeId,
                        principalTable: "BloodType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientMedicalInfo_Patient",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientMedicineAllergies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicineAllergiesId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientMedicineAllergies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientMedicineAllergies_MedicineAllergies",
                        column: x => x.MedicineAllergiesId,
                        principalTable: "MedicineAllergies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientMedicineAllergies_Patient",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityTypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Longitude = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BlockNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FloorNo = table.Column<int>(type: "int", nullable: true),
                    Area_PackageID = table.Column<int>(type: "int", nullable: true),
                    ApartmentNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FixedFee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubAreaID = table.Column<int>(type: "int", nullable: true),
                    Poly_infoID = table.Column<int>(type: "int", nullable: true),
                    FollowUp_Period = table.Column<int>(type: "int", nullable: true),
                    Code = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZohoRecordId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthEntity_Area_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HealthEntity_City_CityId",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HealthEntity_Country_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HealthEntity_HealthEntityType",
                        column: x => x.HealthEntityTypeId,
                        principalTable: "HealthEntityType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HealthEntity_SubArea_SubAreaID",
                        column: x => x.SubAreaID,
                        principalTable: "SubArea",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntity_Offers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    Offer_Categoriesid = table.Column<int>(type: "int", nullable: false),
                    PriceBefore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPerc = table.Column<int>(type: "int", nullable: false),
                    PriceAfter = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ServiceNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceDescEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SessionCount = table.Column<int>(type: "int", nullable: true),
                    DescAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfferSubCategoryID = table.Column<int>(type: "int", nullable: false),
                    Doctor_Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CS_Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfferStatus = table.Column<int>(type: "int", nullable: false),
                    ServiceNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceDescAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntity_Offers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthEntity_Offers_HealthEntity_HealthEntityId",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HealthEntity_Offers_Offer_Categories_Offer_Categoriesid",
                        column: x => x.Offer_Categoriesid,
                        principalTable: "Offer_Categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityID = table.Column<int>(type: "int", nullable: false),
                    featureID = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityFeatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthEntityFeatures_features_featureID",
                        column: x => x.featureID,
                        principalTable: "features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HealthEntityFeatures_HealthEntity_HealthEntityID",
                        column: x => x.HealthEntityID,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityGallery",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityGallery", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalCenterGallery_MedicalCenter",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityPhone",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityPhone", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBrachPhone_MedicalServiceBranch",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    ClinicServiceId = table.Column<int>(type: "int", nullable: false),
                    Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: true, defaultValueSql: "((0))"),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBranchClinicService_ClinicService",
                        column: x => x.ClinicServiceId,
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBranchClinicService_MedicalServiceBranch",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityVideos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    VideoURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityVideos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthEntityVideos_HealthEntity_HealthEntityId",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityWorkingDay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    DayId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityWorkingDay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBrachWorkingDay_Day",
                        column: x => x.DayId,
                        principalTable: "Day",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBrachWorkingDay_MedicalServiceBranch",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HospitalDepartments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    SpecialistId = table.Column<int>(type: "int", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalDepartments_HealthEntity_HealthEntityId",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HospitalDepartments_Specialist_SpecialistId",
                        column: x => x.SpecialistId,
                        principalTable: "Specialist",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityOffer_Images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntity_OffersId = table.Column<int>(type: "int", nullable: false),
                    ImageURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityOffer_Images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthEntityOffer_Images_HealthEntity_Offers_HealthEntity_OffersId",
                        column: x => x.HealthEntity_OffersId,
                        principalTable: "HealthEntity_Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityServiceDay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityServiceId = table.Column<int>(type: "int", nullable: false),
                    DayId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityServiceDay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalCenterClinicServiceDay_Day",
                        column: x => x.DayId,
                        principalTable: "Day",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalCenterClinicServiceDay_MedicalCenterClinicService",
                        column: x => x.HealthEntityServiceId,
                        principalTable: "HealthEntityService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityWorkingDayTime",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityWorkingDayId = table.Column<int>(type: "int", nullable: false),
                    TimeFrom = table.Column<TimeSpan>(type: "time", nullable: false),
                    TimeTo = table.Column<TimeSpan>(type: "time", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityWorkingDayTime", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBranchWorkingDayTime_MedicalServiceBrachWorkingDay",
                        column: x => x.HealthEntityWorkingDayId,
                        principalTable: "HealthEntityWorkingDay",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityDoctor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HealthEntityId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityDoctor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthEntityDoctor_HospitalDepartments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "HospitalDepartments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBranchDoctor_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBranchDoctor_MedicalServiceBranch",
                        column: x => x.HealthEntityId,
                        principalTable: "HealthEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HealthEntityServiceDayTime",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    HealthEntityServiceDayId = table.Column<int>(type: "int", nullable: false),
                    TimeFrom = table.Column<TimeSpan>(type: "time", nullable: false),
                    TimeTo = table.Column<TimeSpan>(type: "time", nullable: false),
                    Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DurationMedicalExamination = table.Column<decimal>(type: "decimal(4,2)", nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthEntityServiceDayTime", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalCenterClinicServiceDayTime_MedicalCenterClinicServiceDay",
                        column: x => x.HealthEntityServiceDayId,
                        principalTable: "HealthEntityServiceDay",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorWorkingDay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorMedicalExaminationTypeId = table.Column<int>(type: "int", nullable: true),
                    HealthEntityDoctorId = table.Column<int>(type: "int", nullable: true),
                    DayId = table.Column<int>(type: "int", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    WorkingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorWorkingDay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorWorkingDay_DoctorMedicalExaminationType",
                        column: x => x.DoctorMedicalExaminationTypeId,
                        principalTable: "DoctorMedicalExaminationType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBranchDoctorWorkingDay_Day",
                        column: x => x.DayId,
                        principalTable: "Day",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalServiceBranchDoctorWorkingDay_MedicalServiceBranchDoctor",
                        column: x => x.HealthEntityDoctorId,
                        principalTable: "HealthEntityDoctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorWorkingDayTime",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorWorkingDayId = table.Column<int>(type: "int", nullable: false),
                    TimeFrom = table.Column<TimeSpan>(type: "time(4)", nullable: false),
                    TimeTo = table.Column<TimeSpan>(type: "time(4)", nullable: false),
                    Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FollowUp_Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DurationMedicalExaminationId = table.Column<int>(type: "int", nullable: true),
                    MaxNoOfPatients = table.Column<int>(type: "int", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    ZohoScheduleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorWorkingDayTime", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorWorkingDayTime_DurationMedicalExamination",
                        column: x => x.DurationMedicalExaminationId,
                        principalTable: "DurationMedicalExamination",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Table_2_MedicalServiceBranchDoctorWorkingDay",
                        column: x => x.DoctorWorkingDayId,
                        principalTable: "DoctorWorkingDay",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientAppointment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: true),
                    DoctorWorkingDayTimeId = table.Column<int>(type: "int", nullable: true),
                    HealthEntityServiceDayTimeId = table.Column<int>(type: "int", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Fees = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CancelBy = table.Column<int>(type: "int", nullable: true),
                    CancelReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsCancel = table.Column<bool>(type: "bit", nullable: false),
                    IsSeen = table.Column<bool>(type: "bit", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: true),
                    IsNoShow = table.Column<bool>(type: "bit", nullable: true),
                    NotifiedBefore24H = table.Column<bool>(type: "bit", nullable: true),
                    AgoraThreadId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgoraToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgoraChannelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMethodID = table.Column<int>(type: "int", nullable: true),
                    Fawryrefnum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FawrySign = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Patient_InsuranceID = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    BookedBy_UserID = table.Column<int>(type: "int", nullable: true),
                    CanceledBy_UserID = table.Column<int>(type: "int", nullable: true),
                    EditedBy_UserID = table.Column<int>(type: "int", nullable: true),
                    HealthEntity_OffersID = table.Column<int>(type: "int", nullable: true),
                    MedicalExaminationTypeID = table.Column<int>(type: "int", nullable: true),
                    ChangeStatusDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompleteAction = table.Column<int>(type: "int", nullable: true),
                    RelationshipTypeId = table.Column<int>(type: "int", nullable: true),
                    IsBookingForAnotherPatient = table.Column<bool>(type: "bit", nullable: true),
                    AnotherPatientFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnotherPatientPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZohoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentSlot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientAppointment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_Doctor",
                        column: x => x.DoctorId,
                        principalTable: "Doctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_DoctorWorkingDayTime",
                        column: x => x.DoctorWorkingDayTimeId,
                        principalTable: "DoctorWorkingDayTime",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_HealthEntity_Offers_HealthEntity_OffersID",
                        column: x => x.HealthEntity_OffersID,
                        principalTable: "HealthEntity_Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_HealthEntityServiceDayTime",
                        column: x => x.HealthEntityServiceDayTimeId,
                        principalTable: "HealthEntityServiceDayTime",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_MedicalExaminationType_MedicalExaminationTypeID",
                        column: x => x.MedicalExaminationTypeID,
                        principalTable: "MedicalExaminationType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_Patient",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_Patient_Insurance_Patient_InsuranceID",
                        column: x => x.Patient_InsuranceID,
                        principalTable: "Patient_Insurance",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_PatientRelationshipTypes_RelationshipTypeId",
                        column: x => x.RelationshipTypeId,
                        principalTable: "PatientRelationshipTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientEMR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientEMR", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientEMR_PatientAppointment",
                        column: x => x.AppointmentId,
                        principalTable: "PatientAppointment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientEMRDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientEMRId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientEMRDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientEMRDetail_PatientEMR",
                        column: x => x.PatientEMRId,
                        principalTable: "PatientEMR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientEMRDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientEMRId = table.Column<int>(type: "int", nullable: false),
                    DocumentUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientEMRDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientEMRDocument_PatientEMR",
                        column: x => x.PatientEMRId,
                        principalTable: "PatientEMR",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Area_CityId",
                table: "Area",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_AreaOrderOverrides_RequestAreaId",
                schema: "dbo",
                table: "AreaOrderOverrides",
                column: "RequestAreaId")
                .Annotation("SqlServer:Include", new[] { "AreaId", "Rank" });

            migrationBuilder.CreateIndex(
                name: "IX_City_CountryId",
                table: "City",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Contract_ContractPackageId",
                table: "Contract",
                column: "ContractPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Contract_DoctorId",
                table: "Contract",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractPackage_ContractDurationId",
                table: "ContractPackage",
                column: "ContractDurationId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractPackage_ContractServiceId",
                table: "ContractPackage",
                column: "ContractServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_CRM_Activities_UserID",
                table: "CRM_Activities",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor",
                table: "Doctor",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_1",
                table: "Doctor",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_GenderId",
                table: "Doctor",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_NationalityId",
                table: "Doctor",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_SeniorityLevelId",
                table: "Doctor",
                column: "SeniorityLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_SpecialistId",
                table: "Doctor",
                column: "SpecialistId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_StatusId",
                table: "Doctor",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_Videos_DoctorID",
                table: "Doctor_Videos",
                column: "DoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorCertificate_DoctorId",
                table: "DoctorCertificate",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorDocument_DoctorId",
                table: "DoctorDocument",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorDocument_LegalDocumentTypeId",
                table: "DoctorDocument",
                column: "LegalDocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorMedicalExaminationType_DoctorId",
                table: "DoctorMedicalExaminationType",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorMedicalExaminationType_MedicalExaminationTypeId",
                table: "DoctorMedicalExaminationType",
                column: "MedicalExaminationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorRate_DoctorId",
                table: "DoctorRate",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorRate_PatientId",
                table: "DoctorRate",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSubSpecialist_DoctorId",
                table: "DoctorSubSpecialist",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSubSpecialist_SubSpecialistId",
                table: "DoctorSubSpecialist",
                column: "SubSpecialistId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorWorkingDay_DayId",
                table: "DoctorWorkingDay",
                column: "DayId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorWorkingDay_DoctorMedicalExaminationTypeId",
                table: "DoctorWorkingDay",
                column: "DoctorMedicalExaminationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorWorkingDay_HealthEntityDoctorId",
                table: "DoctorWorkingDay",
                column: "HealthEntityDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorWorkingDayTime_DoctorWorkingDayId",
                table: "DoctorWorkingDayTime",
                column: "DoctorWorkingDayId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorWorkingDayTime_DurationMedicalExaminationId",
                table: "DoctorWorkingDayTime",
                column: "DurationMedicalExaminationId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntity_AreaId",
                table: "HealthEntity",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntity_CityId",
                table: "HealthEntity",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntity_CountryId",
                table: "HealthEntity",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntity_HealthEntityTypeId",
                table: "HealthEntity",
                column: "HealthEntityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntity_SubAreaID",
                table: "HealthEntity",
                column: "SubAreaID");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntity_Offers_HealthEntityId",
                table: "HealthEntity_Offers",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntity_Offers_Offer_Categoriesid",
                table: "HealthEntity_Offers",
                column: "Offer_Categoriesid");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityDoctor_DepartmentId",
                table: "HealthEntityDoctor",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityDoctor_DoctorId",
                table: "HealthEntityDoctor",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityDoctor_HealthEntityId",
                table: "HealthEntityDoctor",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityFeatures_featureID",
                table: "HealthEntityFeatures",
                column: "featureID");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityFeatures_HealthEntityID",
                table: "HealthEntityFeatures",
                column: "HealthEntityID");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityGallery_HealthEntityId",
                table: "HealthEntityGallery",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityOffer_Images_HealthEntity_OffersId",
                table: "HealthEntityOffer_Images",
                column: "HealthEntity_OffersId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityPhone_HealthEntityId",
                table: "HealthEntityPhone",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityService_ClinicServiceId",
                table: "HealthEntityService",
                column: "ClinicServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityService_HealthEntityId",
                table: "HealthEntityService",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityServiceDay_DayId",
                table: "HealthEntityServiceDay",
                column: "DayId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityServiceDay_HealthEntityServiceId",
                table: "HealthEntityServiceDay",
                column: "HealthEntityServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityServiceDayTime_HealthEntityServiceDayId",
                table: "HealthEntityServiceDayTime",
                column: "HealthEntityServiceDayId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityVideos_HealthEntityId",
                table: "HealthEntityVideos",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityWorkingDay_DayId",
                table: "HealthEntityWorkingDay",
                column: "DayId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityWorkingDay_HealthEntityId",
                table: "HealthEntityWorkingDay",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthEntityWorkingDayTime_HealthEntityWorkingDayId",
                table: "HealthEntityWorkingDayTime",
                column: "HealthEntityWorkingDayId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalDepartments_HealthEntityId",
                table: "HospitalDepartments",
                column: "HealthEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalDepartments_SpecialistId",
                table: "HospitalDepartments",
                column: "SpecialistId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalConsultationForm_CreatedAt",
                table: "MedicalConsultationForm",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalConsultationForm_SpecialityId",
                table: "MedicalConsultationForm",
                column: "SpecialityId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalConsultationForm_UserId",
                table: "MedicalConsultationForm",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicConfirmationForm_GenderId",
                table: "MobileClinicConfirmationForm",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicConfirmationForm_MobileClinicFormId",
                table: "MobileClinicConfirmationForm",
                column: "MobileClinicFormId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicConfirmationForm_SeniorityLevelId",
                table: "MobileClinicConfirmationForm",
                column: "SeniorityLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicConfirmationForm_SpecialityId",
                table: "MobileClinicConfirmationForm",
                column: "SpecialityId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicConfirmationForm_UserId",
                table: "MobileClinicConfirmationForm",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicForm_AreaId",
                table: "MobileClinicForm",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicForm_CityId",
                table: "MobileClinicForm",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicForm_GenderId",
                table: "MobileClinicForm",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicForm_SeniorityLevelId",
                table: "MobileClinicForm",
                column: "SeniorityLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicForm_SpecialityId",
                table: "MobileClinicForm",
                column: "SpecialityId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicForm_SubSpecialistyId",
                table: "MobileClinicForm",
                column: "SubSpecialistyId");

            migrationBuilder.CreateIndex(
                name: "IX_MobileClinicForm_UserId",
                table: "MobileClinicForm",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDevice_MonitoringDeviceLevelId",
                table: "MonitoringDevice",
                column: "MonitoringDeviceLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDeviceConfirmation_MonitoringDeviceLevelId",
                table: "MonitoringDeviceConfirmation",
                column: "MonitoringDeviceLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDeviceConfirmation_MonitoringDeviceRequestId",
                table: "MonitoringDeviceConfirmation",
                column: "MonitoringDeviceRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDeviceConfirmation_UserId",
                table: "MonitoringDeviceConfirmation",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDeviceRequest_AreaId",
                table: "MonitoringDeviceRequest",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDeviceRequest_CityId",
                table: "MonitoringDeviceRequest",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDeviceRequest_MonitoringDeviceId",
                table: "MonitoringDeviceRequest",
                column: "MonitoringDeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringDeviceRequest_UserId",
                table: "MonitoringDeviceRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingConfirmation_GenderId",
                table: "NursingConfirmation",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingConfirmation_NursingServiceId",
                table: "NursingConfirmation",
                column: "NursingServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingConfirmation_UserId",
                table: "NursingConfirmation",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingService_AreaId",
                table: "NursingService",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingService_CityId",
                table: "NursingService",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingService_GenderId",
                table: "NursingService",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingService_ServiceId",
                table: "NursingService",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_NursingService_UserId",
                table: "NursingService",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_AreaId",
                table: "Patient",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_CityId",
                table: "Patient",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_CountryId",
                table: "Patient",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_GenderId",
                table: "Patient",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_NationalityId",
                table: "Patient",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_UserId",
                table: "Patient",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_Insurance_Insurance_CompanyID",
                table: "Patient_Insurance",
                column: "Insurance_CompanyID");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_Insurance_PatientID",
                table: "Patient_Insurance",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAccounts_PatientId",
                table: "PatientAccounts",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_DoctorId",
                table: "PatientAppointment",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_DoctorWorkingDayTimeId",
                table: "PatientAppointment",
                column: "DoctorWorkingDayTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_HealthEntity_OffersID",
                table: "PatientAppointment",
                column: "HealthEntity_OffersID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_HealthEntityServiceDayTimeId",
                table: "PatientAppointment",
                column: "HealthEntityServiceDayTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_MedicalExaminationTypeID",
                table: "PatientAppointment",
                column: "MedicalExaminationTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_Patient_InsuranceID",
                table: "PatientAppointment",
                column: "Patient_InsuranceID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_PatientId",
                table: "PatientAppointment",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_RelationshipTypeId",
                table: "PatientAppointment",
                column: "RelationshipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEMR_AppointmentId",
                table: "PatientEMR",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEMRDetail_PatientEMRId",
                table: "PatientEMRDetail",
                column: "PatientEMRId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEMRDocument_PatientEMRId",
                table: "PatientEMRDocument",
                column: "PatientEMRId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientFavoirtDoctor_DoctorId",
                table: "PatientFavoirtDoctor",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientFavoirtDoctor_PatientId",
                table: "PatientFavoirtDoctor",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientFoodAllergies_FoodAllergiesId",
                table: "PatientFoodAllergies",
                column: "FoodAllergiesId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientFoodAllergies_Patient",
                table: "PatientFoodAllergies",
                column: "Patient");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicalInfo_BloodTypeId",
                table: "PatientMedicalInfo",
                column: "BloodTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicalInfo_PatientId",
                table: "PatientMedicalInfo",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicineAllergies_MedicineAllergiesId",
                table: "PatientMedicineAllergies",
                column: "MedicineAllergiesId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicineAllergies_PatientId",
                table: "PatientMedicineAllergies",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSymptomDetails_PatientSymptomsId",
                table: "PatientSymptomDetails",
                column: "PatientSymptomsId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientSymptomDetails_SymptomId",
                table: "PatientSymptomDetails",
                column: "SymptomId");

            migrationBuilder.CreateIndex(
                name: "IX_PostSection_BlogId",
                table: "PostSection",
                column: "BlogId");

            migrationBuilder.CreateIndex(
                name: "IX_RoyalMediaFormcs_RequestTypeId",
                table: "RoyalMediaFormcs",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Service_ParentId",
                table: "Service",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceSpecialist_ServiceId",
                table: "ServiceSpecialist",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceSpecialist_SpecialistId",
                table: "ServiceSpecialist",
                column: "SpecialistId");

            migrationBuilder.CreateIndex(
                name: "IX_Specialist_ParentId",
                table: "Specialist",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_SubArea_AreaId",
                table: "SubArea",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_User",
                table: "User",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_1",
                table: "User",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_User_CreatedBy",
                table: "User",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_User_UserTypeId",
                table: "User",
                column: "UserTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AreaOrderOverrides",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Contract");

            migrationBuilder.DropTable(
                name: "CRM_Activities");

            migrationBuilder.DropTable(
                name: "DailyInformation");

            migrationBuilder.DropTable(
                name: "Doctor_Videos");

            migrationBuilder.DropTable(
                name: "DoctorCertificate");

            migrationBuilder.DropTable(
                name: "DoctorDocument");

            migrationBuilder.DropTable(
                name: "DoctorRate");

            migrationBuilder.DropTable(
                name: "DoctorSubSpecialist");

            migrationBuilder.DropTable(
                name: "HealthEntityFeatures");

            migrationBuilder.DropTable(
                name: "HealthEntityGallery");

            migrationBuilder.DropTable(
                name: "HealthEntityOffer_Images");

            migrationBuilder.DropTable(
                name: "HealthEntityPhone");

            migrationBuilder.DropTable(
                name: "HealthEntityVideos");

            migrationBuilder.DropTable(
                name: "HealthEntityWorkingDayTime");

            migrationBuilder.DropTable(
                name: "MaritalStatues");

            migrationBuilder.DropTable(
                name: "MedicalConsultationForm");

            migrationBuilder.DropTable(
                name: "MilitaryStatus");

            migrationBuilder.DropTable(
                name: "MobileClinicConfirmationForm");

            migrationBuilder.DropTable(
                name: "MonitoringDeviceConfirmation");

            migrationBuilder.DropTable(
                name: "NursingConfirmation");

            migrationBuilder.DropTable(
                name: "Occupation");

            migrationBuilder.DropTable(
                name: "PatientAccounts");

            migrationBuilder.DropTable(
                name: "PatientEMRDetail");

            migrationBuilder.DropTable(
                name: "PatientEMRDocument");

            migrationBuilder.DropTable(
                name: "PatientFavoirtDoctor");

            migrationBuilder.DropTable(
                name: "PatientFoodAllergies");

            migrationBuilder.DropTable(
                name: "PatientMedicalInfo");

            migrationBuilder.DropTable(
                name: "PatientMedicineAllergies");

            migrationBuilder.DropTable(
                name: "PatientSymptomDetails");

            migrationBuilder.DropTable(
                name: "PatientWallet");

            migrationBuilder.DropTable(
                name: "PaymentType");

            migrationBuilder.DropTable(
                name: "PostSection");

            migrationBuilder.DropTable(
                name: "RoyalMediaFormcs");

            migrationBuilder.DropTable(
                name: "ServiceSpecialist");

            migrationBuilder.DropTable(
                name: "ContractPackage");

            migrationBuilder.DropTable(
                name: "LegalDocumentType");

            migrationBuilder.DropTable(
                name: "features");

            migrationBuilder.DropTable(
                name: "HealthEntityWorkingDay");

            migrationBuilder.DropTable(
                name: "MobileClinicForm");

            migrationBuilder.DropTable(
                name: "MonitoringDeviceRequest");

            migrationBuilder.DropTable(
                name: "NursingService");

            migrationBuilder.DropTable(
                name: "PatientEMR");

            migrationBuilder.DropTable(
                name: "FoodAllergies");

            migrationBuilder.DropTable(
                name: "BloodType");

            migrationBuilder.DropTable(
                name: "MedicineAllergies");

            migrationBuilder.DropTable(
                name: "PatientSymptoms");

            migrationBuilder.DropTable(
                name: "Symptoms");

            migrationBuilder.DropTable(
                name: "Blog");

            migrationBuilder.DropTable(
                name: "RequestTypeRoyalMedia");

            migrationBuilder.DropTable(
                name: "ContractDurationType");

            migrationBuilder.DropTable(
                name: "ContractService");

            migrationBuilder.DropTable(
                name: "MonitoringDevice");

            migrationBuilder.DropTable(
                name: "ServicePhase2");

            migrationBuilder.DropTable(
                name: "PatientAppointment");

            migrationBuilder.DropTable(
                name: "MonitoringDeviceLevel");

            migrationBuilder.DropTable(
                name: "DoctorWorkingDayTime");

            migrationBuilder.DropTable(
                name: "HealthEntity_Offers");

            migrationBuilder.DropTable(
                name: "HealthEntityServiceDayTime");

            migrationBuilder.DropTable(
                name: "Patient_Insurance");

            migrationBuilder.DropTable(
                name: "PatientRelationshipTypes");

            migrationBuilder.DropTable(
                name: "DurationMedicalExamination");

            migrationBuilder.DropTable(
                name: "DoctorWorkingDay");

            migrationBuilder.DropTable(
                name: "Offer_Categories");

            migrationBuilder.DropTable(
                name: "HealthEntityServiceDay");

            migrationBuilder.DropTable(
                name: "Insurance_Companies");

            migrationBuilder.DropTable(
                name: "Patient");

            migrationBuilder.DropTable(
                name: "DoctorMedicalExaminationType");

            migrationBuilder.DropTable(
                name: "HealthEntityDoctor");

            migrationBuilder.DropTable(
                name: "Day");

            migrationBuilder.DropTable(
                name: "HealthEntityService");

            migrationBuilder.DropTable(
                name: "MedicalExaminationType");

            migrationBuilder.DropTable(
                name: "HospitalDepartments");

            migrationBuilder.DropTable(
                name: "Doctor");

            migrationBuilder.DropTable(
                name: "Service");

            migrationBuilder.DropTable(
                name: "HealthEntity");

            migrationBuilder.DropTable(
                name: "Gender");

            migrationBuilder.DropTable(
                name: "SeniorityLevel");

            migrationBuilder.DropTable(
                name: "Specialist");

            migrationBuilder.DropTable(
                name: "Status");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "HealthEntityType");

            migrationBuilder.DropTable(
                name: "SubArea");

            migrationBuilder.DropTable(
                name: "UserType");

            migrationBuilder.DropTable(
                name: "Area");

            migrationBuilder.DropTable(
                name: "City");

            migrationBuilder.DropTable(
                name: "Country");
        }
    }
}
