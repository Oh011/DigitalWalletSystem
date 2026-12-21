using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalWalletSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class KycTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WalletUsers_NationalId",
                table: "WalletUsers");

            migrationBuilder.DropColumn(
                name: "NationalId",
                table: "WalletUsers");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "WalletUsers",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "KycSubmissions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WalletUserId = table.Column<long>(type: "bigint", nullable: false),
                    LegalFirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LegalLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NationalIdNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReviewedByApplicationUserId = table.Column<long>(type: "bigint", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KycSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KycSubmissions_ApplicationUsers_ReviewedByApplicationUserId",
                        column: x => x.ReviewedByApplicationUserId,
                        principalTable: "ApplicationUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_KycSubmissions_WalletUsers_WalletUserId",
                        column: x => x.WalletUserId,
                        principalTable: "WalletUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KycDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KycSubmissionId = table.Column<long>(type: "bigint", nullable: false),
                    DocumentType = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KycDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KycDocuments_KycSubmissions_KycSubmissionId",
                        column: x => x.KycSubmissionId,
                        principalTable: "KycSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KycDocuments_KycSubmissionId_DocumentType",
                table: "KycDocuments",
                columns: new[] { "KycSubmissionId", "DocumentType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KycSubmissions_ReviewedByApplicationUserId",
                table: "KycSubmissions",
                column: "ReviewedByApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_KycSubmissions_Status_SubmittedAt",
                table: "KycSubmissions",
                columns: new[] { "Status", "SubmittedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_KycSubmissions_WalletUserId",
                table: "KycSubmissions",
                column: "WalletUserId",
                unique: true,
                filter: "[Status] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_KycSubmissions_WalletUserId_SubmittedAt",
                table: "KycSubmissions",
                columns: new[] { "WalletUserId", "SubmittedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KycDocuments");

            migrationBuilder.DropTable(
                name: "KycSubmissions");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "WalletUsers");

            migrationBuilder.AddColumn<string>(
                name: "NationalId",
                table: "WalletUsers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WalletUsers_NationalId",
                table: "WalletUsers",
                column: "NationalId",
                unique: true,
                filter: "[NationalId] IS NOT NULL");
        }
    }
}
