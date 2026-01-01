using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionProduits.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddImageFileNameColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageURL",
                table: "Products",
                newName: "ImageFileName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageFileName",
                table: "Products",
                newName: "ImageURL");
        }
    }
}
