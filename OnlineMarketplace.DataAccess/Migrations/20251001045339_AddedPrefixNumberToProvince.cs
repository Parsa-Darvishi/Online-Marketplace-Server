using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineMarketplace.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedPrefixNumberToProvince : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cities_PrefixNumber",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "PrefixNumber",
                table: "Cities");

            migrationBuilder.AddColumn<string>(
                name: "PrefixNumber",
                table: "Provinces",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Provinces_PrefixNumber",
                table: "Provinces",
                column: "PrefixNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Provinces_PrefixNumber",
                table: "Provinces");

            migrationBuilder.DropColumn(
                name: "PrefixNumber",
                table: "Provinces");

            migrationBuilder.AddColumn<string>(
                name: "PrefixNumber",
                table: "Cities",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_PrefixNumber",
                table: "Cities",
                column: "PrefixNumber",
                unique: true);
        }
    }
}
