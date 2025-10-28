using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoveCalculator.Migrations
{
    /// <inheritdoc />
    public partial class RenamePersonColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonB",
                table: "LoveResults",
                newName: "Me");

            migrationBuilder.RenameColumn(
                name: "PersonA",
                table: "LoveResults",
                newName: "BoyfriendOrGirlfriend");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Me",
                table: "LoveResults",
                newName: "PersonB");

            migrationBuilder.RenameColumn(
                name: "BoyfriendOrGirlfriend",
                table: "LoveResults",
                newName: "PersonA");
        }
    }
}
