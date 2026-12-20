using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalWalletSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedWalletUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfileImageUrl",
                table: "WalletUsers",
                newName: "ProfilePicturePath");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProfilePicturePath",
                table: "WalletUsers",
                newName: "ProfileImageUrl");
        }
    }
}
