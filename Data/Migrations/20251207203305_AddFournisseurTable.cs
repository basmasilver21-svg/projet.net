using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionProduits.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFournisseurTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FournisseurId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Fournisseurs",
                columns: table => new
                {
                    FournisseurId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fournisseurs", x => x.FournisseurId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_FournisseurId",
                table: "Products",
                column: "FournisseurId");

            migrationBuilder.CreateIndex(
                name: "IX_Fournisseurs_Nom",
                table: "Fournisseurs",
                column: "Nom",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Fournisseurs_FournisseurId",
                table: "Products",
                column: "FournisseurId",
                principalTable: "Fournisseurs",
                principalColumn: "FournisseurId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Fournisseurs_FournisseurId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Fournisseurs");

            migrationBuilder.DropIndex(
                name: "IX_Products_FournisseurId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "FournisseurId",
                table: "Products");
        }
    }
}
