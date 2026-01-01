using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionProduits.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CommandeItems_Products_ProductId1",
                table: "CommandeItems");

            migrationBuilder.DropIndex(
                name: "IX_CommandeItems_ProductId1",
                table: "CommandeItems");

            migrationBuilder.DropColumn(
                name: "ProductId1",
                table: "CommandeItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId1",
                table: "CommandeItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CommandeItems_ProductId1",
                table: "CommandeItems",
                column: "ProductId1");

            migrationBuilder.AddForeignKey(
                name: "FK_CommandeItems_Products_ProductId1",
                table: "CommandeItems",
                column: "ProductId1",
                principalTable: "Products",
                principalColumn: "ProductId");
        }
    }
}
