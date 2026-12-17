using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalWalletSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameProfilePictureColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfileImage",
                table: "WalletUsers");

            migrationBuilder.AddColumn<string>(
                name: "ProfileImageUrl",
                table: "WalletUsers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfileImageUrl",
                table: "WalletUsers");

            migrationBuilder.AddColumn<string>(
                name: "ProfileImage",
                table: "WalletUsers",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }
    }
}
