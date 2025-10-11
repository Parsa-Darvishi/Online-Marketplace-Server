using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineMarketplace.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangedProductImagesName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageAdresses",
                table: "Products",
                newName: "ImageAddresses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageAddresses",
                table: "Products",
                newName: "ImageAdresses");
        }
    }
}
